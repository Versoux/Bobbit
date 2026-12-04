// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models;
using Bobbit.Models.Interfaces;
using System.Text.Json;

namespace Bobbit.ViewModels
{
    public class SponsorblockPresetViewModel : BaseViewModel, IPresetViewModel
    {
        private object _snapshot;
        public bool IsDirty => JsonSerializer.Serialize(_snapshot) != JsonSerializer.Serialize(ToPreset());
        public string? EditingPresetId { get; set; }
        public string TargetCollectionKey { get; } = "Sponsorblock";

        private string _presetName = "";
        public string PresetName
        {
            get => _presetName;
            set { _presetName = value; OnPropertyChanged(); }
        }

        private bool _removeSponsors = false;
        public bool RemoveSponsors
        {
            get => _removeSponsors;
            set
            {
                _removeSponsors = value;
                OnPropertyChanged();
                if (value)
                {
                    _markSponsors = false;
                    OnPropertyChanged(nameof(MarkSponsors));
                }
            }
        }
        private bool _removeIntro = false;
        public bool RemoveIntro
        {
            get => _removeIntro;
            set
            {
                _removeIntro = value;
                OnPropertyChanged();
                if (value)
                {
                    _markIntro = false;
                    OnPropertyChanged(nameof(MarkIntro));
                }
            }
        }
        private bool _removeOutro = false;
        public bool RemoveOutro
        {
            get => _removeOutro;
            set
            {
                _removeOutro = value;
                OnPropertyChanged();
                if (value)
                {
                    _markOutro = false;
                    OnPropertyChanged(nameof(MarkOutro));
                }
            }
        }
        private bool _removeSelfPromo = false;
        public bool RemoveSelfPromo
        {
            get => _removeSelfPromo;
            set
            {
                _removeSelfPromo = value;
                OnPropertyChanged();
                if (value)
                {
                    _markSelfPromo = false;
                    OnPropertyChanged(nameof(MarkSelfPromo));
                }
            }
        }
        private bool _removeInteraction = false;
        public bool RemoveInteraction
        {
            get => _removeInteraction;
            set
            {
                _removeInteraction = value;
                OnPropertyChanged();
                if (value)
                {
                    _markInteraction = false;
                    OnPropertyChanged(nameof(MarkInteraction));
                }
            }
        }
        private bool _removePreview = false;
        public bool RemovePreview
        {
            get => _removePreview;
            set
            {
                _removePreview = value;
                OnPropertyChanged();
                if (value)
                {
                    _markPreview = false;
                    OnPropertyChanged(nameof(MarkPreview));
                }
            }
        }
        private bool _removeFiller = false;
        public bool RemoveFiller
        {
            get => _removeFiller;
            set
            {
                _removeFiller = value;
                OnPropertyChanged();
                if (value)
                {
                    _markFiller = false;
                    OnPropertyChanged(nameof(MarkFiller));
                }
            }
        }
        private bool _removeNonMusic = false;
        public bool RemoveNonMusic
        {
            get => _removeNonMusic;
            set
            {
                _removeNonMusic = value;
                OnPropertyChanged();
                if (value)
                {
                    _markNonMusic = false;
                    OnPropertyChanged(nameof(MarkNonMusic));
                }
            }
        }
        private bool _markSponsors = false;
        public bool MarkSponsors
        {
            get => _markSponsors;
            set
            {
                _markSponsors = value;
                OnPropertyChanged();
                if (value)
                {
                    _removeSponsors = false;
                    OnPropertyChanged(nameof(RemoveSponsors));
                }
            }
        }
        private bool _markIntro = false;
        public bool MarkIntro
        {
            get => _markIntro;
            set
            {
                _markIntro = value;
                OnPropertyChanged();
                if (value)
                {
                    _removeIntro = false;
                    OnPropertyChanged(nameof(RemoveIntro));
                }
            }
        }
        private bool _markOutro = false;
        public bool MarkOutro
        {
            get => _markOutro;
            set
            {
                _markOutro = value;
                OnPropertyChanged();
                if (value)
                {
                    _removeOutro = false;
                    OnPropertyChanged(nameof(RemoveOutro));
                }
            }
        }
        private bool _markSelfPromo = false;
        public bool MarkSelfPromo
        {
            get => _markSelfPromo;
            set
            {
                _markSelfPromo = value;
                OnPropertyChanged();
                if (value)
                {
                    _removeSelfPromo = false;
                    OnPropertyChanged(nameof(RemoveSelfPromo));
                }
            }
        }
        private bool _markInteraction = false;
        public bool MarkInteraction
        {
            get => _markInteraction;
            set
            {
                _markInteraction = value;
                OnPropertyChanged();
                if (value)
                {
                    _removeInteraction = false;
                    OnPropertyChanged(nameof(RemoveInteraction));
                }
            }
        }
        private bool _markPreview = false;
        public bool MarkPreview
        {
            get => _markPreview;
            set
            {
                _markPreview = value;
                OnPropertyChanged();
                if (value)
                {
                    _removePreview = false;
                    OnPropertyChanged(nameof(RemovePreview));
                }
            }
        }
        private bool _markFiller = false;
        public bool MarkFiller
        {
            get => _markFiller;
            set
            {
                _markFiller = value;
                OnPropertyChanged();
                if (value)
                {
                    _removeFiller = false;
                    OnPropertyChanged(nameof(RemoveFiller));
                }
            }
        }
        private bool _markNonMusic = false;
        public bool MarkNonMusic
        {
            get => _markNonMusic;
            set
            {
                _markNonMusic = value;
                OnPropertyChanged();
                if (value)
                {
                    _removeNonMusic = false;
                    OnPropertyChanged(nameof(RemoveNonMusic));
                }
            }
        }

