// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Commands;
using Bobbit.Models;
using Bobbit.Models.Interfaces;
using Bobbit.Services;
using Microsoft.Win32;
using System.Text.Json;
using System.Windows.Input;
using Wpf.Ui;
using Wpf.Ui.Controls;

namespace Bobbit.ViewModels.SettingsViewModels
{
    public class CookieSettingsViewModel : BaseViewModel, ISettingsView
    {
        private SettingsService _settingsService;
        private IContentDialogService _dialogService;
        public bool IsDirty => JsonSerializer.Serialize(ToSettings()) != JsonSerializer.Serialize(_settingsService.CurrentSettings.Cookies);

        public string CookieWarning { get; } = "Using browser cookies allows yt-dlp to access with your account credentials. " +
            "However, some websites may restrict or suspend accounts that use automated downloading. " +
            "Yt-dlp documentation warns that YouTube accounts used with cookies may be temporarily or permanently banned.\n\n" +
            "To reduce your risk:\n" +
            "\t• Consider using a secondary account\n" +
            "\t• Avoid excessive download activity and respect the website's limits and terms of service\n" +
            "\t• Only use cookies when necessary to acces content you are authorized to view\n" +
            "\t• Do not share your account information\n" +
            "\n Enabling cookies is optional, and you are responsible for the accounts and cookies you choose to use.";

        public async Task ShowCookieWarningAsync()
        {
            if (!UseCookies || IgnoreCookieWarning) return;

            var result = await _dialogService.ShowAsync(new ContentDialog()
            {
                Title = "Warning",
                Content = CookieWarning,
                PrimaryButtonText = "I understand",
                CloseButtonText = "Nevermind"
            },
            CancellationToken.None);

            switch (result)
            {
                case ContentDialogResult.Primary:
                    // continue to cookies
                    break;

                case ContentDialogResult.None:
                    _useCookies = false; OnPropertyChanged(nameof(UseCookies));
                    break;
            }
        }

        private bool _ignoreCookieWarning = false;
        public bool IgnoreCookieWarning
        {
            get => _ignoreCookieWarning;
            set { _ignoreCookieWarning = value; OnPropertyChanged(); }

        }
        private bool _useCookies = false;
        public bool UseCookies
        {
            get => _useCookies;
            set
            {
                _useCookies = value; OnPropertyChanged();
            }
        }

        public string[] CookieMethods { get; } = ["Load from file", "Load from browser"];

        private string _selectedCookieMethod = "Load from file";
        public string SelectedCookieMethod
        {
            get => _selectedCookieMethod;
            set { _selectedCookieMethod = value; OnPropertyChanged(); }
        }

        private string _cookiePath = "Locate cookie file";
        public string CookiePath
        {
            get => _cookiePath;
            set { _cookiePath = value; OnPropertyChanged(); }
        }

        public string[] BrowserOptions { get; } =
        [
            "Firefox",
            "Chrome",
            "Chromium",
            "Edge",
            "Opera",
            "Safari",
            "Brave",
            "Vivaldi",
            "Whale",
        ];

        private string _selectedBrowser = "Firefox";
        public string SelectedBrowser
        {
            get => _selectedBrowser;
            set { _selectedBrowser = value; OnPropertyChanged(); }
        }

        private CookieSettings ToSettings() => new()
        {
            UseCookies = UseCookies,
            CookieMethod = SelectedCookieMethod,
            CookiesPath = CookiePath,
            SelectedBrowser = SelectedBrowser.ToLower(), // ytdlp requires this to be lowercase
        };

        public void SaveSettings() => _settingsService.CurrentSettings.Cookies = ToSettings();

        public void RevertSettings() => LoadSettingsAsync();

        public void ResetSettings() => _settingsService.CurrentSettings.Cookies = new();

        public void LoadSettingsAsync()
        {
            var broswerName = _settingsService.CurrentSettings.Cookies.SelectedBrowser;

            _useCookies = _settingsService.CurrentSettings.Cookies.UseCookies;
            _selectedCookieMethod = _settingsService.CurrentSettings.Cookies.CookieMethod;
            _cookiePath = _settingsService.CurrentSettings.Cookies.CookiesPath;
            _selectedBrowser = $"{char.ToUpper(broswerName[0])}{broswerName.AsSpan(1)}"; // capitalize first letter to match observable collection name

            OnPropertyChanged(string.Empty);
        }

        public ICommand ChangeCookieLocation { get; }
        public ICommand ShowCookieWarning { get; }
        public CookieSettingsViewModel(SettingsService settingsService, IContentDialogService dialogService)
        {
            _settingsService = settingsService;
            _dialogService = dialogService;

            LoadSettingsAsync();

            ChangeCookieLocation = new RelayCommand(_ =>
            {
                var dialog = new OpenFileDialog
                {
                    Title = "Locate cookie file",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    Multiselect = false
                };

                if (dialog.ShowDialog() == true)
                {
                    if (dialog.FileName != null)
                    {
                        _cookiePath = dialog.FileName;
                        OnPropertyChanged(nameof(CookiePath));
                    }
                }
            });

            ShowCookieWarning = new RelayCommandAsync(async _ => await ShowCookieWarningAsync());
        }
    }
}
