// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models.Enums;

namespace Bobbit.Models
{
    public class DownloadProgress
    {
        public double Percent { get; set; }
        public string DownloadedBytes { get; set; } = string.Empty;
        public string TotalBytes { get; set; } = string.Empty;
        public string TotalBytesEstimate { get; set; } = string.Empty;
        public string Rate { get; set; } = string.Empty;
        public string ETA { get; set; } = string.Empty;
        public DownloadState State { get; set; } = DownloadState.Downloading;
    }
}
