// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Commands;
using Bobbit.Helpers;
using Bobbit.Models;
using Bobbit.Models.Enums;
using Bobbit.Models.Interfaces;
using Bobbit.Services;
using Bobbit.Services.Ytdlp;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using Wpf.Ui;
using Wpf.Ui.Controls;

namespace Bobbit.ViewModels
{
    public class DownloadViewModel : BaseViewModel
    {
        private readonly YtdlpService _ytdlService = new YtdlpService();
        private readonly SettingsService _settingsService;
        private readonly INotificationService _notificationService;
        private readonly IContentDialogService _dialogService;
        private readonly FormatPresetSettingsViewModel _extOptions;
        private SemaphoreSlim _downloadSemaphore = new SemaphoreSlim(2, 2);
        private SemaphoreSlim _queueSemaphore = new SemaphoreSlim(5, 5);
        private int SemaphoreLimit = 2;
        public bool CookiesEnabled { get => _settingsService.CurrentSettings.Cookies.UseCookies; }
        public bool ProxyEnabled { get => _settingsService.CurrentSettings.Network.UseProxy; }
        public bool CustomHeadersEnabled { get => _settingsService.CurrentSettings.Network.UseCustomHeaders; }
        public bool ImpersonationEnabled { get => _settingsService.CurrentSettings.Network.Impersonation != "Do not impersonate"; }
        public bool UpdateAvailable
        {
            get => (!_settingsService.CurrentSettings.Update.DisableUpdateWarning &&
                _settingsService.CurrentSettings.Update.Versions.Any(v => v.State == VersionState.Outdated));
        }
        public bool MissingDependencyPaths { get => _settingsService.CurrentSettings.Paths.AnyMissing; }
        public string DownloadOutputPath { get => _settingsService.CurrentSettings.Paths.DownloadOutputPath; }
        private string YtdlpPath { get => _settingsService.CurrentSettings.Paths.YtdlpPath; }

        private ObservableCollection<DownloadItem> _downloads = new();
        public ObservableCollection<DownloadItem> Downloads
        {
            get => _downloads;
            set { _downloads = value; OnPropertyChanged(); }
        }

        public string DownloadCount { get => $"{Downloads.Count} items"; }
        public bool IsQueueEmpty { get => Downloads.Count == 0; }
        public bool AnyDownloading { get => Downloads.Any(d => d.IsDownloading); }
        public int CurrentlyDownloading { get => Downloads.Count(d => d.IsDownloading); }

        private bool _isUpdating = false;
        public bool IsUpdating
        {
            get => _isUpdating;
            set { _isUpdating = value; OnPropertyChanged(); }
        }

        private string _url = string.Empty;
        public string Url
        {
            get => _url;
            set { _url = value; OnPropertyChanged(); }
        }

        public string[] DownloadTypes { get; } = FormatOptions.DownloadTypes;
        private string _selectedDownloadType = string.Empty;
        public string SelectedDownloadType
        {
            get => _selectedDownloadType;
            set
            {
                _selectedDownloadType = value; OnPropertyChanged();
                FileTypes = FormatOptions.GetFileTypeOptions(value);
                SelectedFileType = FileTypes.FirstOrDefault() ?? "not found";
            }
        }

        private string[] _fileTypes = [];
        public string[] FileTypes
        {
            get => _fileTypes;
            set { _fileTypes = value; OnPropertyChanged(); }
        }

        private string _selectedFileType = string.Empty;
        public string SelectedFileType
        {
            get => _selectedFileType;
            set
            {
                _selectedFileType = value; OnPropertyChanged();
                QualityOptions = FormatOptions.GetQualityOptions(value);

                if (!IsQualityRelevant)
                {
                    SelectedQualityOption = "Lossless";
                }
                else
                    SelectedQualityOption = QualityOptions.FirstOrDefault() ?? "not found";
            }
        }

        private string[] _qualityOptions = [];
        public string[] QualityOptions
        {
            get => _qualityOptions;
            set { _qualityOptions = value; OnPropertyChanged(); }
        }
        private string _selectedQualityOption = string.Empty;
        public string SelectedQualityOption
        {
            get => _selectedQualityOption;
            set { _selectedQualityOption = value; OnPropertyChanged(); }
        }

