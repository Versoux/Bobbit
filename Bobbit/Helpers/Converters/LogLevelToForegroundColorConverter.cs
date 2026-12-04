// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models.Enums;
using System.Globalization;
using System.Windows.Data;
using Wpf.Ui.Appearance;

namespace Bobbit.Helpers.Converters
{
    public class LogLevelToForegroundColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string color = "ededed";
            if (ApplicationThemeManager.GetAppTheme() == ApplicationTheme.Dark)
            {
                color = value switch
                {
                    LogLevel.Info => "#00bbff",
                    LogLevel.Debug => "#b68cff",
                    LogLevel.Warning => "#ffd68f",
                    LogLevel.Error => "#ff3838",
                    LogLevel.Fatal => "#f768c3",
                    _ => "#ededed"
                };
            }
            else
            {
                color = value switch
                {
                    LogLevel.Info => "#113b7a",
                    LogLevel.Debug => "#481b69",
                    LogLevel.Warning => "#9c5703",
                    LogLevel.Error => "#6e1313",
                    LogLevel.Fatal => "#660a66",
                    _ => "#ededed"
                };
            }
            return color;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
