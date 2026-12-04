// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models.Enums;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Bobbit.Helpers.Converters
{
    public class StateToRateVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var v = value switch
            {
                DownloadState.DownloadingVideo or
                DownloadState.Paused or
                DownloadState.Downloading or
                DownloadState.DownloadingAudio => Visibility.Visible,
                _ => Visibility.Hidden
            };

            return v;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
