// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Commands;
using Bobbit.Models;
using Bobbit.Models.Interfaces;
using Bobbit.Services;
using Bobbit.Services.Ytdlp;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;

namespace Bobbit.ViewModels.SettingsViewModels
{
    public class NetworkSettingsViewModel : BaseViewModel, ISettingsView
    {
        private readonly SettingsService _settingsService;
        private readonly INotificationService _notificationService;
        public bool IsDirty => JsonSerializer.Serialize(ToSettings()) != JsonSerializer.Serialize(_settingsService.CurrentSettings.Network);

        private bool _useProxy = false;
        public bool UseProxy
        {
            get => _useProxy;
            set { _useProxy = value; OnPropertyChanged(); }
        }

        private string _proxyUrl = string.Empty;
        public string ProxyUrl
        {
            get => _proxyUrl;
            set { _proxyUrl = value; OnPropertyChanged(); }
        }

        private bool _useCustomHeaders = false;
        public bool UseCustomHeaders
        {
            get => _useCustomHeaders;
            set { _useCustomHeaders = value; OnPropertyChanged(); }
        }

        private string _customHeaderText = string.Empty;
        public string CustomHeaderText
        {
            get => _customHeaderText;
            set { _customHeaderText = value; OnPropertyChanged(); }
        }

        private ObservableCollection<string> _customHeaders = new();
        public ObservableCollection<string> CustomHeaders
        {
            get => _customHeaders;
            set { _customHeaders = value; OnPropertyChanged(); }
        }

        public string SelectedHeader { get; set; } = string.Empty;

        private bool _useExternalDownloader = false;
        public bool UseExternalDownloader
        {
            get => _useExternalDownloader;
            set { _useExternalDownloader = value; OnPropertyChanged(); }
        }

        private string _externalDownloaderUrl = string.Empty;
        public string ExternalDownloaderUrl
        {
            get => _externalDownloaderUrl;
            set { _externalDownloaderUrl = value; OnPropertyChanged(); }
        }

        private string _externalDownloaderArgs = string.Empty;
        public string ExternalDownloaderArgs
        {
            get => _externalDownloaderArgs;
            set { _externalDownloaderArgs = value; OnPropertyChanged(); }
        }

        public bool IsUsingBrowserImpersonation
        {
            get
            {
                return _selectedImpersonationOption switch
                {
                    "Do not impersonate" => false,
                    _ => true
                };
            }
        }
        public ObservableCollection<string> ImpersonationOptions { get; } = new();

        private string _selectedImpersonationOption = "Do not impersonate";
        public string SelectedImpersonationOption
        {
            get => _selectedImpersonationOption;
            set
            {
                _selectedImpersonationOption = value; OnPropertyChanged();
                OnPropertyChanged(nameof(IsUsingBrowserImpersonation));
            }
        }

        public ObservableCollection<string> OsImpersonationOptions { get; } = new();

        private string _selectedOsOption = "Mozilla Firefox";
        public string SelectedOsOption
        {
            get => _selectedOsOption;
            set { _selectedOsOption = value; OnPropertyChanged(); }
        }

        public async void LoadImpersonationOptionsAsync()
        {
            try
            {
                var targets = await YtdlpService.GetImpersonationTargetsAsync(_settingsService.CurrentSettings.Paths.YtdlpPath);

                ImpersonationOptions.Clear();
                ImpersonationOptions.Add("Do not impersonate");
                ImpersonationOptions.Add("Any supported client");

                foreach (var target in targets)
                {
                    ImpersonationOptions.Add(target.Replace(":", " - ")); // more human readable
                }
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Failed to load impersonations", this);
            }
        }

        private NetworkSettings ToSettings() => new()
        {
            UseProxy = UseProxy,
            ProxyUrl = ProxyUrl,
            UseCustomHeaders = UseCustomHeaders,
            CustomHeaders = CustomHeaders,
            Impersonation = SelectedImpersonationOption.Replace(" - ", ":"), // change to ytdlp readable
        };

        public void SaveSettings() => _settingsService.CurrentSettings.Network = ToSettings();

        public void RevertSettings() => LoadSettingsAsync();

        public void ResetSettings() => _settingsService.CurrentSettings.Network = new();

        public void LoadSettingsAsync()
        {
            _useProxy = _settingsService.CurrentSettings.Network.UseProxy;
            _proxyUrl = _settingsService.CurrentSettings.Network.ProxyUrl;
            _useCustomHeaders = _settingsService.CurrentSettings.Network.UseCustomHeaders;
            SelectedImpersonationOption = _settingsService.CurrentSettings.Network.Impersonation.Replace(":", " - "); // convert to human readable

            _customHeaders.Clear();
            foreach (var item in _settingsService.CurrentSettings.Network.CustomHeaders)
                _customHeaders.Add(item);

            OnPropertyChanged(string.Empty);
        }

        public ICommand AddHeaderToList { get; }
        public ICommand DeleteSelectedHeader { get; }
        public NetworkSettingsViewModel(SettingsService settingsService, INotificationService notificationService)
        {
            _settingsService = settingsService;
            _notificationService = notificationService;

            LoadSettingsAsync();

            if (!_settingsService.CurrentSettings.FirstLaunch) // ytdlp not installed yet, will fail every time
                LoadImpersonationOptionsAsync();

            AddHeaderToList = new RelayCommand(_ =>
            {
                if (string.IsNullOrWhiteSpace(_customHeaderText))
                {
                    _notificationService.Warning("Header is empty", "Enter a header first. Format is \"field: value\"");
                    return;
                }

                if (CustomHeaders.Any(h => h.Equals(_customHeaderText)))
                {
                    _notificationService.Warning("Header already exists", "Headers cannot be identical");
                    return;
                }

                CustomHeaders.Add(_customHeaderText);
            });

            DeleteSelectedHeader = new RelayCommand(selected =>
            {
                if (selected is string item)
                    CustomHeaders.Remove(item);
            });
        }
    }
}
