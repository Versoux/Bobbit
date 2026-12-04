// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Bobbit.Models.Interfaces
{
    public interface ISettingsView
    {
        bool IsDirty { get; }
        void SaveSettings();
        void RevertSettings();
        void ResetSettings();
        void LoadSettingsAsync();
    }
}
