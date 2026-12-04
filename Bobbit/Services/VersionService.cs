// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

//AI Assisted

using Bobbit.Models;
using Bobbit.Models.Enums;
using Bobbit.ViewModels.SettingsViewModels;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Bobbit.Services
{
    public class VersionService
    {
        private static readonly HttpClient _httpClient = new()
        {
            DefaultRequestHeaders =
            {
                UserAgent = { new ProductInfoHeaderValue("Bobbit", "1.0.0") }
            }
        };

        private static async Task DownloadFileAsync(string url, string destination, Action<string> downloadPercent)
        {
            //LogService.LogDebug($"Attempting to download from: {url}", "VersionService");
            using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            long? totalBytes = response.Content.Headers.ContentLength;

            await using var source = await response.Content.ReadAsStreamAsync();
            await using var destinationStream = new FileStream(destination, FileMode.Create, FileAccess.Write, FileShare.None);

            byte[] buffer = new byte[81920];
            long bytesRead = 0;
            int read;

            while ((read = await source.ReadAsync(buffer)) > 0)
            {
                await destinationStream.WriteAsync(buffer.AsMemory(0, read));
                bytesRead += read;

                if (totalBytes.HasValue && totalBytes.Value > 0)
                {
                    downloadPercent.Invoke($"{((double)bytesRead / totalBytes.Value * 100),3:0}%");
                }
            }
        }

        private static async Task<bool> VerifyChecksumWithUrlAsync(string filePath, string checksumUrl)
        {
            var expectedHash = await _httpClient.GetStringAsync(checksumUrl);

            var match = Regex.Match(expectedHash, @"\b[0-9a-fA-F]{64}\b");
            if (!match.Success)
            {
                LogService.LogError(null, "Invalid checksum.", "VersionService");
                return false;
            }

            await using var stream = File.OpenRead(filePath);
            byte[] hash = await SHA256.HashDataAsync(stream);
            string hashString = Convert.ToHexString(hash);

            return string.Equals(hashString, match.Value, StringComparison.OrdinalIgnoreCase);
        }

        private static async Task<bool> VerifyChecksumWithString(string filePath, string expectedHash)
        {
            await using var stream = File.OpenRead(filePath);
            byte[] hash = await SHA256.HashDataAsync(stream);
            string hashString = Convert.ToHexString(hash);

            return string.Equals(hashString, expectedHash, StringComparison.OrdinalIgnoreCase);
        }



        public static string? GetYtdlpCheckSum(string contents, string assetType)
        {
            foreach (string line in contents.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
            {
                if (line.Contains(assetType))
                    return line.Substring(0, 64);
            }

            return null;
        }

        public static async Task<string> GetLatestYtdlpVersionAsync()
        {
            try
            {
                using var response = await _httpClient.GetAsync("https://api.github.com/repos/yt-dlp/yt-dlp/releases/latest");

                response.EnsureSuccessStatusCode();

                using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());

                return json.RootElement.GetProperty("tag_name").GetString() ?? "error";
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Failed to get latest yt-dlp version from GitHub.", "VersionService");
                return "error";
            }
        }

        public static async Task<string> GetCurrentYtdlpVersionAsync(SettingsService settingsService)
        {
            string ytdlpPath = settingsService.CurrentSettings.Paths.YtdlpPath;
            if (!File.Exists(ytdlpPath))
            {
                LogService.LogError(null, "yt-dlp not found.", "VersionService");
                return "unknown";
            }

            using var process = new Process();
            process.StartInfo = new ProcessStartInfo
            {
                FileName = ytdlpPath,
                Arguments = "--version",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            process.Start();
            await process.WaitForExitAsync();

            string version = await process.StandardOutput.ReadToEndAsync() ?? "unknown";
            string error = await process.StandardError.ReadToEndAsync();

            if (process.ExitCode != 0)
            {
                LogService.LogError(new Exception(error), $"Failed to get current yt-dlp version. Process returned code {process.ExitCode}.", "VersionService");
                return "unknown";
            }

            return version.Trim();
        }

        public static async Task<int> UpdateYtdlpAsync(SettingsService settingsService)
        {
            // return codes
            // 0 = success
            // 1 = fail, check logs

            string ytdlpPath = settingsService.CurrentSettings.Paths.YtdlpPath;
            if (!File.Exists(ytdlpPath))
            {
                LogService.LogError(null, "yt-dlp not found.", "VersionService");
                return 1;
            }

            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = ytdlpPath,
                    Arguments = "--update",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                }
            };

            process.Start();
            await process.WaitForExitAsync();

            string output = await process.StandardOutput.ReadToEndAsync();
            string error = await process.StandardError.ReadToEndAsync();

            if (process.ExitCode != 0)
            {
                LogService.LogError(new Exception(error), $"Failed to update yt-dlp. Process returned code {process.ExitCode}.", "VersionService");
                return process.ExitCode;
            }

            return process.ExitCode;
        }



        public static async Task<string> GetLatestFfmpegVersionAsync()
        {
            try
            {

                return await _httpClient.GetStringAsync("https://www.gyan.dev/ffmpeg/builds/release-version");
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, $"Failed to get latest FFmpeg version from gyan.dev.", "VersionService");
                return "error";
            }
        }

        public static async Task<string> GetCurrentFfmpegVersionAsync(SettingsService settingsService)
        {
            string ffmpegPath = settingsService.CurrentSettings.Paths.FfmpegPath;
            if (!File.Exists(ffmpegPath))
            {
                LogService.LogError(null, "FFmpeg not found.", "VersionService");
                return "unknown";
            }

            using var process = new Process();
            process.StartInfo = new ProcessStartInfo
            {
                FileName = ffmpegPath,
                Arguments = "-version",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            process.Start();
            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                LogService.LogError(null, $"Failed to get current FFmpeg version. Process returned code {process.ExitCode}.", "VersionService");
                return "unknown";
            }

            string version = "unknown";
            string? output = await process.StandardOutput.ReadLineAsync();
            string? errorOut = await process.StandardError.ReadLineAsync();

            if (output != null)
                version = output;
            else if (errorOut != null)
                version = errorOut;

            if (version != "unknown")
            {
                Match match = Regex.Match(version, @"^ffmpeg version\s+(\S+.\d)", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                return match.Success ? match.Groups[1].Value : version;
            }

            return version; // version would be "unknown" if returned here
        }

        public static async Task<int> UpdateFfmpegAsync(SettingsService settingsService, VersionInfo ffmpeg, Action<string> newPath)
        {
            // return codes
            // 0 = success
            // 1 = fail, check logs

            try
            {
                string ffmpegPath = settingsService.CurrentSettings.Paths.FfmpegPath;
                if (!File.Exists(ffmpegPath)) // REMINDER make sure path is original, not modified use path
                {
                    LogService.LogError(null, "FFmpeg location could not be found.", "VersionService");
                    return 1;
                }

                if (!ffmpegPath.Contains(@"Bobbit\dependencies\ffmpeg"))
                {
                    LogService.LogWarning("FFmpeg installation is custom and will need to be updated manually.", "VersionService");
                    return 1;
                }

                string version = await GetLatestFfmpegVersionAsync();
                string downloadUrl = $"https://github.com/GyanD/codexffmpeg/releases/download/{version}/ffmpeg-{version}-essentials_build.zip";
                string checksumUrl = "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip.sha256";
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string destination = Path.Combine(appData, $"Bobbit\\dependencies\\ffmpeg\\{version}");
                Directory.CreateDirectory(destination);
                string zipPath = Path.Combine(destination, "ffmpegUpdate.zip");

                ffmpeg.DownloadPercent = "0%"; // set percent to 0, could be 100 from previous update
                ffmpeg.State = VersionState.Downloading;
                await DownloadFileAsync(downloadUrl, zipPath, (percent => ffmpeg.DownloadPercent = percent));

                bool isValid = await VerifyChecksumWithUrlAsync(zipPath, checksumUrl);
                if (!isValid)
                {
                    LogService.LogError(null, "FFmpeg checksum verification failed.", "VersionService");
                    return 1;
                }

                ffmpeg.State = VersionState.Extracting;
                await ZipFile.ExtractToDirectoryAsync(zipPath, destination);

                string? newFfmpegPath = Directory.GetFiles(destination, "ffmpeg.exe", SearchOption.AllDirectories).FirstOrDefault();
                if (newFfmpegPath == null)
                {
                    LogService.LogError(null, "New ffmpeg.exe could not be found. Check AppData folder to debug.", "VersionService");
                    return 1;
                }

                settingsService.CurrentSettings.Paths.FfmpegPath = newFfmpegPath;
                newPath.Invoke(newFfmpegPath); // send new ffmpeg path to path settings view to avoid unsaved changes prompt
                File.Delete(zipPath);
                await settingsService.SaveAsync();

                return 0;
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Unexpected error occurred while updating FFmpeg.", "VersionService");
                return 1;
            }

            finally
            {
                // delete old directory
            }
        }



        public static async Task<string> GetLatestDenoVersionAsync()
        {
            try
            {
                using var response = await _httpClient.GetAsync("https://api.github.com/repos/denoland/deno/releases/latest");

                response.EnsureSuccessStatusCode();

                using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());

                return json.RootElement.GetProperty("tag_name").GetString()?.Replace("v", "") ?? "error";
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Failed to get deno version from GitHub.", "VersionService");
                return "error";
            }
        }

        public static async Task<string> GetCurrentDenoVersionAsync(SettingsService settingsService)
        {
            string denoPath = settingsService.CurrentSettings.Paths.DenoPath;
            if (!File.Exists(denoPath))
            {
                LogService.LogError(null, "Deno not found.", "VersionService");
                return "unknown";
            }

            using var process = new Process();
            process.StartInfo = new ProcessStartInfo
            {
                FileName = denoPath,
                Arguments = "--version",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            process.Start();
            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                LogService.LogError(null, $"Failed to get current deno version. Process returned code {process.ExitCode}.", "VersionService");
                return "unknown";
            }

            string output = await process.StandardOutput.ReadLineAsync() ?? "unknown";

            if (output != "unknown")
            {
                Match match = Regex.Match(output, @"^deno\s+(\S+)", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                return match.Success ? match.Groups[1].Value : "unknown";
            }

            return "unknown";
        }

        public static async Task<int> UpdateDenoAsync(SettingsService settingsService, VersionInfo deno, Action<string> newPath)
        {
            // return codes
            // 0 = success
            // 1 = fail, check logs

            try
            {
                string denoPath = settingsService.CurrentSettings.Paths.DenoPath;
                if (!File.Exists(denoPath))
                {
                    LogService.LogError(null, "Deno location could not be found", "VersionService");
                    return 1;
                }
                if (!denoPath.Contains(@"Bobbit\dependencies\deno"))
                {
                    LogService.LogWarning("Deno installation is custom and will need to be updated manually.", "VersionService");
                    return 1;
                }

                string version = await GetLatestDenoVersionAsync();

                string asset;
                string architecture = RuntimeInformation.OSArchitecture.ToString();
                if (architecture.Equals("x64", StringComparison.OrdinalIgnoreCase))
                    asset = "deno-x86_64-pc-windows-msvc.zip";
                else // architecture should be ARM64 otherwise
                    asset = "deno-aarch64-pc-windows-msvc.zip";

                string downloadUrl = $"https://github.com/denoland/deno/releases/download/v{version}/{asset}";
                string checksumUrl = downloadUrl + ".sha256sum";
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string destination = Path.Combine(appData, $"Bobbit\\dependencies\\deno\\{version}");
                Directory.CreateDirectory(destination);
                string zipPath = Path.Combine(destination, "denoUpdate.zip");

                deno.DownloadPercent = "0%"; // set to 0, could be 100 due to previous update
                deno.State = VersionState.Downloading;
                await DownloadFileAsync(downloadUrl, zipPath, (percent => deno.DownloadPercent = percent));

                deno.State = VersionState.Checking;
                bool IsValid = await VerifyChecksumWithUrlAsync(zipPath, checksumUrl);
                if (!IsValid)
                {
                    LogService.LogError(null, "Deno checksum verification failed.", "VersionService");
                    return 1;
                }

                deno.State = VersionState.Extracting;
                await ZipFile.ExtractToDirectoryAsync(zipPath, destination);
                string? newDenoPath = Directory.GetFiles(destination, "deno.exe", SearchOption.AllDirectories).FirstOrDefault();
                if (newDenoPath == null)
                {
                    LogService.LogError(null, "New deno.exe could not be found. Check AppData folder to debug.", "VersionService");
                    return 1;
                }

                settingsService.CurrentSettings.Paths.DenoPath = newDenoPath;
                newPath.Invoke(newDenoPath); // send new deno path to path settings view to avoid unsaved changes prompt
                File.Delete(zipPath);
                await settingsService.SaveAsync();

                return 0;

            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Unexpected error occurred while updating deno.", "VersionService");
                return 1;
            }
            finally
            {
                // delete old dir
            }
        }


        public static async Task CheckForUpdatesAsync(SettingsService settingsService)
        {
            var ytdlp = settingsService.CurrentSettings.Update.Versions.First(v => v.Name == "yt-dlp");
            var ffmpeg = settingsService.CurrentSettings.Update.Versions.First(v => v.Name == "FFmpeg");
            var deno = settingsService.CurrentSettings.Update.Versions.First(v => v.Name == "Deno");

            ytdlp.State = VersionState.Checking;
            ytdlp.CurrentVersion = await GetCurrentYtdlpVersionAsync(settingsService);
            ytdlp.LatestVersion = await GetLatestYtdlpVersionAsync();
            if (ytdlp.LatestVersion == "error")
            {
                ytdlp.State = VersionState.Error;
            }
            else if (ytdlp.IsLatest)
            {
                ytdlp.State = VersionState.UpToDate;
                LogService.LogInformation("yt-dlp is up to date", "VersionService");
            }
            else
            {
                try
                {
                    int latest = int.Parse(ytdlp.LatestVersion.Replace(".", ""));
                    int current = int.Parse(ytdlp.CurrentVersion.Replace(".", ""));

                    if (latest > current)
                    {
                        ytdlp.State = VersionState.Outdated;
                        LogService.LogWarning($"yt-dlp is outdated and may not function correctly. Latest release version is {ytdlp.LatestVersion}.", "VersionService");
                    }
                    else if (latest < current)
                    {
                        ytdlp.State = VersionState.OutOfSync;
                        LogService.LogWarning($"yt-dlp version is newer than latest official release: {ytdlp.LatestVersion}. If this is not intentional, check your yt-dlp installation.", "VersionService");
                    }
                }
                catch (Exception ex)
                {
                    ytdlp.State = VersionState.Error;
                    LogService.LogError(ex, "Failed to compare yt-dlp versions.", "VersionService");
                }
            }

            ffmpeg.State = VersionState.Checking;
            ffmpeg.CurrentVersion = await GetCurrentFfmpegVersionAsync(settingsService);
            ffmpeg.LatestVersion = await GetLatestFfmpegVersionAsync();
            if (ffmpeg.LatestVersion == "error")
            {
                ffmpeg.State = VersionState.Error;
            }
            else if (ffmpeg.IsLatest)
            {
                ffmpeg.State = VersionState.UpToDate;
                LogService.LogInformation("FFmpeg is up to date.", "VersionService");
            }
            else
            {
                try
                {
                    int latest = int.Parse(ffmpeg.LatestVersion.Replace(".", ""));
                    int current = int.Parse(ffmpeg.CurrentVersion.Replace(".", ""));

                    if (latest > current)
                    {
                        ffmpeg.State = VersionState.Outdated;
                        LogService.LogWarning($"FFmpeg is outdated and may not function correctly. Latest release version is {ffmpeg.LatestVersion}.", "VersionService");
                    }
                    else if (latest < current)
                    {
                        ffmpeg.State = VersionState.OutOfSync;
                        LogService.LogWarning($"FFmpeg version is newer than latest official release: {ffmpeg.LatestVersion}. If this is not intentional, check your ffmpeg installation.", "VersionService");
                    }
                }
                catch (Exception ex)
                {
                    ffmpeg.State = VersionState.Error;
                    LogService.LogError(ex, "Failed to compare FFmpeg versions.", "VersionService");
                }
            }

            deno.State = VersionState.Checking;
            deno.CurrentVersion = await GetCurrentDenoVersionAsync(settingsService);
            deno.LatestVersion = await GetLatestDenoVersionAsync();
            if (deno.LatestVersion == "error")
            {
                deno.State = VersionState.Error;
            }
            else if (deno.IsLatest)
            {
                deno.State = VersionState.UpToDate;
                LogService.LogInformation("Deno is up to date.", "VersionService");
            }
            else
            {
                try
                {
                    int latest = int.Parse(deno.LatestVersion.Replace(".", ""));
                    int current = int.Parse(deno.CurrentVersion.Replace(".", ""));

                    if (latest > current)
                    {
                        deno.State = VersionState.Outdated;
                        LogService.LogWarning("Deno is outdated and may not function correctly.", "VersionService");
                    }
                    else if (latest < current)
                    {
                        deno.State = VersionState.OutOfSync;
                        LogService.LogWarning("Deno version is newer than latest official release. If this is not intentional, check your Deno installation.", "VersionService");
                    }
                }
                catch (Exception ex)
                {
                    deno.State = VersionState.Error;
                    LogService.LogError(ex, "Failed to compare deno versions.", "VersionService");
                }
            }

            settingsService.CurrentSettings.Update.LastChecked = DateTime.Now;
            await settingsService.SaveAsync();
        }

        public static async Task<int> UpdateOutdatedAsync(SettingsService settingsService, GeneralSettingsViewModel pathSettings)
        {
            //return codes
            // 0 = success, all updates were successful
            // 1 = success, no updates necessary
            // 2 = failed, all updates failed
            // 3 = mixed, some updates were successful, but others failed
            // 4 = unexpected output

            var versions = settingsService.CurrentSettings.Update.Versions;
            var ytdlp = versions.First(v => v.Name == "yt-dlp");
            var ffmpeg = versions.First(v => v.Name == "FFmpeg");
            var deno = versions.First(v => v.Name == "Deno");

            if (ytdlp.IsLatest && ffmpeg.IsLatest && deno.IsLatest) // change to all
            {
                LogService.LogInformation("Everything is up to date. Not updates required", "VersionService");
                return 1;
            }

            int updatesNeeded = 0;
            int fails = 0;

            // update app

            if (!ytdlp.IsLatest)
            {
                updatesNeeded++;
                ytdlp.State = VersionState.Updating;
                var ytdlpResult = await UpdateYtdlpAsync(settingsService);
                if (ytdlpResult == 0)
                {
                    ytdlp.State = VersionState.Checking;
                    var version = await GetCurrentYtdlpVersionAsync(settingsService);
                    ytdlp.CurrentVersion = version;
                    ytdlp.State = VersionState.UpToDate;
                    LogService.LogInformation($"Ytdlp successfully updated to version {version}.");
                }
                else
                {
                    ytdlp.State = VersionState.Error;
                    fails++;
                }
            }

            // update ffmpeg
            if (!ffmpeg.IsLatest)
            {
                updatesNeeded++;
                ffmpeg.State = VersionState.Updating;
                var ffmpegResult = await UpdateFfmpegAsync(settingsService, ffmpeg, (newPath => pathSettings.FfmpegPath = newPath));
                if (ffmpegResult == 0)
                {
                    ffmpeg.State = VersionState.Checking;
                    var version = await GetCurrentFfmpegVersionAsync(settingsService);
                    ffmpeg.CurrentVersion = version;
                    ffmpeg.State = VersionState.UpToDate;
                    LogService.LogInformation($"FFmpeg successfully updated to version {version}.");
                }
                else
                {
                    ffmpeg.State = VersionState.Error;
                    fails++;
                }
            }

            // update deno
            if (!deno.IsLatest)
            {
                updatesNeeded++;
                deno.State = VersionState.Updating;
                var denoResult = await UpdateDenoAsync(settingsService, deno, (newPath => pathSettings.DenoPath = newPath));
                if (denoResult == 0)
                {
                    deno.State = VersionState.Checking;
                    var version = await GetCurrentDenoVersionAsync(settingsService);
                    deno.CurrentVersion = version;
                    deno.State = VersionState.UpToDate;
                    LogService.LogInformation($"Deno successfully updated to version {version}");
                }
                else
                {
                    deno.State = VersionState.Error;
                    fails++;
                }
            }


            if (fails == 0)
            {
                settingsService.CurrentSettings.Update.LastChecked = DateTime.Now;
                await settingsService.SaveAsync();
                return 0;
            }
            else if (fails == updatesNeeded)
            {
                return 2; // do not record update time if all failed
            }
            else if (fails > 0) // 0 and all handled, return mixed
            {
                settingsService.CurrentSettings.Update.LastChecked = DateTime.Now;
                await settingsService.SaveAsync();
                return 3;
            }

            return 4;
        }

        public static async Task<int> InstallDependencies(SettingsService settingsService, GeneralSettingsViewModel pathSettings)
        {
            // return codes
            // 0 = suceess, all installations succeeded
            // 1 = failed, all installations failed
            // 2 = success (partial), some installations failed
            // 3 = success (partial), some installations failed
            // 99 = unexpected result

            var versions = settingsService.CurrentSettings.Update.Versions;
            var ytdlp = versions.First(v => v.Name.Equals("yt-dlp"));
            var ffmpeg = versions.First(v => v.Name.Equals("FFmpeg"));
            var deno = versions.First(v => v.Name.Equals("Deno"));

            try
            {
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var dependencyFolder = Path.Combine(appData, "Bobbit\\dependencies");
                Directory.CreateDirectory(dependencyFolder);
                var architecture = RuntimeInformation.OSArchitecture.ToString();

                int installationsNeeded = 0;
                int fails = 0;

                string? existingYtdlp = Directory.GetFiles(dependencyFolder, "yt-dlp.exe", SearchOption.AllDirectories).FirstOrDefault();
                //LogService.LogDebug(existingYtdlp ?? "was null");
                if (existingYtdlp == null)
                {
                    installationsNeeded++;
                    var asset = architecture.Equals("x64", StringComparison.OrdinalIgnoreCase) ? "yt-dlp.exe" : "yt-dlp_arm64.exe";
                    var version = await GetLatestYtdlpVersionAsync();
                    var downloadUrl = $"https://github.com/yt-dlp/yt-dlp/releases/download/{version}/{asset}";
                    var destination = Path.Combine(appData, $"Bobbit\\dependencies\\ytdlp");
                    Directory.CreateDirectory(destination);
                    var ytdlpFile = Path.Combine(destination, "yt-dlp.exe");

                    ytdlp.DownloadPercent = "0%";
                    ytdlp.State = VersionState.Downloading;
                    await DownloadFileAsync(downloadUrl, ytdlpFile, (percent => ytdlp.DownloadPercent = percent));

                    var checksumUrl = $"https://github.com/yt-dlp/yt-dlp/releases/download/{version}/SHA2-256SUMS";
                    var checksumContents = await _httpClient.GetStringAsync(checksumUrl);

                    string? expectedHash = GetYtdlpCheckSum(checksumContents, asset);

                    if (expectedHash == null)
                    {
                        ytdlp.State = VersionState.Error;
                        LogService.LogError(null, "Failed to retrieve yt-dlp.exe checksum.", "VersionService");
                        fails++;
                    }
                    else
                    {
                        bool isValud = await VerifyChecksumWithString(ytdlpFile, expectedHash);
                        if (!isValud)
                        {
                            ytdlp.State = VersionState.Error;
                            LogService.LogError(null, "Checksum verification failed for yt-dlp.exe.", "VersionService");
                            fails++;
                        }
                        else
                        {
                            string? ytdlpPath = Directory.GetFiles(destination, "yt-dlp.exe", SearchOption.AllDirectories).FirstOrDefault();
                            if (ytdlpPath == null)
                            {
                                ytdlp.State = VersionState.Error;
                                LogService.LogError(null, "yt-dlp.exe could not be found. Check AppData folder to debug.", "VersionService");
                                fails++;
                            }
                            else
                            {
                                // maybe check version here? for now it will be a separate call after this one
                                settingsService.CurrentSettings.Paths.YtdlpPath = ytdlpPath;
                                pathSettings.YtdlpPath = ytdlpPath;
                                ytdlp.CurrentVersion = version;
                                ytdlp.State = VersionState.UpToDate;
                                LogService.LogInformation("Yt-dlp was installed successfully.", "VersionService");
                            }
                        }
                    }
                }
                else
                {
                    if (pathSettings.YtdlpPath.Equals("Locate yt-dlp"))
                    {
                        settingsService.CurrentSettings.Paths.YtdlpPath = existingYtdlp;
                        pathSettings.YtdlpPath = existingYtdlp;
                    }

                    LogService.LogInformation("Yt-dlp is already installed. Use update instead of yt-dlp is outdated.", "VersionService");
                }

                string? existingFfmpeg = Directory.GetFiles(dependencyFolder, "ffmpeg.exe", SearchOption.AllDirectories).FirstOrDefault();
                if (existingFfmpeg == null)
                {
                    installationsNeeded++;

                    string version = await GetLatestFfmpegVersionAsync();
                    string downloadUrl = $"https://github.com/GyanD/codexffmpeg/releases/download/{version}/ffmpeg-{version}-essentials_build.zip";
                    string checksumUrl = "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip.sha256";
                    string destination = Path.Combine(appData, $"Bobbit\\dependencies\\ffmpeg\\{version}");
                    Directory.CreateDirectory(destination);
                    string zipPath = Path.Combine(destination, "ffmpeg.zip");

                    ffmpeg.DownloadPercent = "0%";
                    ffmpeg.State = VersionState.Downloading;
                    await DownloadFileAsync(downloadUrl, zipPath, (percent => ffmpeg.DownloadPercent = percent));

                    bool isValid = await VerifyChecksumWithUrlAsync(zipPath, checksumUrl);
                    if (!isValid)
                    {
                        LogService.LogError(null, "FFmpeg checksum verification failed.", "VersionService");
                        fails++;
                    }
                    else
                    {

                        ffmpeg.State = VersionState.Extracting;
                        await ZipFile.ExtractToDirectoryAsync(zipPath, destination);

                        string? ffmpegPath = Directory.GetFiles(destination, "ffmpeg.exe", SearchOption.AllDirectories).FirstOrDefault();
                        if (ffmpegPath == null)
                        {
                            LogService.LogError(null, "ffmpeg.exe could not be found. Check AppData folder to debug.", "VersionService");
                            fails++;
                        }
                        else
                        {
                            settingsService.CurrentSettings.Paths.FfmpegPath = ffmpegPath;
                            pathSettings.FfmpegPath = ffmpegPath;
                            ffmpeg.CurrentVersion = version;
                            ffmpeg.State = VersionState.UpToDate;
                            File.Delete(zipPath);
                            LogService.LogInformation("FFmpeg was installed successfully.", "VersionService");
                        }
                    }
                }
                else
                {
                    if (pathSettings.FfmpegPath.Equals("Locate ffmpeg"))
                    {
                        settingsService.CurrentSettings.Paths.FfmpegPath = existingFfmpeg;
                        pathSettings.FfmpegPath = existingFfmpeg;
                    }

                    LogService.LogInformation("FFmpeg is already installed. Use update instead if FFmpeg is outdated.", "VersionService");
                }

                string? existingDeno = Directory.GetFiles(dependencyFolder, "deno.exe", SearchOption.AllDirectories).FirstOrDefault();
                if (existingDeno == null)
                {
                    installationsNeeded++;

                    string version = await GetLatestDenoVersionAsync();

                    string asset;
                    if (architecture.Equals("x64", StringComparison.OrdinalIgnoreCase))
                        asset = "deno-x86_64-pc-windows-msvc.zip";
                    else // architecture should be ARM64 otherwise
                        asset = "deno-aarch64-pc-windows-msvc.zip";

                    string downloadUrl = $"https://github.com/denoland/deno/releases/download/v{version}/{asset}";
                    string checksumUrl = downloadUrl + ".sha256sum";
                    string destination = Path.Combine(appData, $"Bobbit\\dependencies\\deno\\{version}");
                    Directory.CreateDirectory(destination);
                    string zipPath = Path.Combine(destination, "deno.zip");

                    deno.DownloadPercent = "0%"; // set to 0, could be 100 due to previous update
                    deno.State = VersionState.Downloading;
                    await DownloadFileAsync(downloadUrl, zipPath, (percent => deno.DownloadPercent = percent));

                    bool IsValid = await VerifyChecksumWithUrlAsync(zipPath, checksumUrl);
                    if (!IsValid)
                    {
                        LogService.LogError(null, "Deno checksum verification failed.", "VersionService");
                        fails++;
                    }
                    else
                    {
                        deno.State = VersionState.Extracting;
                        await ZipFile.ExtractToDirectoryAsync(zipPath, destination);
                        string? denoPath = Directory.GetFiles(destination, "deno.exe", SearchOption.AllDirectories).FirstOrDefault();
                        if (denoPath == null)
                        {
                            LogService.LogError(null, "deno.exe could not be found. Check AppData folder to debug.", "VersionService");
                            fails++;
                        }
                        else
                        {
                            settingsService.CurrentSettings.Paths.DenoPath = denoPath;
                            pathSettings.DenoPath = denoPath;
                            deno.CurrentVersion = version;
                            deno.State = VersionState.UpToDate;
                            File.Delete(zipPath);
                            LogService.LogInformation("Deno was installed successfully.", "VersionService");
                        }
                    }
                }
                else
                {
                    if (pathSettings.DenoPath.Equals("Locate deno"))
                    {
                        settingsService.CurrentSettings.Paths.DenoPath = existingDeno;
                        pathSettings.DenoPath = existingDeno;
                    }

                    LogService.LogInformation("Deno is already installed. Use update instead if deno is outdated.", "VersionService");
                }

                if (fails == 0 && installationsNeeded == 0)
                {
                    if (settingsService.CurrentSettings.Update.Versions.Any(v => v.CurrentVersion.Equals("unknown")))
                        await CheckForUpdatesAsync(settingsService);

                    await settingsService.SaveAsync();
                    return 3;
                }
                else if (fails == 0)
                {
                    await settingsService.SaveAsync();
                    return 0;
                }
                else if (installationsNeeded == fails)
                {
                    LogService.LogError(null, "All installations failed. Check the help page and retry the installation, or install the dependencies manually.", "VersionService");
                    return 1;
                }
                else if (fails > 0)
                {
                    await settingsService.SaveAsync();
                    LogService.LogWarning("One or more installations failed. Check the help page and retry the installation, or install the dependencies manually.", "VersionService");
                    return 2;
                }
                return 99;
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Unexpected error occured while installing dependencies.", "VersionService");

                if (ytdlp.State == VersionState.Downloading || ytdlp.State == VersionState.Checking)
                    ytdlp.State = VersionState.Error;

                if (ffmpeg.State == VersionState.Downloading || ffmpeg.State == VersionState.Extracting || ffmpeg.State == VersionState.Checking)
                    ffmpeg.State = VersionState.Error;

                if (deno.State == VersionState.Downloading || deno.State == VersionState.Extracting || deno.State == VersionState.Checking)
                    deno.State = VersionState.Error;

                return 3;
            }
        }
    }
}
