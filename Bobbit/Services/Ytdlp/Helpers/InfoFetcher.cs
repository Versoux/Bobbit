// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Text.Json;

namespace Bobbit.Services.Ytdlp.Helpers
{
    public static class InfoFetcher
    {
        public static long? GetEstimatedFileSize(JsonElement formatEntry)
        {
            if (formatEntry.TryGetProperty("filesize", out var exact) && exact.ValueKind == JsonValueKind.Number)
                return exact.GetInt64();

            if (formatEntry.TryGetProperty("filesize_approx", out var approx) && approx.ValueKind == JsonValueKind.Number)
                return approx.GetInt64();

            return null;
        }
    }
}
