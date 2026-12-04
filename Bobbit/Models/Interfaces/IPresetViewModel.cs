// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Bobbit.Models.Interfaces
{
    public interface IPresetViewModel
    {
        string? EditingPresetId { get; set; }
        void Reset();
        void LoadPreset(object preset);
        object ToPreset();
        bool IsDirty { get; }
    }
}
