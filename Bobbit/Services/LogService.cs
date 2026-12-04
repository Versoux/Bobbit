// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models;
using System.Collections.ObjectModel;
using System.Windows;

namespace Bobbit.Services
{
    public class LogService
    {
        private const int MaxEntries = 2000;
        public static ObservableCollection<LogEntry> Entries { get; } = new();
        public static ObservableCollection<LogEntry> ReadableEntries { get; } = new();
        public static ObservableCollection<string> Categories { get; } = new();

        public static string TrimEntryCategory(string category)
        {
            return category.Replace("[", "").Replace("]", "").Replace(":", "");
        }

        public static void AddReadableEntry(LogEntry entry)
        {
            Application.Current.Dispatcher.BeginInvoke(() => // safe background thread update
            {
                ReadableEntries.Insert(0, new LogEntry
                {
                    Level = entry.Level,
                    Category = $"[{entry.Category}]:",
                    Message = entry.Message,
                    Exception = entry.Exception,
                });
            });
        }

        public static void CapEntries()
        {
            while (Entries.Count > MaxEntries)
                Entries.RemoveAt(0);

            while (ReadableEntries.Count > MaxEntries)
                ReadableEntries.RemoveAt(0);
        }

        public static void ProcessEntry(LogEntry entry)
        {
            Application.Current.Dispatcher.BeginInvoke(() => // safe background thread update
            {
                var category = TrimEntryCategory(entry.Category);
                Entries.Add(entry);
                AddReadableEntry(entry);

                if (!Categories.Contains(category))
                    Categories.Add(category);

                CapEntries();
            });
        }

        public static void LogInformation(string message, object? callerContext = null)
        {
            string category;
            if (callerContext?.GetType().Name == "String")
                category = callerContext?.ToString() ?? "Global";
            else
                category = callerContext?.GetType().Name ?? "Global";

            var entry = new LogEntry
            {
                Level = Models.Enums.LogLevel.Info,
                Category = category,
                Message = message
            };

            ProcessEntry(entry);
        }

        public static void LogDebug(string message, object? callerContext = null)
        {
            // allows for string values in place of callerContext, useful for logging inside of static scopes
            string category;
            if (callerContext?.GetType().Name == "String")
                category = callerContext?.ToString() ?? "Global";
            else
                category = callerContext?.GetType().Name ?? "Global";

            var entry = new LogEntry
            {
                Level = Models.Enums.LogLevel.Debug,
                Category = category,
                Message = message
            };

            ProcessEntry(entry);
        }

        public static void LogWarning(string message, object? callerContext = null)
        {
            string category;
            if (callerContext?.GetType().Name == "String")
                category = callerContext?.ToString() ?? "Global";
            else
                category = callerContext?.GetType().Name ?? "Global";

            var entry = new LogEntry
            {
                Level = Models.Enums.LogLevel.Warning,
                Category = category,
                Message = message
            };

            ProcessEntry(entry);
        }

        public static void LogError(Exception? ex, string message, object? callerContext = null)
        {
            string category;
            if (callerContext?.GetType().Name == "String")
                category = callerContext?.ToString() ?? "Global";
            else
                category = callerContext?.GetType().Name ?? "Global";

            var entry = new LogEntry
            {
                Level = Models.Enums.LogLevel.Error,
                Category = category,
                Message = message,
                Exception = ex
            };

            ProcessEntry(entry);
        }

        public static void LogFatal(Exception? ex, string message, object? callerContext = null)
        {
            string category;
            if (callerContext?.GetType().Name == "String")
                category = callerContext?.ToString() ?? "Global";
            else
                category = callerContext?.GetType().Name ?? "Global";

            var entry = new LogEntry
            {
                Level = Models.Enums.LogLevel.Fatal,
                Category = category,
                Message = message,
                Exception = ex
            };

            ProcessEntry(entry);
        }
    }

}
