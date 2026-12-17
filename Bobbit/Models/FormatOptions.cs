// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Bobbit.Models
{
    public static class FormatOptions
    {
        public static readonly string[] DownloadTypes = ["Audio", "Video", "Thumbnail", "Video Only"];

        public static class Audio
        {
            public static readonly string[] AudioContainers = ["Auto", "mp3", "m4a", "opus", "ogg", "flac", "wav", "aac"];

            public static class AUTO
            {
                public static readonly string[] AudioCodecs = ["Auto"];
                public static readonly string[] QualityOptions = ["Highest", "Lowest"];
            }

            public static class MP3
            {
                public static readonly string[] AudioCodecs = ["mp3"];
                public static readonly string[] QualityOptions = ["Highest", "320kbps", "256kbps", "192kbps", "128kbps", "96kbps", "Lowest"];
            }

            public static class M4A
            {
                public static readonly string[] AudioCodecs = ["aac"];
                public static readonly string[] QualityOptions = ["Highest", "320kbps", "192kbps", "128kbps", "Lowest"];
            }

            public static class OPUS
            {
                public static readonly string[] AudioCodecs = ["opus"];
                public static readonly string[] QualityOptions = ["Highest", "320kbps", "192kbps", "128kbps", "96kbps", "Lowest"];
            }

            public static class OGG
            {
                public static readonly string[] AudioCodecs = ["vorbis"];
                public static readonly string[] QualityOptions = ["Highest", "320kbps", "192kbps", "128kbps", "Lowest"];
            }

            public static class FLAC
            {
                public static readonly string[] AudioCodecs = ["flac"];
                // lossless is an array despite being one item because of functions pulling FirstOrDefault
                public static readonly string[] QualityOptions = ["Lossless"];
                // compression => 0 = fastest/largest & 8 = slowest/smallest
                // compression is stored as a string for the sake of the args builder and less int/string parsing
                public static readonly string[] CompressionLevel = ["8", "7", "6", "5", "4", "3", "2", "1", "0"];
            }

            public static class WAV
            {
                public static readonly string[] AudioCodecs = ["pcm"];
                public static readonly string[] QualityOptions = ["Lossless"];
            }

            public static class AAC
            {
                public static readonly string[] AudioCodecs = ["aac"];
                public static readonly string[] QualityOptions = ["Highest", "320kbps", "192kbps", "128kbps", "Lowest"];
            }
        }


        public static class Video
        {
            public static readonly string[] VideoContainers = ["Auto", "mp4", "mkv", "webm", "mov"];

            public static class MP4
            {
                public static readonly string[] VideoCodecs = ["h264", "h265", "av1"]; //vp9 removed
                public static readonly string[] AudioCodecs = ["aac", "mp3"];
                public static readonly string[] VideoQualityOptions = ["Highest", "2160p", "1440p", "1080p", "720p", "480p", "360p", "Lowest"];
                public static readonly string[] AudioQualityOptions = ["Highest", "320kbps", "192kbps", "128kbps", "Lowest"];
            }

            public static class MKV
            {
                public static readonly string[] VideoCodecs = ["h264", "h265", "av1", "vp9"];
                public static readonly string[] AudioCodecs = ["aac", "mp3", "opus", "flac", "vorbis"];
                public static readonly string[] VideoQualityOptions = ["Highest", "2160p", "1440p", "1080p", "720p", "480p", "360p", "Lowest"];
                public static readonly string[] AudioQualityOptions = ["Highest", "320kbps", "192kbps", "128kbps", "Lowest"];
            }

            public static class WEBM
            {
                public static readonly string[] VideoCodecs = ["vp9", "av1", "vp8"];
                public static readonly string[] AudioCodecs = ["opus", "vorbis"];
                public static readonly string[] VideoQualityOptions = ["Highest", "2160p", "1440p", "1080p", "720p", "480p", "360p", "Lowest"];
                public static readonly string[] AudioQualityOptions = ["Highest", "320kbps", "192kbps", "128kbps", "Lowest"];
            }

            public static class MOV
            {
                public static readonly string[] VideoCodecs = ["h264", "h265"];
                public static readonly string[] AudioCodecs = ["aac", "mp3"];
                public static readonly string[] VideoQualityOptions = ["Highest", "2160p", "1440p", "1080p", "720p", "480p", "360p", "Lowest"];
                public static readonly string[] AudioQualityOptions = ["Highest", "320kbps", "192kbps", "128kbps", "Lowest"];
            }
        }

        public static class Thumbnail
        {
            public static readonly string[] ThumbnailConversionOptions = ["Do not convert", "Convert to jpg", "Convert to png", "Convert to webp"];
            public static readonly string[] ThumbnailContainers = ["Auto", "jpg", "png", "webp"];

            public static class JPG
            {
                public static readonly string[] QualityOptions = ["Highest", "High", "Medium", "Low"];
            }

            public static class PNG
            {
                public static readonly string[] QualityOptions = ["Lossless"];
            }

            public static class WEBP
            {
                public static readonly string[] QualityOptions = ["Highest", "High", "Medium", "Low"];
            }
        }

        public static string[] GetFileTypeOptions(string downloadType) => downloadType switch
        {
            "Audio" => FormatOptions.Audio.AudioContainers,
            "Video" or "Video Only" => FormatOptions.Video.VideoContainers,
            "Thumbnail" => FormatOptions.Thumbnail.ThumbnailContainers,

            _ => []
        };

        public static string[] GetQualityOptions(string fileType) => fileType switch
        {
            // audio
            "mp3" => FormatOptions.Audio.MP3.QualityOptions,
            "m4a" => FormatOptions.Audio.M4A.QualityOptions,
            "opus" => FormatOptions.Audio.OPUS.QualityOptions,
            "ogg" or "vorbis" => FormatOptions.Audio.OGG.QualityOptions,
            "flac" => FormatOptions.Audio.FLAC.QualityOptions,
            "wav" or "pcm" => FormatOptions.Audio.WAV.QualityOptions,
            "aac" => FormatOptions.Audio.AAC.QualityOptions,

            // video
            "mp4" => FormatOptions.Video.MP4.VideoQualityOptions,
            "mov" => FormatOptions.Video.MOV.VideoQualityOptions,
            "mkv" => FormatOptions.Video.MKV.VideoQualityOptions,
            "webm" => FormatOptions.Video.WEBM.VideoQualityOptions,

            // thumbnail
            "jpg" => FormatOptions.Thumbnail.JPG.QualityOptions,
            "png" => FormatOptions.Thumbnail.PNG.QualityOptions,
            "webp" => FormatOptions.Thumbnail.WEBP.QualityOptions,

            "Auto" => ["Highest", "Lowest"],

            _ => []
        };

        public static string[] GetVideoCodecOptions(string fileType) => fileType switch
        {
            "mp4" => FormatOptions.Video.MP4.VideoCodecs,
            "mov" => FormatOptions.Video.MOV.VideoCodecs,
            "mkv" => FormatOptions.Video.MKV.VideoCodecs,
            "webm" => FormatOptions.Video.WEBM.VideoCodecs,

            "Auto" => ["Auto"],

            _ => []
        };

        public static string[] GetAudioCodecOptions(string fileType) => fileType switch
        {
            // audio
            "mp3" => FormatOptions.Audio.MP3.AudioCodecs,
            "m4a" => FormatOptions.Audio.M4A.AudioCodecs,
            "opus" => FormatOptions.Audio.OPUS.AudioCodecs,
            "ogg" => FormatOptions.Audio.OGG.AudioCodecs,
            "flac" => FormatOptions.Audio.FLAC.AudioCodecs,
            "wav" => FormatOptions.Audio.WAV.AudioCodecs,
            "aac" => FormatOptions.Audio.AAC.AudioCodecs,

            // video
            "mp4" or "mov" => FormatOptions.Video.MP4.AudioCodecs,
            "mkv" => FormatOptions.Video.MKV.AudioCodecs,
            "webm" => FormatOptions.Video.WEBM.AudioCodecs,

            "Auto" => ["Auto"],

            _ => []
        };

        public static string[] GetSubtitleFormats()
        {
            return
            [
                "SubRip (.srt)",
                "WebVTT (.vtt)",
                "Advanced SubStation Alpha (.ass)",
                "Timed Text Markup (.ttml)",
                "JSON (.json)",
            ];
        }
    }
}