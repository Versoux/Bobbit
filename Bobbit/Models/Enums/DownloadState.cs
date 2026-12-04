// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Bobbit.Models.Enums
{
    public enum DownloadState
    {
        FetchingInfo,
        Ready,
        Queued,
        Starting,
        Downloading, // generic fallback
        DownloadingVideo,
        DownloadingAudio,
        Merging,
        Cleaning,
        Completed,
        Failed,
        Paused
    }
}
