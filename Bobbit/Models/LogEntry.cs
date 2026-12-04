// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models.Enums;

namespace Bobbit.Models
{
    public class LogEntry
    {
        public DateTime Timestamp { get; init; } = DateTime.Now;
        public string TimestampString { get => $"[{Timestamp:HH:mm:ss}]"; }
        public required LogLevel Level { get; init; }
        public required string Category { get; init; } = string.Empty;
        public required string Message { get; init; } = string.Empty;
        public Exception? Exception { get; init; }
        public bool ContainsException { get => Exception != null; }
        public string ExceptionName { get => Exception?.GetType().Name ?? ""; }
        public string FullException { get => Exception?.ToString() ?? ""; }
        public bool IsExceptionExpanded { get; set; }
        public string FullEntryString { get => $"{TimestampString} [{Level}] {Category} {Message}"; }
    }
}
