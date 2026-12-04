// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models.Interfaces;

namespace Bobbit.Models
{
    public class FormatPreset : ICustomPreset, IListViewItem
    {
        public string PresetType { get; } = "Format";
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string DownloadType { get; set; } = "Video";
        public string FileType { get; set; } = "mp4";
        public string VideoQuality { get; set; } = "Highest";
        public string VideoCodec { get; set; } = "h264";
        public bool RecodeVideo { get; set; } = false;
        public string AudioQuality { get; set; } = "Highest";
        public bool IsManualVbr { get; set; } = false;
        public string AudioBitrate { get; set; } = "0";
        public int AudioCompression { get; set; } = 0; // flac only
        public string AudioCodec { get; set; } = "aac";
        public string ThumbnailQuality { get; set; } = "";
        public bool EmbedMetadata { get; set; } = false;
        public bool EmbedThumbnail { get; set; } = false;
        public string ThumbnailConversion { get; set; } = "Do not convert";
        public bool EmbedChapters { get; set; } = false;
        public bool SplitByChapters { get; set; } = false;
        public bool EmbedSubtitles { get; set; } = false;
        public bool AutoSubs { get; set; } = false;
        public string SubtitleFormat { get; set; } = "SubRip (.srt)";
        public string SubtitleLanguages { get; set; } = "en";
        public bool TrimEnabled { get; set; } = false;
        public string TrimStart { get; set; } = "";
        public string TrimEnd { get; set; } = "";
        public string SponsorblockPreset { get; set; } = "";
        public bool CustomArgsOnly { get; set; } = false;
        public string CustomArgs { get; set; } = "";
        public bool IsSelected { get; set; } = false; // for multi-select compatability
    }
}
