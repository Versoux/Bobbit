// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Text.Json.Serialization;

namespace Bobbit.Models.Interfaces
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(FormatPreset), typeDiscriminator: "Format")]
    [JsonDerivedType(typeof(SponsorblockPreset), typeDiscriminator: "SponsorBlock")]
    public interface ICustomPreset
    {
        string Name { get; set; }
        string Id { get; set; }
        string PresetType { get; }
    }
}
