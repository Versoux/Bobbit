// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models.Enums;
using Bobbit.Models.Interfaces;
using System.Collections.ObjectModel;
using System.IO;

namespace Bobbit.Models
{
    public class AppSettings // reminder! load settings once and pass them
    {
        public AppearanceSettings Appearance { get; set; } = new();
        public DownloadSettings Download { get; set; } = new();
        public NetworkSettings Network { get; set; } = new();
        public CookieSettings Cookies { get; set; } = new();
        public GeneralSettings Paths { get; set; } = new();
        public UpdateSettings Update { get; set; } = new();
        public ObservableCollection<ICustomPreset> UserPresets { get; set; } = new();
        public bool FirstLaunch { get; set; } = true;
    }


    public class AppearanceSettings
    {
        public string Theme { get; set; } = "System";
        public bool UseCustomAccentColor { get; set; } = false;
        public string CustomAccentColor { get; set; } = "#FFFFFF";
        public bool MinimizeNavOnStartup { get; set; } = false;
    }

    public class DownloadSettings
    {
        public int MaxConcurrentDownloads { get; set; } = 2;
        public int ConcurrentFragments { get; set; } = 1;
        public bool LimitDownloadRate { get; set; } = false;
        public double DownloadRateLimit { get; set; } = 1;
        public string DupeItemOption { get; set; } = "Ask";
        public bool ExcludeImpliedPlaylists { get; set; } = false;
        public bool EnableQuickMetadata { get; set; } = false;
        public string DefaultDownloadType { get; set; } = "Video";
        public string DefaultFormatPreset { get; set; } = "None";
        public bool LaunchInPresetMode { get; set; } = false;
        public string CustomNameTemplate { get; set; } = string.Empty;
        public bool UseCustomNameTemplate { get; set; } = false;
    }

    public class NetworkSettings
    {
        public bool UseProxy { get; set; } = false;
        public string ProxyUrl { get; set; } = string.Empty;
        public bool UseCustomHeaders { get; set; } = false;
        public ObservableCollection<string> CustomHeaders { get; set; } = new();
        public string Impersonation { get; set; } = "Do not impersonate";
    }

    public class CookieSettings
    {
        public bool UseCookies { get; set; } = false;
        public string CookieMethod { get; set; } = "Load from file";
        public string CookiesPath { get; set; } = "Locate cookie file";
        public string SelectedBrowser { get; set; } = "firefox";
    }

    public class GeneralSettings // change to path eventually
    {
        public string DownloadOutputPath { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        public string YtdlpPath { get; set; } = "Locate yt-dlp";
        public string FfmpegPath { get; set; } = "Locate ffmpeg";
        public string DenoPath { get; set; } = "Locate deno";
        public bool AnyMissing
        {
            get // may need to refine this later
            {
                return (YtdlpPath.Equals("Locate yt-dlp") || FfmpegPath.Equals("Locate ffmpeg") || DenoPath.Equals("Locate deno"));
            }
        }
    }

    public class UpdateSettings
    {
        public bool AutoUpdateApp { get; set; } = false;
        public bool DisableUpdateWarning { get; set; } = false; // only affects download view model icon
        public DateTime LastChecked { get; set; }
        public ObservableCollection<VersionInfo> Versions { get; set; } = new ObservableCollection<VersionInfo>
        {
            new VersionInfo
            {
                Name = "yt-dlp",
                CurrentVersion = "unknown",
                LatestVersion = "unknown",
                ProjectUrl = "https://github.com/yt-dlp/yt-dlp",
                LicenseUrl = "https://www.gnu.org/licenses/gpl-3.0.html",
                License = "GPLv3+",
                State = VersionState.OutOfSync
            },

            new VersionInfo
            {
                Name = "FFmpeg",
                CurrentVersion = "unknown",
                LatestVersion = "unknown",
                ProjectUrl = "https://www.ffmpeg.org/",
                LicenseUrl = "https://www.gnu.org/licenses/gpl-3.0.html",
                License = "GPLv3+",
                State = VersionState.OutOfSync
            },

            new VersionInfo
            {
                Name = "Deno",
                CurrentVersion = "unknown",
                LatestVersion = "unknown",
                ProjectUrl = "https://deno.com/",
                LicenseUrl = "https://github.com/denoland/deno/blob/main/LICENSE.md",
                License = "MIT",
                State = VersionState.OutOfSync
            },
        };
    }

}