        private string VideoCodec = string.Empty; // stores video codec value from ext options, so it's not reset
        private string AudioCodec = string.Empty; // stores audio codec value from ext options, so it's not reset
        private string AudioQuality = string.Empty; // stores audio codec value from ext options, so it's not reset
        private string SponsorblockPreset = string.Empty; // stores selected sponsorblock value from ext options, so it's not reset

        public bool IsQualityRelevant => _selectedFileType switch
        {
            "flac" or "wav" or "png" => false,
            _ => true
        };

        private bool _isPresetModeEnabled = false;
        public bool IsPresetModeEnabled
        {
            get => _isPresetModeEnabled;
            set { _isPresetModeEnabled = value; OnPropertyChanged(); }
        }

        private List<string> _sponsorblockPresets = ["None"];
        public List<string> SponsorblockPresets
        {
            get => _sponsorblockPresets;
            set { _sponsorblockPresets = value; OnPropertyChanged(); }
        }
        private List<string> _formatPresets = ["None"];
        public List<string> FormatPresets
        {
            get => _formatPresets;
            set { _formatPresets = value; OnPropertyChanged(); }
        }

        private string _selectedFormatPreset = "None";
        public string SelectedFormatPreset
        {
            get => _selectedFormatPreset;
            set { _selectedFormatPreset = value; OnPropertyChanged(); }
        }

        private string _downloadQueueStatus = "Initializing...";
        public string QueueStatus
        {
            get => _downloadQueueStatus;
            set { _downloadQueueStatus = value; OnPropertyChanged(); }
        }

        private bool _isProcessing = false;
        public bool IsProcessing
        {
            get => _isProcessing;
            set { _isProcessing = value; OnPropertyChanged(); }
        }

        private async void UpdateDownloadSemaphore(int newLimit)
        {
            Debug.WriteLine("Semaphore updated, downloads will be affected.");

            int difference = newLimit - SemaphoreLimit;

            if (difference > 0)
            {
                _downloadSemaphore.Release(difference);
            }
            else if (difference < 0)
            {
                for (int i = 0; i < difference; i++)
                    await _downloadSemaphore.WaitAsync();
            }

            SemaphoreLimit = newLimit;
        }

        private void LoadSettings()
        {
            SelectedDownloadType = _settingsService.CurrentSettings.Download.DefaultDownloadType;
            SelectedFormatPreset = _settingsService.CurrentSettings.Download.DefaultFormatPreset;
            IsPresetModeEnabled = _settingsService.CurrentSettings.Download.LaunchInPresetMode;
            SemaphoreLimit = _settingsService.CurrentSettings.Download.MaxConcurrentDownloads;
            _downloadSemaphore = new SemaphoreSlim(SemaphoreLimit, 16);
            _downloadQueueStatus = "Ready";
        }
        public void Refresh()
        {
            // keep lists current
            GetCustomFormatPresets();
            GetCustomSponsorblockPresets();

            var maxConcurrentDownloads = _settingsService.CurrentSettings.Download.MaxConcurrentDownloads;

            if (maxConcurrentDownloads != SemaphoreLimit)
                UpdateDownloadSemaphore(maxConcurrentDownloads);
        }

        public void UpdateDownloadViewOptions()
        {
            SelectedDownloadType = _extOptions.SelectedDownloadType;
            SelectedFileType = _extOptions.SelectedFileType;
            SponsorblockPreset = _extOptions.SelectedSponsorblockPreset;

            if (SelectedDownloadType.Contains("Video"))
            {
                SelectedQualityOption = _extOptions.SelectedVideoQuality;
                VideoCodec = _extOptions.SelectedVideoCodec;
                AudioCodec = _extOptions.SelectedAudioCodec; // should not impact Video Only
                AudioQuality = _extOptions.SelectedAudioQuality;
            }
            else if (SelectedDownloadType == "Audio")
            {
                if (_extOptions.IsAudioQualityManual)
                {
                    QualityOptions = ["Custom"];
                    SelectedQualityOption = "Custom";
                }
                else
                {
                    QualityOptions = FormatOptions.GetQualityOptions(SelectedFileType);
                    SelectedQualityOption = _extOptions.SelectedAudioQuality ?? QualityOptions.FirstOrDefault() ?? "";
                }

                AudioCodec = _extOptions.SelectedAudioCodec;
            }
            else
                SelectedQualityOption = _extOptions.SelectedThumbnailQuality;

            OnPropertyChanged(string.Empty);
        }

