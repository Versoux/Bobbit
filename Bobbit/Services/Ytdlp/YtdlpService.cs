// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Helpers;
using Bobbit.Models;
using Bobbit.Models.Enums;
using System.Diagnostics;
using System.Text.Json;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Bobbit.Services.Ytdlp
{
    public class YtdlpService
    {
        private string parserArgs = "--progress-template \"[progress] %(info.format_id)s|%(progress.filename)s|%(progress.downloaded_bytes)s|%(progress.total_bytes)s|%(progress.total_bytes_estimate)s|%(progress.speed)s|%(progress.eta)s|%(info.vcodec)s|%(info.acodec)s\"";


        public async Task DownloadAsync(string ytdlpPath, DownloadItem item, string args, CancellationToken cancellationToken)
        {
            using var process = new Process
            {
                StartInfo =
                {
                    FileName = ytdlpPath,
                    Arguments = $"{parserArgs} {args} \"{item.Url}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                }
            };

            process.Start();

            using (cancellationToken.Register(() =>
            {
                if (!process.HasExited)
                    process.Kill(entireProcessTree: true);
            }))

            {
                process.ErrorDataReceived += (s, e) =>
                {
                    if (e.Data != null)
                    {
                        if (e.Data.StartsWith("ERROR"))
                        {
                            var message = e.Data.Replace("ERROR: ", "");
                            LogService.LogError(new Exception(message), $"Download failed for {item.Url}", this);
                            item.ErrorMessage = message;
                        }
                    }
                };

                process.OutputDataReceived += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(e.Data)) return;

                    //LogService.LogDebug(e.Data);

                    if (e.Data.StartsWith("[progress]"))
                    {
                        ReportProgress(e.Data, item);
                    }

                    else if (e.Data.StartsWith("Merging"))
                        item.State |= DownloadState.Merging;

                    else if (e.Data.StartsWith("Deleting original file"))
                        item.State = DownloadState.Cleaning;
                };

                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                await process.WaitForExitAsync(cancellationToken);

                if (process.ExitCode != 0 && process.ExitCode != 101)
                {
                    if (string.IsNullOrWhiteSpace(item.ErrorMessage)) item.ErrorMessage = "Unknown error";
                    item.State = DownloadState.Failed;
                }
                else
                {
                    item.Progress = 100;
                    item.State = DownloadState.Completed;
                }
            }
        }

        public void ReportProgress(string output, DownloadItem item)  //Parses Progress from Download Output
        {
            var parts = output.Split('|');
            var downloadState = DownloadState.Downloading;

            if (parts.Length == 9)
            { 
                if (parts[7] != "none")
                    downloadState = DownloadState.DownloadingVideo;
                else if (parts[8] != "none")
                    downloadState = DownloadState.DownloadingAudio;

                double downloadedBytes = parts[2].Trim() != "NA" ? double.Parse(parts[2].Trim()) : 0;

                string totalBytesString = "0";

                if (parts[3].Trim() != "NA")
                    totalBytesString = parts[3].Trim();
                else if (parts[4].Trim() != "NA")
                    totalBytesString = parts[4].Trim();

                double totalBytes = double.Parse(totalBytesString);

                double percentage = downloadedBytes / totalBytes * 100;

                item.DownloadProgress = new DownloadProgress
                {
                    //info = parts[0]
                    //filename = parts[1]
                    Percent = percentage,
                    DownloadedBytes = parts[2].Trim(),
                    TotalBytes = parts[3].Trim(),
                    TotalBytesEstimate = parts[4].Trim(),
                    Rate = parts[5].Trim(),
                    ETA = parts[6].Trim(),
                    State = downloadState
                };
            }
        }

        private async Task<string?> FetchMetadata(SettingsService settingsService, string url)
        {
            string ytdlpPath = settingsService.CurrentSettings.Paths.YtdlpPath;
            string data = string.Empty;

            using var process = new Process
            {
                StartInfo =
                {
                    FileName = ytdlpPath,
                    Arguments = $"{ArgBuilder.BuildQueueArgs(settingsService)} \"{url}\"",
                    UseShellExecute = false,
                    RedirectStandardError = true,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                }
            };

            process.ErrorDataReceived += (s, e) =>
            {
                if (e.Data != null && e.Data.StartsWith("ERROR"))
                {
                    LogService.LogError(new Exception(e.Data), $"Failed to fetch metadata for {url}", this);
                    process.Kill();
                }
            };

            process.OutputDataReceived += (s, e) =>
            {
                if (e.Data != null && e.Data.StartsWith("ERROR")) // ytdlp can route errors through stdOut apparently ¯\_(ツ)_/¯
                {
                    LogService.LogError(new Exception(e.Data), $"Failed to fetch metadata for {url}", this);
                    process.Kill();
                }
                else
                {
                    data += e.Data + '\n';
                }
            };

            process.Start();
            process.BeginErrorReadLine();
            process.BeginOutputReadLine();

            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                return null;
            }

            return data;
        }
        private string CalculateFileSize(YtdlpMetaData meta)
        {
            if (meta.filesize != null)
            {
                return Parsers.ParseBytes(meta.filesize.ToString() ?? "0") + " MB";
            }
            else if (meta.filesize_approx != null)
            {
                return Parsers.ParseBytes(meta.filesize_approx.ToString() ?? "0") + " MB";
            }
            else return "unknown";
        }
        private BitmapImage? TryGetThumbnail(YtdlpMetaData meta)
        {
            if (!string.IsNullOrEmpty(meta.thumbnail))
            {
                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(meta.thumbnail);
                    bitmap.DecodePixelWidth = 320; // limit memory usage
                    bitmap.EndInit();

                    return bitmap;
                }
                catch
                {
                    return null;
                }
            }
            else return null;
        }

        private async Task<DownloadItem?> DeserializeIntoDownloadItem(string json)
        {
            try
            {
                var meta = JsonSerializer.Deserialize<YtdlpMetaData>(json);

                if (meta == null) return null;
                if (meta.title == null)
                {
                    LogService.LogError(null, "yt-dlp could not extract download title, so this file was skipped. " +
                        "Retry with full metadata extraction for more information.", this);

                    return null;
                }

                var item = new DownloadItem();
                await Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    item = new DownloadItem
                    {
                        Url = meta.webpage_url ?? "url not found",
                        Title = meta.title,
                        Id = meta.id,
                        Uploader = meta.uploader ?? "unknown",
                        Duration = meta.duration ?? 0,
                        DurationString = meta.duration_string ?? "0",
                        SizeText = CalculateFileSize(meta),
                        Thumbnail = TryGetThumbnail(meta), // thumbnail needs dispatcher for Parallel.ForEachAsync
                        State = DownloadState.Ready
                    };
                });

                return item;
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Failed to deserialize metadata", this);
                return null;
            }
        }
        public async Task QueueDownload(SettingsService settingsService, string url, Action<DownloadItem?> downloadItem, Action<bool> anyErrors)
        {
            var json = await FetchMetadata(settingsService, url);
            if (json == null) { anyErrors.Invoke(true); return; }

            var entries = json.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (entries.Count() == 1)
            {
                var item = await DeserializeIntoDownloadItem(entries[0]);

                await Application.Current.Dispatcher.BeginInvoke(() => downloadItem.Invoke(item));
            }

            else if (entries.Count() > 1 && (settingsService.CurrentSettings.Download.ExcludeImpliedPlaylists) && url.Contains("youtube") && url.Contains("&list"))
            {
                var index = url.IndexOf('&');
                var extraMeta = await FetchMetadata(settingsService, url.Substring(0, index));

                if (extraMeta == null) { anyErrors.Invoke(true); return; }
                var item = await DeserializeIntoDownloadItem(extraMeta);

                await Application.Current.Dispatcher.BeginInvoke(() => downloadItem.Invoke(item));
            }

            else if (entries.Count() > 1) // playlist
            {
                if (!settingsService.CurrentSettings.Download.EnableQuickMetadata)
                {
                    var parallelOptions = new ParallelOptions
                    {
                        MaxDegreeOfParallelism = 5,
                        CancellationToken = CancellationToken.None,
                    };

                    await Parallel.ForEachAsync(entries, parallelOptions, async (entry, CancellationToken) =>
                    {
                        var deserialized = JsonSerializer.Deserialize<YtdlpMetaData>(entry);

                        if (deserialized == null || deserialized.webpage_url == null) { anyErrors.Invoke(true); return; }
                        var extraMeta = await FetchMetadata(settingsService, deserialized.webpage_url);

                        if (extraMeta == null) { anyErrors.Invoke(true); return; }
                        var item = await DeserializeIntoDownloadItem(extraMeta);

                        await Application.Current.Dispatcher.BeginInvoke(() => downloadItem.Invoke(item));
                    });
                }
                else
                {
                    foreach (var entry in entries)
                    {
                        var item = await DeserializeIntoDownloadItem(entry);

                        await Application.Current.Dispatcher.BeginInvoke(() => downloadItem.Invoke(item));
                    }
                }
            }
        }

        public static async Task<List<string>> GetImpersonationTargetsAsync(string ytdlpPath)
        {
            var targets = new List<string>();

            var startInfo = new ProcessStartInfo
            {
                FileName = ytdlpPath,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            startInfo.ArgumentList.Add("--list-impersonate-targets");

            using var process = new Process
            {
                StartInfo = startInfo
            };

            process.Start();

            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            var output = await outputTask;
            var error = await errorTask;

            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    $"Failed to retrieve impersonation targets: {error}");
            }

            foreach (var line in output.Split(
                         new[] { "\r\n", "\n" },
                         StringSplitOptions.RemoveEmptyEntries))
            {
                var columns = System.Text.RegularExpressions.Regex
                    .Split(line.Trim(), @"\s{2,}");

                if (columns.Length < 3)
                    continue;

                // Skip the header, separator, and unavailable targets
                if (columns[0] == "Client" ||
                    columns[0].All(c => c == '-') ||
                    columns[2].Contains(
                        "not available",
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var client = columns[0].ToLowerInvariant();
                var os = columns[1].ToLowerInvariant();

                var target = os == "-" ? client : $"{client}:{os}";

                targets.Add(target);
            }
            return targets;
        }
    }
}