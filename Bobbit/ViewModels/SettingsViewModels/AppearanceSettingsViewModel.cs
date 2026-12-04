// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Commands;
using Bobbit.Models;
using Bobbit.Models.Interfaces;
using Bobbit.Services;
using System.Diagnostics;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Wpf.Ui.Appearance;

namespace Bobbit.ViewModels.SettingsViewModels
{
    public class AppearanceSettingsViewModel : BaseViewModel, ISettingsView
    {
        private readonly SettingsService _settingsService;
        private readonly INotificationService _notificationService;
        public bool IsDirty => JsonSerializer.Serialize(ToSettings()) != JsonSerializer.Serialize(_settingsService.CurrentSettings.Appearance);
        public string[] Themes { get; set; } = ["System", "Light", "Dark"];
        private string _selectedTheme = string.Empty;
        public string SelectedTheme
        {
            get => _selectedTheme;
            set
            {
                _selectedTheme = value; OnPropertyChanged();
                ApplyTheme();
            }
        }

        private bool _useCustomAccentColor = false;
        public bool UseCustomAccentColor
        {
            get => _useCustomAccentColor;
            set
            {
                _useCustomAccentColor = value; OnPropertyChanged();
                ApplyTheme();
            }
        }

        private int _redSliderValue = 0;
        public int RedSliderValue
        {
            get => _redSliderValue;
            set { _redSliderValue = value; OnPropertyChanged(); CalculateHexValue(); }
        }

        private int _greenSliderValue = 0;
        public int GreenSliderValue
        {
            get => _greenSliderValue;
            set { _greenSliderValue = value; OnPropertyChanged(); CalculateHexValue(); }
        }

        private int _blueSliderValue = 0;
        public int BlueSliderValue
        {
            get => _blueSliderValue;
            set { _blueSliderValue = value; OnPropertyChanged(); CalculateHexValue(); }
        }

        private string _hexValue = "000000";
        public string HexValue
        {
            get => _hexValue;
            set
            {
                if (value.Length == 6)
                {
                    try
                    {
                        _hexValue = value; OnPropertyChanged();
                        DisplayColor = $"#{value}";
                        CalculateRGBValues(value);
                    }
                    catch (Exception ex)
                    {
                        _notificationService.Error("Error updating hex value", ex.Message);
                    }

                }
            }
        }

        private string _displayColor = $"#000000";
        public string DisplayColor
        {
            get => _displayColor;
            set { _displayColor = value; OnPropertyChanged(); }
        }

        private bool _minimizeNavOnStartup;
        public bool MinimizeNavOnStartup
        {
            get => _minimizeNavOnStartup;
            set { _minimizeNavOnStartup = value; OnPropertyChanged(); }
        }

        private void CalculateHexValue()
        {
            HexValue = $"{RedSliderValue:X2}{GreenSliderValue:X2}{BlueSliderValue:X2}";
            DisplayColor = $"#{HexValue}";
            OnPropertyChanged(nameof(HexValue));
        }

        private void CalculateRGBValues(string hex)
        {
            _redSliderValue = Convert.ToInt32(hex.Substring(0, 2), 16); OnPropertyChanged(nameof(RedSliderValue));
            _greenSliderValue = Convert.ToInt32(hex.Substring(2, 2), 16); OnPropertyChanged(nameof(GreenSliderValue));
            _blueSliderValue = Convert.ToInt32(hex.Substring(4, 2), 16); OnPropertyChanged(nameof(BlueSliderValue));
        }

        public void ApplyTheme()
        {
            ApplicationTheme theme;

            if (_selectedTheme == "System")
            {
                ApplicationThemeManager.ApplySystemTheme();
                theme = ApplicationThemeManager.GetAppTheme();
            }

            else if (_selectedTheme == "Light")
            {
                ApplicationThemeManager.Apply(ApplicationTheme.Light);
                theme = ApplicationThemeManager.GetAppTheme();
            }

            else if (_selectedTheme == "Dark")
            {
                ApplicationThemeManager.Apply(ApplicationTheme.Dark);
                theme = ApplicationThemeManager.GetAppTheme();
            }
            else { return; }

            if (_useCustomAccentColor)
                ApplyCustomAccentColor(theme);
            else
                ApplicationAccentColorManager.ApplySystemAccent();
        }

        private void ApplyCustomAccentColor(ApplicationTheme theme)
        {
            var color = (Color)ColorConverter.ConvertFromString($"#{HexValue}");

            Debug.WriteLine($"Applying: {color.R}, {color.G}, {color.B}");

            ApplicationAccentColorManager.Apply(color, theme);

            var brush = Application.Current.TryFindResource(
                "AccentFillColorDefaultBrush"
            );

            if (brush is SolidColorBrush solidBrush)
            {
                Debug.WriteLine(
                    $"Resource now: {solidBrush.Color.R}, " +
                    $"{solidBrush.Color.G}, " +
                    $"{solidBrush.Color.B}"
                );
            }
        }

        private AppearanceSettings ToSettings() => new()
        {
            Theme = SelectedTheme,
            UseCustomAccentColor = UseCustomAccentColor,
            CustomAccentColor = $"#{HexValue}",
            MinimizeNavOnStartup = MinimizeNavOnStartup
        };

        public void SaveSettings() => _settingsService.CurrentSettings.Appearance = ToSettings();

        public void RevertSettings() => LoadSettingsAsync();

        public void ResetSettings() => _settingsService.CurrentSettings.Appearance = new();

        public void LoadSettingsAsync()
        {
            _selectedTheme = _settingsService.CurrentSettings.Appearance.Theme;
            _useCustomAccentColor = _settingsService.CurrentSettings.Appearance.UseCustomAccentColor;
            HexValue = _settingsService.CurrentSettings.Appearance.CustomAccentColor.Substring(1, 6); // Remove # from stored color value
            _minimizeNavOnStartup = _settingsService.CurrentSettings.Appearance.MinimizeNavOnStartup;

            OnPropertyChanged(string.Empty);
        }

        public ICommand ApplyCustomColor { get; }
        public AppearanceSettingsViewModel(SettingsService settingsService, INotificationService notificationService)
        {
            _settingsService = settingsService;
            _notificationService = notificationService;

            LoadSettingsAsync();

            ApplyCustomColor = new RelayCommandAsync(async _ =>
            {
                try
                {
                    CalculateRGBValues(HexValue);
                    ApplyTheme();
                }
                catch
                {
                    _notificationService.Error("Error applying color", "Verify that your hex value was entered correctly");
                }

            });
        }
    }
}
