// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Commands;
using Bobbit.Helpers.Extensions;
using Bobbit.Models;
using Bobbit.Models.Interfaces;
using Bobbit.Services;
using Bobbit.ViewModels.SettingsViewModels;
using Bobbit.Views;
using Bobbit.Views.Controls;
using Bobbit.Views.Controls.DownloadView;
using Bobbit.Views.Controls.SettingsView;
using System.Diagnostics;
using System.IO;
using System.Windows.Input;
using Wpf.Ui;
using Wpf.Ui.Controls;

namespace Bobbit.ViewModels
{
    public class MainWindowViewModel : BaseViewModel
    {
        private SettingsService _settingsService;
        private readonly INotificationService _notificationService;
        private readonly IContentDialogService _dialogService;
        private Dictionary<string, object> ApplicationViews;
        public FormatPresetSettingsViewModel DownloadVmFormatOpt { get; set; } = new();
        public object SettingsViewTop { get => new SettingsViewTop(); }

        public object NavigationPanel { get => new NavigationPanel(); }
        public bool IsNavOpen { get; set; } = true;
        private int _navigationWidth = 200;
        public int NavigationWidth
        {
            get => _navigationWidth;
            set { _navigationWidth = value; OnPropertyChanged(); }
        }
        private void ToggleNavView()
        {
            if (IsNavOpen)
            {
                NavigationWidth = 50;
                IsNavOpen = false;
            }
            else
            {
                NavigationWidth = 200;
                IsNavOpen = true;
            }
        }

