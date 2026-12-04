// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Bobbit.Models
{
    public class YtdlpMetaData
    {
        public string id { get; set; } = string.Empty;
        public string? title { get; set; }

        public string? thumbnail { get; set; }
        public string? track { get; set; }
        public string? fulltitle { get; set; }
        public string? playlist { get; set; }
        public string? playlist_title { get; set; }
        public string? alt_title { get; set; }
        public string? uploader { get; set; }
        public string? webpage_url { get; set; }
        public string? duration_string { get; set; }
        public double? filesize { get; set; }
        public double? filesize_approx { get; set; }
        public double? duration { get; set; }
        public int? n_entries { get; set; }

    }
}
