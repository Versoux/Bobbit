// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Text.Json;
using Bobbit.Models;
using Bobbit.Models.Interfaces;
using Bobbit.Services;

namespace Bobbit.ViewModels.SettingsViewModels
{
    public class DownloadSettingsViewModel : BaseViewModel, ISettingsView
    {
        private SettingsService _settingsService;
        public bool IsDirty => JsonSerializer.Serialize(ToSettings()) != JsonSerializer.Serialize(_settingsService.CurrentSettings.Download);
        public string[] DownloadTypes { get; } = FormatOptions.DownloadTypes;

        private bool _limitDownloadRate = false;
        public bool LimitDownloadRate
        {
            get => _limitDownloadRate;
            set
            {
                _limitDownloadRate = value; OnPropertyChanged();
            }
        }

        private double _downloadRateLimit = 1;
        public double DownloadRateLimit
        {
            get => _downloadRateLimit;
            set
            {
                _downloadRateLimit = Math.Clamp(value,0.01,9999); OnPropertyChanged();
            }
        }

        private int _maxConcurrentDownloads = 2;
        public int MaxConcurrentDownloads
        {
            get => _maxConcurrentDownloads;
            set
            {
                _maxConcurrentDownloads = Math.Clamp(value,1,16); OnPropertyChanged();
            }
        }

        private int _concurrentFragments = 1;
        public int ConcurrentFragments
        {
            get => _concurrentFragments;
            set
            {
                _concurrentFragments = value; OnPropertyChanged();
            }
        }

        public string[] DupeItemOptions { get => ["Ask", "Add", "Remove"]; }
        private string _selectedDupeOption = "Ask";
        public string SelectedDupeOption
        {
            get => _selectedDupeOption;
            set { _selectedDupeOption = value; OnPropertyChanged(); }
        }

        private bool _excludeImpliedPlaylists = false;
        public bool ExcludeImpliedPlaylists
        {
            get => _excludeImpliedPlaylists;
            set { _excludeImpliedPlaylists = value; OnPropertyChanged(); }
        }

        private bool _enableQuickMetadata = false;
        public bool EnableQuickMetadata
        {
            get => _enableQuickMetadata;
            set { _enableQuickMetadata = value; OnPropertyChanged(); }
        }

        private string _defaultDownloadType = "Video";
        public string DefaultDownloadType
        {
            get => _defaultDownloadType;
            set { _defaultDownloadType = value; OnPropertyChanged(); }
        }

        public List<string> FormatPresets { get; set; } = new();
        private string _defaultFormatPreset = "None";
        public string DefaultFormatPreset
        {
            get => _defaultFormatPreset;
            set { _defaultFormatPreset = value; OnPropertyChanged(); }
        }

        private bool _launchInPresetMode = false;
        public bool LaunchInPresetMode
        {
            get => _launchInPresetMode;
            set { _launchInPresetMode = value; OnPropertyChanged(); }
        }

        private bool _useCustomNameTemplate = false;
        public bool UseCustomNameTemplate
        {
            get => _useCustomNameTemplate;
            set { _useCustomNameTemplate = value; OnPropertyChanged(); }
        }

        private string _customNameTemplate = string.Empty;
        public string CustomNameTemplate
        {
            get => _customNameTemplate;
            set { _customNameTemplate = value; OnPropertyChanged(); }
        }

        public void GetFormatPresets()
        {
            FormatPresets.Clear();
            FormatPresets.Add("None");

            foreach (var preset in _settingsService.CurrentSettings.UserPresets.Where(p => p.PresetType.Equals("Format")))
                FormatPresets.Add(preset.Name);

            if (!FormatPresets.Contains(DefaultFormatPreset))
                DefaultFormatPreset = "None";
        }

        private DownloadSettings ToSettings() => new()
        {
            LimitDownloadRate = LimitDownloadRate,
            DownloadRateLimit = DownloadRateLimit,
            MaxConcurrentDownloads = MaxConcurrentDownloads,
            ConcurrentFragments = ConcurrentFragments,
            DupeItemOption = SelectedDupeOption,
            ExcludeImpliedPlaylists = ExcludeImpliedPlaylists,
            EnableQuickMetadata = EnableQuickMetadata,
            DefaultDownloadType = DefaultDownloadType,
            DefaultFormatPreset = DefaultFormatPreset,
            LaunchInPresetMode = LaunchInPresetMode,
            UseCustomNameTemplate = UseCustomNameTemplate,
            CustomNameTemplate = CustomNameTemplate,
        };

        public void SaveSettings() => _settingsService.CurrentSettings.Download = ToSettings();

        public void RevertSettings() => LoadSettingsAsync();

        public void ResetSettings() => _settingsService.CurrentSettings.Download = new();

        public void LoadSettingsAsync()
        {
            _limitDownloadRate = _settingsService.CurrentSettings.Download.LimitDownloadRate;
            _downloadRateLimit = _settingsService.CurrentSettings.Download.DownloadRateLimit;
            _maxConcurrentDownloads = _settingsService.CurrentSettings.Download.MaxConcurrentDownloads;
            _concurrentFragments = _settingsService.CurrentSettings.Download.ConcurrentFragments;
            _selectedDupeOption = _settingsService.CurrentSettings.Download.DupeItemOption;
            _excludeImpliedPlaylists = _settingsService.CurrentSettings.Download.ExcludeImpliedPlaylists;
            _enableQuickMetadata = _settingsService.CurrentSettings.Download.EnableQuickMetadata;
            _defaultDownloadType = _settingsService.CurrentSettings.Download.DefaultDownloadType;
            _defaultFormatPreset = _settingsService.CurrentSettings.Download.DefaultFormatPreset;
            _launchInPresetMode = _settingsService.CurrentSettings.Download.LaunchInPresetMode;
            _useCustomNameTemplate = _settingsService.CurrentSettings.Download.UseCustomNameTemplate;
            _customNameTemplate = _settingsService.CurrentSettings.Download.CustomNameTemplate;

            GetFormatPresets();

            OnPropertyChanged(string.Empty); // push all changes to the UI
        }

        public DownloadSettingsViewModel(SettingsService settingsService)
        {
            _settingsService = settingsService;
            LoadSettingsAsync();
        }
    }
}
