// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Commands;
using Bobbit.Helpers.Extensions;
using Bobbit.Models.Interfaces;
using Bobbit.Services;
using Bobbit.Views.Controls.PresetManagerView;
using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using Wpf.Ui;
using Wpf.Ui.Controls;

namespace Bobbit.ViewModels
{
    public class PresetManagerViewModel : BaseViewModel
    {
        private SettingsService _settingsService;
        private INotificationService _notificationService;
        private IContentDialogService _dialogService;
        private ObservableCollection<ICustomPreset> _userPresets;
        public object PresetManagerOptions { get => new PresetManagerOptions(); }
        private object? _selectedPreset;
        public object? SelectedPreset
        {
            get => _selectedPreset;
            set { _selectedPreset = value; OnPropertyChanged(); OnPropertyChanged(nameof(SelectedPresetCount)); }
        }

        private int SelectedPresetCount => CurrentPresets.Count(p => ((IListViewItem)p).IsSelected);

        public string[] PresetTypes { get; } = ["Format", "Sponsorblock"];

        public string[] PresetFilters { get; } = ["All", "Format", "Sponsorblock"];
        private string _selectedPresetFilter = "All";
        public string SelectedPresetFilter
        {
            get => _selectedPresetFilter;
            set { _selectedPresetFilter = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private string _searchTerm = "";
        public string SearchTerm
        {
            get => _searchTerm;
            set { _searchTerm = value; OnPropertyChanged(); ApplyFilters(); Debug.WriteLine($"Search term updated to: {value}"); }
        }

        private string _selectedEditPresetType = "Format";
        public string SelectedEditPresetType
        {
            get => _selectedEditPresetType;
            set { _selectedEditPresetType = value; OnPropertyChanged(); LoadPresetOptionsForType(value); }
        }

        private object _leftPanelContent = new();
        public object LeftPanelContent
        {
            get => _leftPanelContent;
            set
            {
                _leftPanelContent = value; OnPropertyChanged();
            }
        }
        private bool _isEditingPreset = false;
        public bool IsEditingPreset
        {
            get => _isEditingPreset;
            set { _isEditingPreset = value; OnPropertyChanged(); }
        }

        public Dictionary<string, object> LeftPanelOptions;

        private ObservableCollection<ICustomPreset> _currentPresets = new ObservableCollection<ICustomPreset>();
        public ObservableCollection<ICustomPreset> CurrentPresets
        {
            get => _currentPresets;
            set
            {
                _currentPresets = value;
                OnPropertyChanged();
            }
        }

        private void LoadPresetOptionsForType(string type)
        {
            var vm = LeftPanelOptions[type];
            LeftPanelContent = vm;
        }

        public void ApplyFilters()
        {
            CurrentPresets.Clear();

            if (SelectedPresetFilter == "All")
            {
                foreach (var item in _userPresets.Where(p => p.Name.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)))
                    CurrentPresets.Add(item);
            }
            else
            {
                foreach (var item in _userPresets.Where(p => p.Name.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)
                                                            && p.PresetType == SelectedPresetFilter))
                    CurrentPresets.Add(item);
            }
        }

        private bool IsPresetValid(ICustomPreset preset, IPresetViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(((ICustomPreset)preset).Name))
            {
                _notificationService.Warning("Name is empty", "Enter a preset name and try again");
                return false;
            }
            if (_userPresets.Any(p => (p.Name).Equals(((ICustomPreset)preset).Name, StringComparison.OrdinalIgnoreCase)))
            {
                ICustomPreset existing = _userPresets.First(p => p.Name.Equals(((ICustomPreset)preset).Name, StringComparison.OrdinalIgnoreCase));
                if (existing.Id != vm.EditingPresetId)
                {
                    _notificationService.Warning("A preset with this name already exists", "Change the name and try again");
                    return false;
                }
            }
            if (((ICustomPreset)preset).Name.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
            {
                _notificationService.Warning("Preset name cannot be \"None\"", "Change the name and try again");
                return false;
            }

            return true;
        }