        private bool IsPresetValid(ICustomPreset preset, IList<ICustomPreset> userPresets)
        {
            if (string.IsNullOrWhiteSpace(((ICustomPreset)preset).Name))
            {
                _notificationService.Warning("Name is empty", "Enter a preset name and try again");
                return false;
            }
            if (userPresets.Any(p => (p.Name).Equals(((ICustomPreset)preset).Name, StringComparison.OrdinalIgnoreCase)))
            {
                // extra check from preset manager is unnecessary here because these will all be new presets
                _notificationService.Warning("A preset with this name already exists", "Change the name and try again");
                return false;
            }
            if (((ICustomPreset)preset).Name.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
            {
                _notificationService.Warning("Preset name cannot be \"None\"", "Change the name and try again");
                return false;
            }

            return true;
        }


        private bool _isSettingsSelected = false;
        public bool IsSettingsSelected
        {
            get => _isSettingsSelected;
            set { _isSettingsSelected = value; OnPropertyChanged(); }
        }

        public bool AnySettingsDirty => SettingsViews.Values.Any(s => ((ISettingsView)s).IsDirty);

        private async Task SaveSettingsAsync()
        {
            foreach (var value in SettingsViews.Values)
            {
                if (value is ISettingsView view)
                    view.SaveSettings();
            }

            await _settingsService.SaveAsync();
            _notificationService.Success("Settings saved", "Changes will take effect on unstarted downloads");
        }

        public List<string> SettingsMenus { get; } = ["Appearance", "Download", "Network", "Cookies", "Paths", "Dependencies"];
        private string _selectedSettingsMenu = "Appearance";
        public string SelectedSettingsMenu
        {
            get => _selectedSettingsMenu;
            set
            {
                _selectedSettingsMenu = value; OnPropertyChanged();
                _ = SetViewAsync(value);
            }
        }

        public Dictionary<string, object> SettingsViews;

        private object _currentView = new();
        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public async Task SetViewAsync(string viewName)
        {
            if (!SettingsViews.Keys.Contains(viewName) && CurrentView is ISettingsView view && AnySettingsDirty)
            {
                Debug.WriteLine("There are unsaved changes");

                var result = await _dialogService.ShowAsync(new ContentDialog()
                {
                    Title = "There are unsaved changes",
                    Content = "Save them now?",
                    PrimaryButtonText = "Save",
                    SecondaryButtonText = "Discard",
                    CloseButtonText = "Go back"
                },
                CancellationToken.None);

                switch (result)
                {
                    case ContentDialogResult.Primary:
                        await SaveSettingsAsync();
                        break;

                    case ContentDialogResult.Secondary:
                        foreach (var value in SettingsViews.Values)
                        {
                            if (value is ISettingsView settingsView)
                                settingsView.RevertSettings();

                            if (value is AppearanceSettingsViewModel appearance)
                                appearance.ApplyTheme();
                        }
                        break;

                    case ContentDialogResult.None:
                        return;
                }
            }


            if (ApplicationViews.TryGetValue(viewName, out var newView))
                CurrentView = newView;
            else if (SettingsViews.TryGetValue(viewName, out newView))
            {
                if (newView is DownloadSettingsViewModel downloadSettings)
                    downloadSettings.GetFormatPresets();

                CurrentView = newView;
            }

            if (CurrentView is ISettingsView)
                IsSettingsSelected = true;
            else
                IsSettingsSelected = false;
        }

        private void LoadSettings()
        {
            if (_settingsService.CurrentSettings.Appearance.MinimizeNavOnStartup && IsNavOpen)
                ToggleNavView();
        }

        public ICommand ToggleNavigationPanel { get; }
        public ICommand OpenHelpView { get; }
        public ICommand OpenLogView { get; }
        public ICommand OpenDownloadView { get; }
        public ICommand OpenSettingsView { get; }
        public ICommand OpenPresetView { get; }
        public ICommand OpenDonations { get; }

        // settingsview commands
        public ICommand SaveSettings { get; }
        public ICommand RevertSettings { get; }
        public ICommand ResetSettings { get; } // only affects current settings view    

        // extended options commands
        public ICommand OpenExtendedOptions { get; }
        public ICommand ResetExtendedOptions { get; }
        public ICommand SaveNewPreset { get; }

        // for UpdateSettingsView
        public ICommand UpdateAll { get; }
        public ICommand InstallDependencies { get; }

        public MainWindowViewModel(SettingsService settingsService, INotificationService notificationService, IContentDialogService dialogService)
        {
            _settingsService = settingsService;
            _notificationService = notificationService;
            _dialogService = dialogService;

            // updateAll and installDependencies have to be defined before dependency view initializes
            // both ICommands are here so they can also be aware of the download view
            UpdateAll = new RelayCommandAsync(async _ =>
            {
                if (ApplicationViews == null || SettingsViews == null) return;

                var downloadView = ApplicationViews["MultiDownload"] as DownloadViewModel;
                var updateView = SettingsViews["Dependencies"] as UpdateSettingsViewModel;
                var pathsView = SettingsViews["Paths"] as GeneralSettingsViewModel;

                if (downloadView == null || updateView == null || pathsView == null)
                {
                    LogService.LogError(null, "Download and update view models returned null.", this);
                    _notificationService.Error("Error", "Download or update view model has not been initialized.");
                    return;
                }

                if (downloadView.IsUpdating || updateView.IsUpdating)
                {
                    LogService.LogWarning("Updates already in progress. New update request ignored.", this);
                    _notificationService.Warning("Cannot do that right now", "Updates are already in progress.");
                    return;
                }

                if (downloadView.AnyDownloading)
                {
                    LogService.LogWarning("Updates could not start because downloads are in progress.", this);
                    _notificationService.Warning("Updates could not start", "Cannot update while downlads are in progress.");
                    return;
                }

                var result = await VersionService.UpdateOutdatedAsync(settingsService, pathsView);
                updateView.UpdateLastChecked();

                switch (result)
                {
                    case 0:
                        _notificationService.Success("Updates complete", "All updates completed successfully");
                        break;
                    case 1:
                        _notificationService.Success("Everything is up to date", "No updates required");
                        break;
                    case 2:
                        _notificationService.Error("Updates failed", "Check logs for more details");
                        break;
                    case 3:
                        _notificationService.Warning("Updates results are mixed", "Check logs for more details");
                        break;
                    default:
                        _notificationService.Error("Updates failed", "An unexpected error occurred");
                        break;
                }
            });

            InstallDependencies = new RelayCommandAsync(async _ =>
            {
                if (SettingsViews == null) return;
                var pathSettings = SettingsViews["Paths"] as GeneralSettingsViewModel;

                if (pathSettings == null) return;
                int result = await VersionService.InstallDependencies(_settingsService, pathSettings);

                switch (result)
                {
                    case 0:
                        _notificationService.Success("Dependencies installed", "All dependencies installed successfully");
                        break;
                    case 1:
                        _notificationService.Error("Dependency installation failed", "Check the logs and try again from the update settings", 10);
                        break;
                    case 2:
                        _notificationService.Warning("Installation results mixed", "Check the logs and try installing the rest from the update settings", 10);
                        break;
                    case 3:
                        _notificationService.Success("Dependencies already exist", "You're all set!");
                        break;
                    default:
                        _notificationService.Error("Unexpected error occured", "Dependency installation failed. Check the logs for more details", 5);
                        break;
                }
            });

            ApplicationViews = new Dictionary<string, object>
            {
                {"PresetManager", new PresetManagerViewModel(_settingsService, _notificationService, _dialogService) },
                {"MultiDownload", new DownloadViewModel(_settingsService, _notificationService, (FormatPresetSettingsViewModel)DownloadVmFormatOpt, _dialogService) },
                {"ExtendedOptions", new ExtendedOptions() },
                {"DownloadVmFormatOpt", new FormatPresetSettingsViewModel() },
                {"Help", new HelpView()},
                {"Log", new ApplicationLogViewModel() },
            };

            SettingsViews = new Dictionary<string, object>
            {
                {"Appearance", new AppearanceSettingsViewModel(_settingsService, _notificationService)},
                {"Download", new DownloadSettingsViewModel(_settingsService)},
                {"Network", new NetworkSettingsViewModel(_settingsService, _notificationService)},
                {"Cookies", new CookieSettingsViewModel(_settingsService, _dialogService)},
                {"Paths", new GeneralSettingsViewModel(_settingsService)},
                {"Dependencies", new UpdateSettingsViewModel(_settingsService, UpdateAll, InstallDependencies)},
            };

            LoadSettings();
            FirstTimeSetup();

            CurrentView = ApplicationViews["MultiDownload"];

            ToggleNavigationPanel = new RelayCommand(_ =>
            {
                if (IsSettingsSelected)
                {
                    _notificationService.Info("Minimize not allowed", "Navigation cannot be minimized while settings are open");
                    return;
                }

                ToggleNavView();
            });

            OpenDownloadView = new RelayCommandAsync(async _ =>
            {
                var previousView = CurrentView; // NOTE: this could be used to implement a back button in the nav view
                await SetViewAsync("MultiDownload");

                if (CurrentView is DownloadViewModel downloadVm)
                {
                    if (previousView is ExtendedOptions)
                        downloadVm.UpdateDownloadViewOptions();
                    else if (previousView is not DownloadViewModel) // prevents unnecessary preset reloading
                        downloadVm.Refresh();
                }
            });

            OpenExtendedOptions = new RelayCommandAsync(async _ =>
            {
                if (CurrentView is DownloadViewModel downloadVm)
                    downloadVm.UpdateExtendedOptions();

                if (ApplicationViews.TryGetValue("DownloadVmFormatOpt", out var formatView))
                {
                    var formatVm = ((FormatPresetSettingsViewModel)formatView);

                    formatVm.GetCustomSponsorblockPresets(_settingsService.CurrentSettings.UserPresets);
                    await SetViewAsync("ExtendedOptions");
                }
            });

            ResetExtendedOptions = new RelayCommandAsync(async _ =>
            {
                var result = await _dialogService.ConfirmResetAsync();

                if (result == ContentDialogResult.Primary)
                {
                    if (CurrentView is ExtendedOptions && DownloadVmFormatOpt != null)
                    {
                        ((FormatPresetSettingsViewModel)DownloadVmFormatOpt).Reset();
                    }
                }
                else return;
            });

            SaveNewPreset = new RelayCommandAsync(async _ =>
            {
                if (CurrentView is ExtendedOptions && DownloadVmFormatOpt != null)
                {
                    var preset = ((FormatPresetSettingsViewModel)DownloadVmFormatOpt).ToPreset();
                    var userPresets = _settingsService.CurrentSettings.UserPresets;

                    if (!IsPresetValid((ICustomPreset)preset, userPresets)) return;

                    ((ICustomPreset)preset).Id = Guid.NewGuid().ToString();
                    userPresets.Add(((ICustomPreset)preset));
                    await _settingsService.SaveAsync();

                    if (ApplicationViews.TryGetValue("MultiDownload", out var view))
                    {
                        ((DownloadViewModel)view).LoadRecentlySavedPreset(((ICustomPreset)preset).Name);
                        CurrentView = view;
                    }
                }
            });

            OpenSettingsView = new RelayCommandAsync(async _ =>
            {
                if (!IsNavOpen)
                    ToggleNavView();

                await SetViewAsync(SelectedSettingsMenu);
            });

            OpenPresetView = new RelayCommandAsync(async _ =>
            {
                await SetViewAsync("PresetManager");
                if (CurrentView is PresetManagerViewModel presetVm)
                    presetVm.ApplyFilters();
            });

            SaveSettings = new RelayCommandAsync(async _ => await SaveSettingsAsync());

            RevertSettings = new RelayCommand(_ =>
            {
                if (CurrentView is ISettingsView view)
                    view.RevertSettings();
            });

            ResetSettings = new RelayCommandAsync(async _ =>
            {
                var result = await _dialogService.ConfirmResetAsync();

                if (result == ContentDialogResult.Primary)
                {
                    if (CurrentView is ISettingsView view)
                    {
                        view.ResetSettings();
                        await _settingsService.SaveAsync();
                        view.LoadSettingsAsync();
                    }
                }
                else return;
            });

            OpenHelpView = new RelayCommandAsync(async _ => await SetViewAsync("Help"));
            OpenLogView = new RelayCommandAsync(async _ => await SetViewAsync("Log"));
            OpenDonations = new RelayCommand(_ => Process.Start(new ProcessStartInfo { FileName = "https://www.ko-fi.com/versoux", UseShellExecute = true }));
        }

        private async void FirstTimeSetup()
        {
            if (_settingsService.CurrentSettings.FirstLaunch)
            {
                _notificationService.Info("First time setup started...", "Please wait while dependencies are installed", 5);

                if (InstallDependencies.CanExecute(this))
                    InstallDependencies.Execute(this);
                else
                    _notificationService.Error("Failed to start dependency installation", "Try again through the dependency settings", 5);

                var sbPreset1 = SponsorblockPreset.RemovePromotions();
                var sbPreset2 = SponsorblockPreset.RemoveEverything();
                var sbPreset3 = SponsorblockPreset.MarkEverything();

                sbPreset1.Id = Guid.NewGuid().ToString();
                sbPreset2.Id = Guid.NewGuid().ToString();
                sbPreset3.Id = Guid.NewGuid().ToString();

                _settingsService.CurrentSettings.UserPresets.Add(sbPreset1);
                _settingsService.CurrentSettings.UserPresets.Add(sbPreset2);
                _settingsService.CurrentSettings.UserPresets.Add(sbPreset3);

                var userFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                var downloadsFolder = Path.Combine(userFolder, "Downloads");
                var compatPreset = new FormatPreset
                {
                    Name = "Compatibility",
                    Id = Guid.NewGuid().ToString(),
                    CustomArgsOnly = true,
                    CustomArgs = $"-P \"{downloadsFolder}\""
                };

                _settingsService.CurrentSettings.UserPresets.Add(compatPreset);

                // impersonation options are loaded like this on first launch because they will fail otherwise (ytdlp missing)
                var network = SettingsViews["Network"] as NetworkSettingsViewModel;
                if (network != null)
                    network.LoadImpersonationOptionsAsync();

                _settingsService.CurrentSettings.FirstLaunch = false;
                await _settingsService.SaveAsync();
            }
        }
    }
}
