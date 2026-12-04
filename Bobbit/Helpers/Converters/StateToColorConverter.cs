// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models.Enums;
using System.Drawing;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Bobbit.Helpers.Converters
{
    public class StateToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var key = value switch
            {
                DownloadState.Paused => "SystemFillColorCautionBrush",
                DownloadState.Failed => "SystemFillColorCriticalBrush",
                DownloadState.Completed => "SystemFillColorSuccessBrush",
                _ => "AccentFillColorDefaultBrush"
            };

            return Application.Current.TryFindResource(key) ?? Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
