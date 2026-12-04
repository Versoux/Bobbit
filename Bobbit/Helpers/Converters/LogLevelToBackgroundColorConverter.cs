// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models.Enums;
using System.Globalization;
using System.Windows.Data;
using Wpf.Ui.Appearance;

namespace Bobbit.Helpers.Converters
{
    public class LogLevelToBackgroundColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string color = "ededed";
            if (ApplicationThemeManager.GetAppTheme() == ApplicationTheme.Dark)
            {
                color = value switch
                {
                    LogLevel.Info => "#133470",
                    LogLevel.Debug => "#423757",
                    LogLevel.Warning => "#856735",
                    LogLevel.Error => "#612b2b",
                    LogLevel.Fatal => "#4f1339",
                    _ => "#ededed"
                };
            }
            else
            {
                color = value switch
                {
                    LogLevel.Info => "#9ec5ff",
                    LogLevel.Debug => "#d3b2eb",
                    LogLevel.Warning => "#fad9b1",
                    LogLevel.Error => "#fcb3b3",
                    LogLevel.Fatal => "#f2b3f2",
                    _ => "#ededed"
                };
            }
            return color;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