        private static void ReplaceById(IList list, string id, object newPreset)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] is ICustomPreset existing && existing.Id == id)
                {
                    list[i] = newPreset;
                    return;
                }
            }
        }

        private void ClearPresetView()
        {
            if (LeftPanelContent is FormatPresetSettingsViewModel format)
                format.Reset();
            else if (LeftPanelContent is SponsorblockPresetViewModel sponsorblock)
                sponsorblock.Reset();

            SelectedEditPresetType = "Format";
        }

        private void ReturnToPresetList()
        {
            LeftPanelContent = LeftPanelOptions["ListView"];
            ApplyFilters();
            IsEditingPreset = false;
        }

        private async void SaveUserPresetsAsync()
        {
            _settingsService.CurrentSettings.UserPresets = _userPresets;
            await _settingsService.SaveAsync();
        }

        public ICommand CreateNewPreset { get; }
        public ICommand EditPreset { get; }
        public ICommand DeletePreset { get; }
        public ICommand SavePreset { get; }
        public ICommand ResetPreset { get; }
        public ICommand BackButton { get; }

        public PresetManagerViewModel(SettingsService settingsService, INotificationService notificationService, IContentDialogService dialogService)
        {
            _settingsService = settingsService;
            _notificationService = notificationService;
            _dialogService = dialogService;
            _userPresets = _settingsService.CurrentSettings.UserPresets;

            LeftPanelOptions = new Dictionary<string, object>
            {
                {"ListView", new PresetListView() },
                {"Format", new FormatPresetSettingsViewModel() },
                {"Sponsorblock", new SponsorblockPresetViewModel() },
            };

            LeftPanelContent = LeftPanelOptions["ListView"];
            ApplyFilters(); // populates listview

            CreateNewPreset = new RelayCommand(_ =>
            {
                ((IPresetViewModel)LeftPanelOptions["Format"]).Reset();
                ((IPresetViewModel)LeftPanelOptions["Sponsorblock"]).Reset();

                var vm = (IPresetViewModel)LeftPanelOptions["Format"];
                SelectedEditPresetType = "Format";
                ((FormatPresetSettingsViewModel)vm).GetCustomSponsorblockPresets(CurrentPresets);
                LeftPanelContent = vm;
                IsEditingPreset = true;
            });

            EditPreset = new RelayCommand(_ =>
            {
                ((IPresetViewModel)LeftPanelOptions["Format"]).Reset();
                ((IPresetViewModel)LeftPanelOptions["Sponsorblock"]).Reset();

                if (SelectedPreset == null) { _notificationService.Warning("No Preset Selected", "Select a preset"); return; }
                string pType = ((ICustomPreset)SelectedPreset).PresetType;
                var vm = (IPresetViewModel)LeftPanelOptions[pType];
                SelectedEditPresetType = pType;

                if (vm is FormatPresetSettingsViewModel)
                    ((FormatPresetSettingsViewModel)vm).GetCustomSponsorblockPresets(CurrentPresets);

                vm.LoadPreset(SelectedPreset);
                IsEditingPreset = true;
                LeftPanelContent = vm;
            });

            DeletePreset = new RelayCommandAsync(async _ =>
            {
                if (SelectedPreset == null) { _notificationService.Warning("No Preset Selected", "Select at least one preset"); return; }

                string dialogContent = $"Delete {SelectedPresetCount} presets?";

                if (SelectedPresetCount == 1)
                    dialogContent = $"Delete \"{((ICustomPreset)SelectedPreset).Name}\"?";

                var result = await _dialogService.ShowAsync(new ContentDialog
                {
                    Title = "Are you sure?",
                    Content = dialogContent,
                    PrimaryButtonText = "Delete",
                    CloseButtonText = "Cancel",

                }, CancellationToken.None);

                if (result == ContentDialogResult.Primary)
                {
                    foreach (var item in CurrentPresets.Where(p => ((IListViewItem)p).IsSelected))
                    {
                        _userPresets.Remove(item);
                        Debug.WriteLine($"{item.Name} deleted.");
                    }
                    SaveUserPresetsAsync();
                    ApplyFilters();
                    return;
                }
            });

            SavePreset = new RelayCommandAsync(async _ =>
            {
                if (LeftPanelContent is not IPresetViewModel vm) return;

                var preset = vm.ToPreset();

                if (!IsPresetValid((ICustomPreset)preset, vm)) return;

                string title, message;
                if (!string.IsNullOrWhiteSpace(vm.EditingPresetId) && _userPresets.Any(p => p.Id == vm.EditingPresetId))
                {
                    ((ICustomPreset)preset).Id = vm.EditingPresetId; // because Id is not in ToPreset(), it has to be passed here
                    ReplaceById(_userPresets, vm.EditingPresetId, preset);
                    (title, message) = ("Changes saved", "Preset changes saved successfullly");
                }
                else
                {
                    ((ICustomPreset)preset).Id = Guid.NewGuid().ToString();
                    _userPresets.Add((ICustomPreset)preset);
                    (title, message) = ("Preset created", "New preset created successfully");
                }

                SaveUserPresetsAsync();
                ClearPresetView();
                ReturnToPresetList();
                _notificationService.Success(title, message);
            });

            ResetPreset = new RelayCommand(async _ =>
            {
                var result = await _dialogService.ConfirmResetAsync();

                if (result == ContentDialogResult.Primary)
                {
                    var vm = (IPresetViewModel)LeftPanelOptions[SelectedEditPresetType];
                    vm.Reset();
                }
                else return;
            });

            BackButton = new RelayCommandAsync(async _ =>
            {
                if (LeftPanelContent is IPresetViewModel vm && vm.IsDirty)
                {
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
                            if (SavePreset.CanExecute(_))
                                SavePreset.Execute(_);
                            break;

                        case ContentDialogResult.Secondary:
                            // do nothing
                            break;

                        case ContentDialogResult.None:
                            return;
                    }
                }

                ReturnToPresetList();
            });
        }
    }
}
