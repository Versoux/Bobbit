// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models.Enums;
using Bobbit.ViewModels;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;

namespace Bobbit.Models
{
    public class VersionInfo : BaseViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string CurrentVersion { get; set; } = string.Empty;
        public string LatestVersion { get; set; } = string.Empty;
        public string ProjectUrl { get; set; } = string.Empty;
        public string LicenseUrl { get; set; } = string.Empty;
        public string License { get; set; } = string.Empty;
        public bool IsLatest { get => CurrentVersion == LatestVersion; }
        private string _downloadPercent = "0%";
        public string DownloadPercent
        {
            get => _downloadPercent;
            set { _downloadPercent = value; OnPropertyChanged(); }
        }
        private VersionState _state = VersionState.OutOfSync;
        public VersionState State
        {
            get => _state;
            set { _state = value; OnPropertyChanged(string.Empty); } // update all fields
        }
        public bool IsUpdating
        {
            get
            {
                return State switch
                {
                    VersionState.Checking or
                    VersionState.Updating or
                    VersionState.Downloading or
                    VersionState.Extracting => true,
                    _ => false
                };
            }
        }
        public string DisplayVersion
        {
            get
            {
                return State switch
                {
                    VersionState.Checking => "Checking...",
                    VersionState.Updating => "Updating...",
                    VersionState.Downloading => "Downloading...",
                    VersionState.Extracting => "Extracting...",
                    _ => CurrentVersion
                };
            }
        }
        public SymbolRegular Symbol
        {
            get
            {
                return State switch
                {
                    VersionState.UpToDate => SymbolRegular.Checkmark20,
                    VersionState.Outdated => SymbolRegular.Warning20,
                    VersionState.Downloading => SymbolRegular.ArrowDownload20,
                    VersionState.Extracting => SymbolRegular.ArrowDownload20,
                    VersionState.Error => SymbolRegular.Dismiss20,
                    _ => SymbolRegular.CloudSync20
                };
            }
        }

        public string SymbolBrush
        {
            get
            {
                if (ApplicationThemeManager.GetAppTheme() == ApplicationTheme.Dark)
                {
                    return State switch
                    {
                        VersionState.UpToDate => "#8df754", // green
                        VersionState.Outdated => "#f7d954", // yellow
                        VersionState.Downloading or VersionState.Extracting => "#FF7C00", // orange
                        VersionState.Error => "#f75454", // red
                        VersionState.OutOfSync => "#547df7", // blue
                        _ => "#979999" // gray
                    };
                }
                else
                {
                    return State switch
                    {
                        VersionState.UpToDate => "#42ba02",
                        VersionState.Outdated => "#d6ac15",
                        VersionState.Downloading or VersionState.Extracting => "#FF7C00",
                        VersionState.Error => "#d61515",
                        VersionState.OutOfSync => "#157cd6",
                        _ => "#979999"
                    };
                }
            }
        }

        public string SymbolToolTip
        {
            get
            {
                return State switch
                {
                    VersionState.UpToDate => "Up to date",
                    VersionState.Outdated => "Update available",
                    VersionState.Error => "Error",
                    _ => "Out of sync"
                };
            }
        }
    }
}
