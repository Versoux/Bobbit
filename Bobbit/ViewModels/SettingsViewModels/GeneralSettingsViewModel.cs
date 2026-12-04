// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Commands;
using Bobbit.Models;
using Bobbit.Models.Interfaces;
using Bobbit.Services;
using Microsoft.Win32;
using System.Text.Json;
using System.Windows.Input;

namespace Bobbit.ViewModels.SettingsViewModels
{
    public class GeneralSettingsViewModel : BaseViewModel, ISettingsView // It might make sense to break this down into controls later on
    {
        private SettingsService _settingsService;
        public bool IsDirty => JsonSerializer.Serialize(ToSettings()) != JsonSerializer.Serialize(_settingsService.CurrentSettings.Paths);

        private string _downloadOutputPath = "Choose output destination";
        public string DownloadOutputPath
        {
            get => _downloadOutputPath;
            set { _downloadOutputPath = value; OnPropertyChanged(); }
        }

        private string _ffmpegPath = "Locate ffmpeg";
        public string FfmpegPath
        {
            get => _ffmpegPath;
            set { _ffmpegPath = value; OnPropertyChanged(); }
        }

        private string _denoPath = "Locate deno";
        public string DenoPath
        {
            get => _denoPath;
            set { _denoPath = value; OnPropertyChanged(); }
        }

        private string _ytdlpPath = "Locate yt-dlp";
        public string YtdlpPath
        {
            get => _ytdlpPath;
            set { _ytdlpPath = value; OnPropertyChanged(); }
        }

        private GeneralSettings ToSettings() => new()
        {
            DownloadOutputPath = DownloadOutputPath,
            YtdlpPath = YtdlpPath,
            FfmpegPath = FfmpegPath,
            DenoPath = DenoPath,
        };

        public void SaveSettings() => _settingsService.CurrentSettings.Paths = ToSettings();

        public void RevertSettings() => LoadSettingsAsync();

        public void ResetSettings() => _settingsService.CurrentSettings.Paths = new();

        public void LoadSettingsAsync()
        {
            _downloadOutputPath = _settingsService.CurrentSettings.Paths.DownloadOutputPath;
            _ytdlpPath = _settingsService.CurrentSettings.Paths.YtdlpPath;
            _ffmpegPath = _settingsService.CurrentSettings.Paths.FfmpegPath;
            _denoPath = _settingsService.CurrentSettings.Paths.DenoPath;

            OnPropertyChanged(string.Empty);
        }

        public ICommand ChangeDownloadOutputPath { get; }
        public ICommand ChangeYtdlpPath { get; }
        public ICommand ChangeFfmpegPath { get; }
        public ICommand ChangeDenoPath { get; }

        public GeneralSettingsViewModel(SettingsService settingsService)
        {
            _settingsService = settingsService;
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            LoadSettingsAsync();

            ChangeDownloadOutputPath = new RelayCommand(_ =>
            {
                var dialog = new OpenFolderDialog
                {
                    Title = "Choose output destination",
                    InitialDirectory = desktop,
                    Multiselect = false
                };

                if (dialog.ShowDialog() == true)
                {
                    _downloadOutputPath = dialog.FolderName;
                    OnPropertyChanged(nameof(DownloadOutputPath));
                }

            });

            ChangeYtdlpPath = new RelayCommand(_ =>
            {
                var dialog = new OpenFileDialog
                {
                    Title = "Locate yt-dlp",
                    InitialDirectory = desktop,
                    Multiselect = false
                };

                if (dialog.ShowDialog() == true)
                {
                    _ytdlpPath = dialog.FileName;
                    OnPropertyChanged(nameof(YtdlpPath));
                }

            });

            ChangeFfmpegPath = new RelayCommand(_ =>
            {
                var dialog = new OpenFileDialog
                {
                    Title = "Locate ffmpeg",
                    InitialDirectory = desktop,
                    Multiselect = false
                };

                if (dialog.ShowDialog() == true)
                {
                    _ffmpegPath = dialog.FileName;
                    OnPropertyChanged(nameof(FfmpegPath));
                }

            });

            ChangeDenoPath = new RelayCommand(_ =>
            {
                var dialog = new OpenFileDialog
                {
                    Title = "Locate deno",
                    InitialDirectory = desktop,
                    Multiselect = false
                };

                if (dialog.ShowDialog() == true)
                {
                    _denoPath = dialog.FileName;
                    OnPropertyChanged(nameof(DenoPath));
                }

            });
        }
    }
}
