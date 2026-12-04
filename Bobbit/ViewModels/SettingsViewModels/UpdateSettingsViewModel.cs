// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Commands;
using Bobbit.Models;
using Bobbit.Models.Interfaces;
using Bobbit.Services;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;

namespace Bobbit.ViewModels.SettingsViewModels
{
    public class UpdateSettingsViewModel : BaseViewModel, ISettingsView
    {
        private readonly SettingsService _settingsService;
        public ObservableCollection<VersionInfo> Versions { get => _settingsService.CurrentSettings.Update.Versions; }
        public bool IsDirty => JsonSerializer.Serialize(ToSettings()) != JsonSerializer.Serialize(_settingsService.CurrentSettings.Update);
        private DateTime LastChecked { get => _settingsService.CurrentSettings.Update.LastChecked; }
        public string LastCheckedString { get => $"Versions last checked: {LastChecked.ToString()}"; }
        public void UpdateLastChecked()
        {
            OnPropertyChanged(nameof(LastCheckedString));
        }

        private bool _isChecking = false;
        public bool IsChecking
        {
            get => _isChecking;
            set { _isChecking = value; OnPropertyChanged(); }
        }

        private bool _isUpdating = false;
        public bool IsUpdating
        {
            get => _isUpdating;
            set { _isUpdating = value; OnPropertyChanged(); }
        }

        private bool _autoUpdateApp = false;
        public bool AutoUpdateApp
        {
            get => _autoUpdateApp;
            set { _autoUpdateApp = value; OnPropertyChanged(); }
        }

        private bool _disableUpdateWarning = false;
        public bool DisableUpdateWarning
        {
            get => _disableUpdateWarning;
            set { _disableUpdateWarning = value; OnPropertyChanged(); }
        }

        private UpdateSettings ToSettings() => new()
        {
            AutoUpdateApp = AutoUpdateApp,
            DisableUpdateWarning = DisableUpdateWarning,
            LastChecked = LastChecked,
            Versions = Versions,
        };

        public void SaveSettings() => _settingsService.CurrentSettings.Update = ToSettings();

        public void RevertSettings() => LoadSettingsAsync();

        public void ResetSettings() => _settingsService.CurrentSettings.Update = new();

        private async Task CheckForUpdatesAsync()
        {
            if (IsChecking)
            {
                LogService.LogWarning("Already checking for updates. New request ignored.", this);
                return;
            }
            IsChecking = true;
            await VersionService.CheckForUpdatesAsync(_settingsService);
            UpdateLastChecked();
            IsChecking = false;
        }

        public async void LoadSettingsAsync()
        {
            _autoUpdateApp = _settingsService.CurrentSettings.Update.AutoUpdateApp;
            _disableUpdateWarning = _settingsService.CurrentSettings.Update.DisableUpdateWarning;

            if (!_settingsService.CurrentSettings.FirstLaunch &&
                _settingsService.CurrentSettings.Update.LastChecked < DateTime.Now.AddMinutes(-30))
                await CheckForUpdatesAsync();

            OnPropertyChanged(string.Empty);
        }

        public ICommand CheckUpdatesButton { get; }
        public ICommand UpdateAll { get; }
        public ICommand TestButton { get; }
        public UpdateSettingsViewModel(SettingsService settingsService, ICommand updateAll, ICommand test)
        {
            _settingsService = settingsService;

            LoadSettingsAsync();

            UpdateAll = updateAll; // LastChecked updates from MainWindowViewModel

            CheckUpdatesButton = new RelayCommandAsync(async _ => await CheckForUpdatesAsync());
            TestButton = test;

        }
    }
}
