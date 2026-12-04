// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models.Interfaces;

namespace Bobbit.Models
{
    public class SponsorblockPreset : ICustomPreset, IListViewItem
    {
        public string PresetType { get; } = "Sponsorblock";
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public bool RemoveSponsors { get; set; } = false;
        public bool RemoveIntro { get; set; } = false;
        public bool RemoveOutro { get; set; } = false;
        public bool RemoveSelfPromo { get; set; } = false;
        public bool RemoveInteraction { get; set; } = false;
        public bool RemovePreview { get; set; } = false;
        public bool RemoveFiller { get; set; } = false;
        public bool RemoveNonMusic { get; set; } = false;

        public bool MarkSponsors { get; set; } = false;
        public bool MarkIntro { get; set; } = false;
        public bool MarkOutro { get; set; } = false;
        public bool MarkSelfPromo { get; set; } = false;
        public bool MarkInteraction { get; set; } = false;
        public bool MarkPreview { get; set; } = false;
        public bool MarkFiller { get; set; } = false;
        public bool MarkNonMusic { get; set; } = false;


        public bool IsSelected { get; set; } = false; // for multi-select compatability



        public static SponsorblockPreset RemovePromotions()
        {
            return new SponsorblockPreset
            {
                Name = "Remove Promotions",
                RemoveSponsors = true,
                RemoveSelfPromo = true,
                RemoveInteraction = true,
            };
        }

        public static SponsorblockPreset RemoveEverything()
        {
            return new SponsorblockPreset
            {
                Name = "Remove Everything",
                RemoveSponsors = true,
                RemoveIntro = true,
                RemoveOutro = true,
                RemoveSelfPromo = true,
                RemoveInteraction = true,
                RemovePreview = true,
                RemoveFiller = true,
                RemoveNonMusic = true,
            };
        }

        public static SponsorblockPreset MarkEverything()
        {
            return new SponsorblockPreset
            {
                Name = "Mark Everything",
                MarkSponsors = true,
                MarkIntro = true,
                MarkOutro = true,
                MarkSelfPromo = true,
                MarkInteraction = true,
                MarkPreview = true,
                MarkFiller = true,
                MarkNonMusic = true,
            };
        }
    }
}