        public void UpdateExtendedOptions()
        {
            _extOptions.SelectedDownloadType = SelectedDownloadType;
            _extOptions.SelectedFileType = SelectedFileType;

            if (SelectedDownloadType.Contains("Video"))
            {
                _extOptions.SelectedVideoQuality = SelectedQualityOption;
                _extOptions.SelectedVideoCodec = string.IsNullOrWhiteSpace(VideoCodec) ? _extOptions.VideoCodecOptions.FirstOrDefault() ?? "" : VideoCodec;
                _extOptions.SelectedAudioCodec = string.IsNullOrWhiteSpace(AudioCodec) ? _extOptions.AudioCodecOptions.FirstOrDefault() ?? "" : AudioCodec;
                _extOptions.SelectedAudioQuality = string.IsNullOrWhiteSpace(AudioQuality) ? _extOptions.AudioQualityOptions.FirstOrDefault() ?? "" : AudioQuality;
            }
            else if (SelectedDownloadType == "Audio")
            {
                if (!_extOptions.IsAudioQualityManual)
                    _extOptions.SelectedAudioQuality = SelectedQualityOption;
                _extOptions.SelectedAudioCodec = string.IsNullOrWhiteSpace(AudioCodec) ? _extOptions.AudioCodecOptions.FirstOrDefault() ?? "" : AudioCodec;
            }
            else
                _extOptions.SelectedThumbnailQuality = SelectedQualityOption;

            _extOptions.SponsorblockPresets = SponsorblockPresets;
            _extOptions.SelectedSponsorblockPreset = SponsorblockPresets.Contains(SponsorblockPreset) ? SponsorblockPreset : "None";
            _extOptions.RefreshUi();
        }

        public void GetCustomSponsorblockPresets()
        {
            SponsorblockPresets.Clear();
            SponsorblockPresets.Add("None");
            foreach (var item in _settingsService.CurrentSettings.UserPresets.Where(e => e.PresetType == "Sponsorblock"))
                SponsorblockPresets.Add(item.Name);
        }

        public void GetCustomFormatPresets()
        {
            FormatPresets.Clear();
            FormatPresets.Add("None");
            foreach (var item in _settingsService.CurrentSettings.UserPresets.Where(e => e.PresetType == "Format"))
            {
                Debug.WriteLine($"[DownloadViewModel] found FormatPreset \"{item.Name}\"");
                FormatPresets.Add(item.Name);
            }

            if (!FormatPresets.Any(p => p.Equals(SelectedFormatPreset)))
                SelectedFormatPreset = "None";
        }

        public void LoadRecentlySavedPreset(string name)
        // make the DownloadView use new preset that was saved from ExtendedOptions
        {
            GetCustomFormatPresets();

            _selectedFormatPreset = name;

            if (!_isPresetModeEnabled)
                _isPresetModeEnabled = true;
        }

        private bool IsDownloadingAllowed()
        {
            if (MissingDependencyPaths)
            {
                _notificationService.Error("Dependencies not found", "Check your path and update settings to verify they are installed", 5);
                return false;
            }

            if (IsUpdating)
            {
                _notificationService.Warning("Cannot download right now", "Downloads unavailable while updating");
                return false;
            }

            return true;
        }

        private (FormatPreset?, SponsorblockPreset?) BuildFormatOptions(DownloadItem item)
        {
            FormatPreset format;
            SponsorblockPreset sponsorblock = new();

            if (IsPresetModeEnabled)
            {
                if (SelectedFormatPreset == "None") { _notificationService.Warning("No preset selected", "Select a format preset"); return (null, null); }

                try
                {
                    var preset = _settingsService.CurrentSettings.UserPresets.First(p => p.PresetType == "Format" && p.Name == SelectedFormatPreset);
                    format = ((FormatPreset)preset);
                }
                catch (Exception ex)
                {
                    LogService.LogError(ex, "Failed to load format preset for download. Preset could not be found", this);
                    item.ErrorMessage = "Format preset failed to load";
                    item.State = DownloadState.Failed;
                    return (null, null);
                }
            }
            else
            {
                format = (FormatPreset)_extOptions.ToPreset();
            }

            if (format.SponsorblockPreset != "None")
            {
                try
                {
                    var preset = _settingsService.CurrentSettings.UserPresets.First(p => p.PresetType == "Sponsorblock" && p.Name == format.SponsorblockPreset);
                    sponsorblock = ((SponsorblockPreset)preset);
                }
                catch (Exception ex)
                {
                    LogService.LogError(ex, "Failed to load sponsorblock preset for download. Preset could not be found", this);
                    item.ErrorMessage = "Sponsorblock preset failed to load";
                    item.State = DownloadState.Failed;
                    return (null, null);
                }
            }

            return (format, sponsorblock);
        }

