// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models.Enums;
using System.Globalization;
using System.Windows.Data;

namespace Bobbit.Helpers.Converters
{
    public class StateToIndeterminateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var b = value switch
            {
                DownloadState.FetchingInfo or
                DownloadState.Starting or
                DownloadState.Merging or
                DownloadState.Cleaning => true,
                _ => false
            };

            return b;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return false;
        }
    }
}
