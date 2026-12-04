// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Bobbit.Services.Ytdlp.Helpers
{
    // Used to translate UI strings to Yt-dlp command line usable strings and vice versa
    public static class YtdlpNameConverter
    {
        public static string ImpersonateToHuman(string browser)
        {
            return browser.Replace(":", " - ");
        }

        public static string ImpersonateToYtdlp(string browser)
        {
            return browser.Replace(" - ", ":");
        }
    }
}
