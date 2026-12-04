// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Bobbit.Helpers.Converters
{
    public class ContrastForegroundConverter : IValueConverter // AI Generated
    {
        private static readonly SolidColorBrush LightForeground =
            new(Colors.White);

        private static readonly SolidColorBrush DarkForeground =
            new(Colors.Black);

        public object Convert(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            Color color = value switch
            {
                SolidColorBrush brush => brush.Color,
                Color c => c,
                _ => Colors.Transparent
            };

            double luminance = GetRelativeLuminance(color);

            // 0.179 is the standard midpoint commonly used
            // for choosing black vs. white text
            return luminance > 0.179
                ? DarkForeground
                : LightForeground;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            throw new NotSupportedException();
        }

        private static double GetRelativeLuminance(Color color)
        {
            double r = Linearize(color.R / 255.0);
            double g = Linearize(color.G / 255.0);
            double b = Linearize(color.B / 255.0);

            return
                (0.2126 * r) +
                (0.7152 * g) +
                (0.0722 * b);
        }

        private static double Linearize(double channel)
        {
            return channel <= 0.04045
                ? channel / 12.92
                : Math.Pow(
                    (channel + 0.055) / 1.055,
                    2.4);
        }
    }
}