        private async void StartDownload(DownloadItem item)
        {
            if (!IsDownloadingAllowed()) return;
            if (item.IsDownloading) return;

            item.State = DownloadState.Queued;
            item.CancellationTokenSource = new CancellationTokenSource();

            await _downloadSemaphore.WaitAsync();

            try
            {
                if (string.IsNullOrWhiteSpace(item.DownloadArgs))
                {
                    UpdateExtendedOptions(); // make sure there are no information gaps between views

                    var (format, sponsorblock) = BuildFormatOptions(item);
                    if (format == null || sponsorblock == null) return;

                    item.DownloadArgs = ArgBuilder.Build(format, sponsorblock, _settingsService);
                }

                item.State = DownloadState.Starting;

                try
                {
                    item.DownloadTask = _ytdlService.DownloadAsync(YtdlpPath, item, item.DownloadArgs, item.CancellationTokenSource.Token);

                    await item.DownloadTask;
                }
                catch (OperationCanceledException)
                {
                    if (Downloads.Count != 0 && item != null)
                        item.State = DownloadState.Paused;
                }
            }
            finally
            {
                _downloadSemaphore.Release();
            }
        }

        private bool IsQueuingAllowed()
        {
            if (MissingDependencyPaths)
            {
                _notificationService.Error("Dependencies not found", "Check your path and update settings to verify they are installed", 5);
                return false;
            }

            if (IsUpdating)
            {
                _notificationService.Warning("Cannot add right now", "Cannot add to queue while updating");
                return false;
            }

            if (RemoveDownloadFromList == null || PauseOrResumeDownload == null || CopyDownloadUrl == null) return false;

            if (string.IsNullOrWhiteSpace(Url))
            {
                _notificationService.Warning("URL is empty", "Enter a URL to add it to the queue");
                return false;
            }

            return true;
        }

        private async Task HandleDuplicateItemAsync(DownloadItem item)
        {
            switch (_settingsService.CurrentSettings.Download.DupeItemOption)
            {
                case "Ask":
                    var result = await _dialogService.ShowAsync(new ContentDialog()
                    {
                        Title = $"\"{item.Title}\" is already in list",
                        Content = "Add anyways?",
                        PrimaryButtonText = "Add",
                        CloseButtonText = "Remove",
                        DefaultButton = ContentDialogButton.Primary
                    }, CancellationToken.None);

                    if (result == ContentDialogResult.Primary)
                        Downloads.Insert(0, item);
                    else if (result == ContentDialogResult.None)
                        Downloads.Remove(item);
                    break;

                case "Add":
                    Downloads.Insert(0, item);
                    break;

                case "Remove":
                    Downloads.Remove(item);
                    break;
            }
        }

        private async Task RemoveDownloadAsync(object download)
        {
            if (download is not DownloadItem item) return;

            if (item.IsDownloading)
            {
                item.CancellationTokenSource?.Cancel();

                try
                {
                    if (item.DownloadTask != null)
                        await item.DownloadTask;
                }
                catch (OperationCanceledException e)
                {
                    LogService.LogError(e, $"Cancellation for download: {item.Id} failed.");
                }

                Downloads.Remove(item);
            }
            else
            {
                Downloads.Remove(item);
            }
        }

        private async Task PauseResumeDownloadAsync(object download)
        {
            if (download is not DownloadItem item) return;

            if (item.IsDownloading)
                item.CancellationTokenSource?.Cancel(); // fot ytdlp, cancel = pause unless the download parts are deleted
            else
                StartDownload(item);
        }

        // ICommands
        public ICommand QueueDownload { get; }
        public ICommand DownloadAll { get; }
        public ICommand ClearQueue { get; }
        public ICommand ClearQueueCompleted { get; }
        public ICommand ClearQueueErrors { get; }
        public ICommand PauseAll { get; }
        public ICommand ResumeAll { get; }
        public ICommand OpenOutputPath { get; }
        public ICommand PasteClipboard { get; }
        public ICommand PasteAndAddToQueue { get; }

        // Download Item ICommands
        public ICommand RemoveDownloadFromList { get; }
        public ICommand PauseOrResumeDownload { get; } // also used to retry failed downloads
        public ICommand CopyDownloadUrl { get; }

