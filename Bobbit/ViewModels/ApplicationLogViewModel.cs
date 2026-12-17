// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Commands;
using Bobbit.Models;
using Bobbit.Services;
using Bobbit.Views.Controls.LogView;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace Bobbit.ViewModels
{
    public class ApplicationLogViewModel : BaseViewModel
    {
        public LogOptions LogOptions { get; } = new();
        public ICollectionView FilteredEntries { get => CollectionViewSource.GetDefaultView(LogService.ReadableEntries); }
        public ObservableCollection<string> LogCategories { get => LogService.Categories; }
        public string LogCount { get => $"{FilteredEntries.Cast<object>().Count()} log entries"; }

        private string _selectedLogCategory = "All";
        public string SelectedLogCategory
        {
            get => _selectedLogCategory;
            set
            {
                _selectedLogCategory = value; OnPropertyChanged();
                FilteredEntries.Refresh(); OnPropertyChanged(nameof(LogCount));
            }
        }

        public string[] LogLevels { get; } = ["All", "Info", "Debug", "Warning", "Error", "Fatal"];
        private string _selectedLogLevel = "All";
        public string SelectedLogLevel
        {
            get => _selectedLogLevel;
            set { _selectedLogLevel = value; OnPropertyChanged(); FilteredEntries.Refresh(); OnPropertyChanged(nameof(LogCount)); }
        }

        private string _searchTerm = string.Empty;
        public string SearchTerm
        {
            get => _searchTerm;
            set { _searchTerm = value; OnPropertyChanged(); FilteredEntries.Refresh(); OnPropertyChanged(nameof(LogCount)); }
        }

        private LogEntry? _selectedLogEntry;
        public LogEntry? SelectedLogEntry
        {
            get => _selectedLogEntry;
            set { _selectedLogEntry = value; OnPropertyChanged(); }
        }

        private bool _includeException = false;
        public bool IncludeException
        {
            get => _includeException;
            set { _includeException = value; OnPropertyChanged(); }
        }

        private bool FilterLogEntry(object item)
        {
            if (item is not LogEntry entry) return false;

            if (SelectedLogLevel != "All" && entry.Level.ToString() != SelectedLogLevel) return false;
            if (SelectedLogCategory != "All" && LogService.TrimEntryCategory(entry.Category) != SelectedLogCategory) return false;
            if (!string.IsNullOrWhiteSpace(SearchTerm) && !entry.Message.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)) return false;

            return true;
        }

        private void Initialize()
        {
            FilteredEntries.Filter = FilterLogEntry;
            LogCategories.Add("All");
        }

        public ICommand ExpandException { get; }
        public ICommand CopySelectedLog { get; }

        public ApplicationLogViewModel()
        {
            Initialize();

            ExpandException = new RelayCommand(_ =>
            {
                var entry = SelectedLogEntry;
                if (entry == null) return;

                if (!entry.IsExceptionExpanded)
                    entry.IsExceptionExpanded = true;
                else
                    entry.IsExceptionExpanded = false;
            });

            CopySelectedLog = new RelayCommand(_ =>
            {
                if (SelectedLogEntry == null) return;
                string entry = SelectedLogEntry.FullEntryString;
                var ex = SelectedLogEntry.Exception;

                if (IncludeException && ex != null)
                    entry += $"\n[{ex.GetType().Name}]: {ex.Message}";

                Clipboard.SetText(entry);
            });
        }
    }
}
