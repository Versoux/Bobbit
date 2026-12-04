// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models;
using System.Diagnostics;

namespace Bobbit.Services.Ytdlp
{
    public static class ArgBuilder
    {
        public static string Build(FormatPreset format, SponsorblockPreset sponsor, SettingsService settingsService)
        {
            var downloadArgs = new List<string>();

            if (!format.CustomArgsOnly)
            {
                BuildFormatArgs(downloadArgs, format);
                BuildEmbedArgs(downloadArgs, format);

                if (sponsor.Name != "None")
                    BuildSponsorblockArgs(downloadArgs, sponsor);

                //BuildTrimArgs(downloadArgs, format);
                BuildSettingsArgs(downloadArgs, settingsService);
            }
            BuildCustomArgs(downloadArgs, format);

            string args = string.Join(" ", downloadArgs);
            LogService.LogDebug(args, "ArgBuilder");
            return args;
        }

        private static string VideoQualityToArg(string quality) => quality switch
        {
            "Highest" => "bestvideo+bestaudio/b",
            "2160p" => "bestvideo[height<=2160]+bestaudio/b",
            "1440p" => "bestvideo[height<=1440]+bestaudio/b",
            "1080p" => "bestvideo[height<=1080]+bestaudio/b",
            "720p" => "bestvideo[height<=720]+bestaudio/b",
            "480p" => "bestvideo[height<=480]+bestaudio/b",
            "360p" => "bestvideo[height<=360]+bestaudio/b",
            "Lowest" => "worstvideo+worstaudio/w",
            _ => "bestvideo+bestaudio/b"
        };

        private static string VideoOnlyQualityToArg(string quality) => quality switch
        {
            "Highest" => "bestvideo",
            "2160p" => "bestvideo[height<=2160]",
            "1440p" => "bestvideo[height<=1440]",
            "1080p" => "bestvideo[height<=1080]",
            "720p" => "bestvideo[height<=720]",
            "480p" => "bestvideo[height<=480]",
            "360p" => "bestvideo[height<=360]",
            "Lowest" => "worstvideo",
            _ => "bestvideo"
        };

        private static string AudioQualityToArg(string quality) => quality switch
        {
            "Highest" => ("-f bestaudio/b --audio-quality 0"),
            "320kbps" => ("--audio-quality 320k"),
            "256kbps" => ("--audio-quality 256k"),
            "192kbps" => ("--audio-quality 192k"),
            "128kbps" => ("--audio-quality 128k"),
            "96kbps" => ("--audio-quality 96k"),
            "Lowest" => ("-f worstaudio/w --audio-quality 9"),
            _ => ("-f bestaudio/b --audio-quality 0")
        };

        private static void BuildFormatArgs(List<string> args, FormatPreset format)
        {
            var downloadType = format.DownloadType;
            var fileType = format.FileType;

            Debug.WriteLine($"DEUBG [ArgBuilder]: Download type is \"{downloadType}\"");

            if (downloadType == "Audio")
            {
                args.Add("-x");

                if (fileType != "Auto")
                {
                    if (fileType == "ogg")
                        args.Add($"--audio-format vorbis"); // ytdlp knows .ogg as vorbis, but .ogg remains for UI
                    else
                        args.Add($"--audio-format {format.FileType}");
                }

                if (format.IsManualVbr && format.AudioBitrate != "0")
                    args.Add($"--audio-quality {format.AudioBitrate}k");
                else
                {
                    var arg = AudioQualityToArg(format.AudioQuality);
                    args.Add(arg);
                }

            }
            else if (downloadType.Contains("Video"))
            {
                if (!downloadType.Contains("Only")) // video only
                {
                    args.Add($"-f \"{VideoQualityToArg(format.VideoQuality)}\"");
                    //args.Add("--audio-multistreams"); // turn this into an option
                }
                else
                    args.Add($"-f \"{VideoOnlyQualityToArg(format.VideoQuality)}\"");

                if (fileType != "Auto")
                {
                    if (format.RecodeVideo)
                    {
                        args.Add($"--recode-video {fileType}");
                        args.Add($"--postprocessor-args \"VideoConvertor: -c:v {format.VideoCodec}_nvenc -c:a {format.AudioCodec}\"");
                    }
                    else
                        args.Add($"--merge-output-format {fileType}");
                }
            }
            else if (downloadType == "Thumbnail")
            {
                args.Add("--write-thumbnail");
                args.Add("--skip-download");
                args.Add($"--convert-thumbnails {fileType}");
                // add thumbnail quality?
            }
        }

        private static void BuildEmbedArgs(List<string> args, FormatPreset format)
        {
            var downloadType = format.DownloadType;

            if (downloadType == "Thumbnail") return;

            if (format.EmbedThumbnail)
            {
                args.Add("--embed-thumbnail");

                if (format.ThumbnailConversion != "Do not convert")
                    args.Add($"--convert-thumbnails {format.ThumbnailConversion.Replace("Convert to ", "")}");
            }

            if (format.EmbedMetadata)
                args.Add("--embed-metadata");

            if (downloadType.Contains("Video"))
            {
                if (format.EmbedChapters)
                    args.Add("--embed-chapters");
                if (format.SplitByChapters)
                    args.Add("--split-chapters");
            }

            if (format.EmbedSubtitles)
            {
                if (format.AutoSubs)
                    args.Add("--write-auto-subs");
                else
                    args.Add("--write-subs");

                string subLangs = format.SubtitleLanguages;
                if (subLangs.Contains(","))
                    args.Add($"--sub-langs \"{subLangs.Replace(",", ".*,")}\"");
                else if (subLangs != "all")
                    args.Add($"--sub-langs \"{subLangs}.*\"");
                else
                    args.Add("--sub-langs \"all\"");

                string subFormat = format.SubtitleFormat;

                // index parenthesis
                int first = subFormat.IndexOf('(');
                int last = subFormat.IndexOf(')');
                args.Add($"--convert-subs {subFormat.Substring(first + 2, last - first - 2)}"); // get sub format without parenthesis and period

                args.Add("--embed-subs");
            }
        }