        public DownloadViewModel(SettingsService settingsService, INotificationService notificationService, FormatPresetSettingsViewModel extOptions, IContentDialogService dialogService)
        {
            _settingsService = settingsService;
            _notificationService = notificationService;
            _dialogService = dialogService;
            _extOptions = extOptions;
            LoadSettings();
            Refresh();

            QueueDownload = new RelayCommandAsync(async _ =>
            {
                if (!IsQueuingAllowed()) return;

                IsProcessing = true;
                QueueStatus = "Fetching metadata...";
                bool anyErrors = false;

                await _queueSemaphore.WaitAsync();

                try
                {

                    await _ytdlService.QueueDownload(_settingsService, Url, async downloadItem =>
                       {
                           if (downloadItem == null) return;

                           downloadItem.RemoveDownloadFromList = RemoveDownloadFromList;
                           downloadItem.PauseOrResumeDownload = PauseOrResumeDownload;
                           downloadItem.CopyDownloadUrl = CopyDownloadUrl;

                           if (Downloads.Any(d => d.Id == downloadItem.Id))
                           {
                               await HandleDuplicateItemAsync(downloadItem);
                           }
                           else
                               Downloads.Insert(0, downloadItem);

                           OnPropertyChanged(nameof(IsQueueEmpty));
                           OnPropertyChanged(nameof(DownloadCount));
                       },
                       errorHandler =>
                       {
                           if (errorHandler) anyErrors = true;
                       });
                }
                finally
                {
                    _queueSemaphore.Release();
                }

                if (_queueSemaphore.CurrentCount == 5)
                {
                    IsProcessing = false;
                    QueueStatus = "Ready";

                    if (anyErrors) _notificationService.Error("Error(s) occurred while queuing", "Check logs for more information");
                }
            });

            PasteClipboard = new RelayCommand(_ => Url = Clipboard.GetText());

            PasteAndAddToQueue = new RelayCommandAsync(async _ =>
            {
                Url = Clipboard.GetText();
                QueueDownload.Execute(_);
            });

            DownloadAll = new RelayCommandAsync(async _ =>
            {
                foreach (var item in Downloads.Where(d => d.State == DownloadState.Ready))
                    StartDownload(item);
            });

            ClearQueue = new RelayCommand(_ =>
            {
                Downloads.Clear();
                OnPropertyChanged(nameof(IsQueueEmpty));
                OnPropertyChanged(nameof(DownloadCount));
            });

            ClearQueueCompleted = new RelayCommandAsync(async _ =>
            {
                foreach (var item in Downloads.Where(d => d.State == DownloadState.Completed).ToList())
                    Downloads.Remove(item);
            });

            ClearQueueErrors = new RelayCommandAsync(async _ =>
            {
                foreach (var item in Downloads.Where(d => d.State == DownloadState.Failed).ToList())
                    Downloads.Remove(item);
            });

            OpenOutputPath = new RelayCommand(_ =>
            {
                if (!WindowFetcher.OpenExistingWindow(DownloadOutputPath))
                    Process.Start("explorer.exe", $"{DownloadOutputPath}");
            });

            RemoveDownloadFromList = new RelayCommandAsync(async downloadItem =>
            {
                if (downloadItem == null || downloadItem is not DownloadItem) return;

                await RemoveDownloadAsync(downloadItem);

                OnPropertyChanged(nameof(IsQueueEmpty));
                OnPropertyChanged(nameof(DownloadCount));
            });

            PauseOrResumeDownload = new RelayCommandAsync(async downloadItem =>
            {
                if (downloadItem == null || downloadItem is not DownloadItem) return;

                await PauseResumeDownloadAsync(downloadItem);
            });


            PauseAll = new RelayCommandAsync(async _ =>
            {
                foreach (var item in Downloads.Where(d => d.IsDownloading || d.State == DownloadState.Queued))
                    await PauseResumeDownloadAsync(item);
            });

            ResumeAll = new RelayCommandAsync(async _ =>
            {
                foreach (var item in Downloads.Where(d => d.State == DownloadState.Paused))
                    await PauseResumeDownloadAsync(item);
            });

            CopyDownloadUrl = new RelayCommand(downloadItem => 
            {
                if (downloadItem == null || downloadItem is not DownloadItem) return;

                Clipboard.SetText(((DownloadItem)downloadItem).Url);
            });
        }
    }
}
