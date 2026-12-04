// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Bobbit.Helpers
{
    public class Parsers
    {
        public static string ParseBytes(string value) // convert bytes to MB
        {
            if (string.IsNullOrWhiteSpace(value) || value == "NA") return "0";

            return $"{(double.Parse(value) / 1024 / 1024),0:0.0}";
        }
    }
}