        public void LoadPreset(object preset)
        {
            var p = (SponsorblockPreset)preset;
            PresetName = p.Name;
            RemoveFiller = p.RemoveFiller;
            RemoveInteraction = p.RemoveInteraction;
            RemoveIntro = p.RemoveIntro;
            RemoveNonMusic = p.RemoveNonMusic;
            RemoveOutro = p.RemoveOutro;
            RemovePreview = p.RemovePreview;
            RemoveSelfPromo = p.RemoveSelfPromo;
            RemoveSponsors = p.RemoveSponsors;
            MarkFiller = p.MarkFiller;
            MarkInteraction = p.MarkInteraction;
            MarkIntro = p.MarkIntro;
            MarkNonMusic = p.MarkNonMusic;
            MarkOutro = p.MarkOutro;
            MarkPreview = p.MarkPreview;
            MarkSelfPromo = p.MarkSelfPromo;
            MarkSponsors = p.MarkSponsors;
            EditingPresetId = p.Id;

            _snapshot = ToPreset();
        }

        public void Reset()
        {
            PresetName = "";
            RemoveFiller = false;
            RemoveInteraction = false;
            RemoveIntro = false;
            RemoveNonMusic = false;
            RemoveOutro = false;
            RemovePreview = false;
            RemoveSelfPromo = false;
            RemoveSponsors = false;
            MarkFiller = false;
            MarkInteraction = false;
            MarkIntro = false;
            MarkNonMusic = false;
            MarkOutro = false;
            MarkPreview = false;
            MarkSelfPromo = false;
            MarkSponsors = false;
            EditingPresetId = "";

            _snapshot = ToPreset();
        }

        public object ToPreset() => new SponsorblockPreset
        {
            Name = PresetName.Trim(),
            RemoveFiller = RemoveFiller,
            RemoveInteraction = RemoveInteraction,
            RemoveIntro = RemoveIntro,
            RemoveNonMusic = RemoveNonMusic,
            RemoveOutro = RemoveOutro,
            RemovePreview = RemovePreview,
            RemoveSelfPromo = RemoveSelfPromo,
            RemoveSponsors = RemoveSponsors,
            MarkFiller = MarkFiller,
            MarkInteraction = MarkInteraction,
            MarkIntro = MarkIntro,
            MarkNonMusic = MarkNonMusic,
            MarkOutro = MarkOutro,
            MarkPreview = MarkPreview,
            MarkSelfPromo = MarkSelfPromo,
            MarkSponsors = MarkSponsors,
            // Id is given by save method, otherwise IsDirty becomes recursive or always true
        };

        public SponsorblockPresetViewModel()
        {
            _snapshot = ToPreset();
        }
    }
}