        /* Build Trim Args -- DISABLED 
        private static void BuildTrimArgs(List<string> args, FormatPreset format) // maybe just add to the end of embed args
        {
            if (format.TrimEnabled)
            {
                args.Add($"--download-sections \"*{format.TrimStart}-{format.TrimEnd}\"");
            }
        } */

        private static void BuildSponsorblockArgs(List<string> args, SponsorblockPreset sponsor)
        {
            var removeCategories = new List<string>();
            var markCategories = new List<string>();

            if (sponsor.RemoveSponsors) removeCategories.Add("sponsor");
            if (sponsor.RemoveIntro) removeCategories.Add("intro");
            if (sponsor.RemoveOutro) removeCategories.Add("outro");
            if (sponsor.RemoveSelfPromo) removeCategories.Add("selfpromo");
            if (sponsor.RemoveInteraction) removeCategories.Add("interaction");
            if (sponsor.RemovePreview) removeCategories.Add("preview");
            if (sponsor.RemoveFiller) removeCategories.Add("filler");
            if (sponsor.RemoveNonMusic) removeCategories.Add("music_offtopic");

            if (sponsor.MarkSponsors) markCategories.Add("sponsor");
            if (sponsor.MarkIntro) markCategories.Add("intro");
            if (sponsor.MarkOutro) markCategories.Add("outro");
            if (sponsor.MarkSelfPromo) markCategories.Add("selfpromo");
            if (sponsor.MarkInteraction) markCategories.Add("interaction");
            if (sponsor.MarkPreview) markCategories.Add("preview");
            if (sponsor.MarkFiller) markCategories.Add("filler");
            if (sponsor.MarkNonMusic) markCategories.Add("music_offtopic");

            // only add flags if lists are populated
            if (removeCategories.Count > 0)
                args.Add($"--sponsorblock-remove {string.Join(",", removeCategories)}");

            if (markCategories.Count > 0)
                args.Add($"--sponsorblock-mark {string.Join(",", markCategories)}");
        }

        private static void BuildCustomArgs(List<string> args, FormatPreset format)
        {
            args.Add(format.CustomArgs);
        }

        private static void BuildSettingsArgs(List<string> args, SettingsService settingsService)
        {
            var download = settingsService.CurrentSettings.Download;
            var network = settingsService.CurrentSettings.Network;
            var cookies = settingsService.CurrentSettings.Cookies;
            var path = settingsService.CurrentSettings.Paths;

            // download
            if (download.LimitDownloadRate)
                args.Add($"--limit-rate {download.DownloadRateLimit}M");

            if (download.ConcurrentFragments > 1)
                args.Add($"--concurrent-fragments {download.ConcurrentFragments}");

            if (download.UseCustomNameTemplate)
                args.Add($"-o \"{download.CustomNameTemplate}\"");
            else
                args.Add("-o \"%(title)s.%(ext)s\""); // maybe add naming options later (combobox)


            // network
            if (network.UseProxy)
                args.Add($"--proxy \"{network.ProxyUrl}\"");

            if (network.UseCustomHeaders)
            {
                foreach (var header in network.CustomHeaders)
                    args.Add($"--add-header \"{header}\"");
            }

            if (network.Impersonation != "Do not impersonate")
            {
                if (network.Impersonation == "Any supported client")
                    args.Add("--impersonate=\"\"");
                else
                    args.Add($"--impersonate \"{network.Impersonation}\"");
            }


            // cookies
            if (cookies.UseCookies)
            {
                if (cookies.CookieMethod == "Load from browser")
                    args.Add($"--cookies-from-browser {cookies.SelectedBrowser}");
                else if (cookies.CookieMethod == "Load from file")
                    args.Add($"--cookies {cookies.CookiesPath}");
            }


            // path
            args.Add($"--ffmpeg-location \"{path.FfmpegPath}\"");
            args.Add($"--js-runtimes deno:\"{path.DenoPath}\"");
            args.Add($"-P \"{path.DownloadOutputPath}\"");

        }

        public static string BuildQueueArgs(SettingsService settingsService)
        {
            List<string> queueArgs = new();

            // always active
            queueArgs.Add("--quiet");
            queueArgs.Add("--no-warnings");
            queueArgs.Add("--dump-json");
            queueArgs.Add("--flat-playlist");

            var network = settingsService.CurrentSettings.Network;
            var cookies = settingsService.CurrentSettings.Cookies;

            // network
            if (network.UseProxy)
                queueArgs.Add($"--proxy \"{network.ProxyUrl}\"");

            if (network.UseCustomHeaders)
            {
                foreach (var header in network.CustomHeaders)
                    queueArgs.Add($"--add-header \"{header}\"");
            }

            if (network.Impersonation != "Do not impersonate")
            {
                if (network.Impersonation == "Any supported client")
                    queueArgs.Add("--impersonate=\"\"");
                else
                    queueArgs.Add($"--impersonate \"{network.Impersonation}\"");
            }



            // cookies
            if (cookies.UseCookies)
            {
                if (cookies.CookieMethod == "Load from browser")
                    queueArgs.Add($"--cookies-from-browser {cookies.SelectedBrowser}");
                else if (cookies.CookieMethod == "Load from file")
                    queueArgs.Add($"--cookies {cookies.CookiesPath}");
            }

            var args = string.Join(" ", queueArgs);
            //LogService.LogDebug($"{args}", "ArgBuilder");
            return args;
        }
    }
}
