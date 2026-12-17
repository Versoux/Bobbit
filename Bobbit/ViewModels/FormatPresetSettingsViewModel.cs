// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.Models;
using Bobbit.Models.Interfaces;
using Bobbit.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Data;

namespace Bobbit.ViewModels
{
    public class FormatPresetSettingsViewModel : BaseViewModel, IPresetViewModel
    {
        private object _snapshot;
        public bool IsDirty => JsonSerializer.Serialize(_snapshot) != JsonSerializer.Serialize(ToPreset());
        private string _presetName = "";
        public string PresetName
        {
            get => _presetName;
            set { _presetName = value; OnPropertyChanged(); }
        }

        private bool _isVideoRelevant = false;
        public bool IsVideoRelevant
        {
            get => _isVideoRelevant;
            set { _isVideoRelevant = value; OnPropertyChanged(); }
        }

        private bool GetVideoRelevancy()
        {
            if (SelectedDownloadType == "Audio" || 
                SelectedDownloadType == "Thumbnail") return false;

            return true;
        }

        private bool _isAudioRelevant = false;
        public bool IsAudioRelevant
        {
            get { return _isAudioRelevant; }
            set { _isAudioRelevant = value; OnPropertyChanged(); }
        }

        private bool GetAudioRelevancy()
        {
            if (SelectedDownloadType == "Video Only" || 
                SelectedDownloadType == "Thumbnail" || 
                SelectedAudioQuality == "Lossless") return false;

            return true;
        }

        private bool _isSponsorblockRelevant = false;
        public bool IsSponsorblockRelevant
        {
            get => _isSponsorblockRelevant;
            set { _isSponsorblockRelevant = value; OnPropertyChanged(); }
        }

        public bool IsAudioCompressionRelevant => string.Equals(SelectedAudioCodec, "flac");

        public string[] DownloadTypes { get; } = FormatOptions.DownloadTypes;
        private string _selectedDownloadType = "";
        public string SelectedDownloadType
        {
            get => _selectedDownloadType;
            set
            {
                _selectedDownloadType = value; OnPropertyChanged();

                IsVideoRelevant = GetVideoRelevancy();
                IsAudioRelevant = GetAudioRelevancy();

                if (value == "Thumbnail") EmbeddingEnabled = false; // thumbnail does not support embedding
                if (!IsVideoRelevant && RecodeVideo) RecodeVideo = false;

                FileTypes = FormatOptions.GetFileTypeOptions(value);

                OnPropertyChanged(nameof(FileTypes));
                OnPropertyChanged(nameof(IsThumbnailQualityRelevant));
                OnPropertyChanged(nameof(IsThumbnailSelected));

                SelectedFileType = FileTypes.FirstOrDefault() ?? "";
            }
        }

        public string[] FileTypes { get; set; } = [];
        private string _selectedFileType = "";
        public string SelectedFileType
        {
            get => _selectedFileType;
            set
            {
                _selectedFileType = value; OnPropertyChanged();

                if (SelectedDownloadType.Contains("Video"))
                {
                    VideoQualityOptions = FormatOptions.GetQualityOptions(value);
                    SelectedVideoQuality = VideoQualityOptions.FirstOrDefault() ?? "";

                    VideoCodecOptions = FormatOptions.GetVideoCodecOptions(value);
                    SelectedVideoCodec = VideoCodecOptions.FirstOrDefault() ?? "";
                }

                if (SelectedDownloadType.Contains("Video") || SelectedDownloadType.Equals("Audio"))
                {
                    AudioCodecOptions = FormatOptions.GetAudioCodecOptions(value);
                    SelectedAudioCodec = AudioCodecOptions.FirstOrDefault() ?? "";

                    AudioQualityOptions = FormatOptions.GetQualityOptions(SelectedAudioCodec);
                    SelectedAudioQuality = AudioQualityOptions.FirstOrDefault() ?? "";

                    IsAudioRelevant = GetAudioRelevancy(); // disables manual Kbps input when audio quality is "Lossless"
                    if (!IsAudioRelevant && IsAudioQualityManual) IsAudioQualityManual = false;
                }

                if (SelectedDownloadType == "Thumbnail")
                {
                    ThumbnailQualityOptions = FormatOptions.GetQualityOptions(value);
                    SelectedThumbnailQuality = ThumbnailQualityOptions.FirstOrDefault() ?? "";
                }
            }
        }

        private string[] _videoQualityOptions = [];
        public string[] VideoQualityOptions
        {
            get => _videoQualityOptions;
            set { _videoQualityOptions = value; OnPropertyChanged(); }
        }

        private string _selectedVideoQuality = "";
        public string SelectedVideoQuality
        {
            get => _selectedVideoQuality;
            set
            {
                _selectedVideoQuality = value; OnPropertyChanged();
            }
        }

        private string[] _videoCodecOptions = [];
        public string[] VideoCodecOptions
        {
            get => _videoCodecOptions;
            set { _videoCodecOptions = value; OnPropertyChanged(); }
        }

        private string _selectedVideoCodec = "";
        public string SelectedVideoCodec
        {
            get => _selectedVideoCodec;
            set { _selectedVideoCodec = value; OnPropertyChanged(); }
        }

        private bool _recodeVideo = false;
        public bool RecodeVideo
        {
            get => _recodeVideo;
            set { _recodeVideo = value; OnPropertyChanged(); }
        }

        private string[] _audioQualityOptions = [];
        public string[] AudioQualityOptions
        {
            get => _audioQualityOptions; 
            set { _audioQualityOptions= value; OnPropertyChanged(); }
        }

        private string _selectedAudioQuality = "Auto";
        public string SelectedAudioQuality
        {
            get => _selectedAudioQuality;
            set 
            {
                if (value == "") 
                    _selectedAudioQuality = "Auto";
                else 
                    _selectedAudioQuality = value; 

                OnPropertyChanged(); 
            }
        }

        private bool _isAudioQualityManual = false;
        public bool IsAudioQualityManual
        {
            get => _isAudioQualityManual;
            set { _isAudioQualityManual = value; OnPropertyChanged(); }
        }

        private string _manualAudioQuality = "";
        public string ManualAudioQuality
        {
            get => _manualAudioQuality;
            set { _manualAudioQuality = value; OnPropertyChanged(); }
        }

        private string[] _audioCodecOptions = [];
        public string[] AudioCodecOptions
        {
            get => _audioCodecOptions;
            set { _audioCodecOptions = value; OnPropertyChanged(); }
        }

        private string _selectedAudioCodec = "";
        public string SelectedAudioCodec
        {
            get => _selectedAudioCodec;
            set
            {
                _selectedAudioCodec = value; OnPropertyChanged();
                OnPropertyChanged(nameof(IsAudioCompressionRelevant));
            }
        }

        private string _audioCompressionLevel = "";
        public string AudioCompressionLevel
        {
            get => _audioCompressionLevel;
            set { _audioCompressionLevel = value; OnPropertyChanged(); }
        }

        private int compressionSliderValue = 0;
        public int CompressionSliderValue
        {
            get => compressionSliderValue;
            set { compressionSliderValue = value; OnPropertyChanged(); }
        }

        public string AudioCompressionTooltip
        {
            get
            {
                return SelectedAudioCodec switch
                {
                    "mp3" => "mp3 does not support compression",

                    _ => string.Empty
                };
            }
        }

        public bool IsThumbnailSelected => SelectedDownloadType == "Thumbnail" ? true : false;

        public bool IsThumbnailQualityRelevant
        {
            get
            {
                if (SelectedDownloadType == "Thumbnail")
                    return true;
                else if (EmbedThumbnail)
                    return true;
                else
                    return false;
            }
        }

        private string[] _thumbnailQualityOptions = ["Auto"];
        public string[] ThumbnailQualityOptions
        {
            get => _thumbnailQualityOptions;
            set { _thumbnailQualityOptions = value; OnPropertyChanged(); }
        }

        private string _selectedThumbnailQualityOption = "Auto";
        public string SelectedThumbnailQuality
        {
            get => _selectedThumbnailQualityOption;
            set { _selectedThumbnailQualityOption = value; OnPropertyChanged(); }
        }

        private bool _embeddingEnabled = true;
        public bool EmbeddingEnabled
        {
            get => _embeddingEnabled;
            set { _embeddingEnabled = value; OnPropertyChanged(); }
        }

        private bool _embedMetadata = true;
        public bool EmbedMetadata
        {
            get => _embedMetadata;
            set { _embedMetadata = value; OnPropertyChanged(); }
        }

        private bool _embedThumbnail = true;
        public bool EmbedThumbnail
        {
            get => _embedThumbnail;
            set { _embedThumbnail = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsThumbnailQualityRelevant)); }
        }

        public string[] ThumbnailConversionOptions { get; } = FormatOptions.Thumbnail.ThumbnailConversionOptions;
        private string _selectedThumbnailConversion = "Do not convert";
        public string SelectedThumbnailConversion
        {
            get => _selectedThumbnailConversion;
            set
            {
                _selectedThumbnailConversion = value; OnPropertyChanged();

                if (value != "Do not convert")
                {
                    ThumbnailQualityOptions = FormatOptions.GetQualityOptions(value.Replace("Convert to ", ""));
                    //OnPropertyChanged(nameof(ThumbnailQualityOptions));
                    SelectedThumbnailQuality = ThumbnailQualityOptions.FirstOrDefault() ?? "";
                }
                else
                {
                    ThumbnailQualityOptions = ["Auto"];
                    SelectedThumbnailQuality = "Auto";
                }
            }
        }

        private bool _embedChapters = true;
        public bool EmbedChapters
        {
            get => _embedChapters;
            set { _embedChapters = value; OnPropertyChanged(); if (!value) SplitByChapters = false; }
        }

        private bool _splitByChapters = false;
        public bool SplitByChapters
        {
            get => _splitByChapters;
            set { _splitByChapters = value; OnPropertyChanged(); }
        }

        private bool _subtitlesEnabled = false;
        public bool SubtitlesEnabled
        {
            get => _subtitlesEnabled;
            set { _subtitlesEnabled = value; OnPropertyChanged(); }
        }

        private bool _enableAutoSubs = false;
        public bool EnableAutoSubs
        {
            get => _enableAutoSubs;
            set { _enableAutoSubs = value; OnPropertyChanged(); }
        }

        public string[] SubtitleFormats { get; } = FormatOptions.GetSubtitleFormats(); //["SubRip (.srt)"];
        private string _selectedSubtitleFormat = "SubRip (.srt)";
        public string SelectedSubtitleFormat
        {
            get => _selectedSubtitleFormat;
            set { _selectedSubtitleFormat = value; OnPropertyChanged(); }
        }

        public ObservableCollection<SubtitleLanguage> SubtitleLanguages { get; } = new();
        private void PopulateSubLanguages()
        {
            SubtitleLanguages.Clear();

            foreach (var item in SubtitleLanguage.Languages)
                SubtitleLanguages.Add(item);

            SubtitleLanguages.First(s => s.LanguageCode == "en").IsSelected = true;
        }

        public ICollectionView FilteredLanguages { get; }
        private string _selectedSubtitleLanguages = string.Empty;
        public string SelectedSubtitleLanguages
        {
            get => _selectedSubtitleLanguages;
            set { _selectedSubtitleLanguages = value; OnPropertyChanged(); }
        }

        public string SubLangCountDisplay { get => $"{SubtitleLanguages.Count(l => l.IsSelected)} selected"; }

        private string _languageSearchTerm = string.Empty;
        public string LanguageSearchTerm
        {
            get => _languageSearchTerm;
            set { _languageSearchTerm = value; OnPropertyChanged(); FilteredLanguages.Refresh(); }
        }

        private bool _downloadAllSubs = false;
        public bool DownloadAllSubs
        {
            get => _downloadAllSubs;
            set { _downloadAllSubs = value; OnPropertyChanged(); }
        }

        private bool FilterLanguages(object item)
        {
            if (item is not SubtitleLanguage language)
                return false;

            if (string.IsNullOrEmpty(LanguageSearchTerm))
                return true;

            return language.EnglishName.Contains(LanguageSearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    language.NativeName.Contains(LanguageSearchTerm, StringComparison.OrdinalIgnoreCase);
        }

        private string SaveSelectedSubLanguages()
        {
            List<string> selectedLangs = new();

            foreach (var lang in SubtitleLanguages.Where(l => l.IsSelected))
                selectedLangs.Add(lang.LanguageCode);

            if (SubtitlesEnabled && selectedLangs.Count == 0)
            {
                SubtitlesEnabled = false;
                LogService.LogWarning("Subtitles were enabled with no language selected. Subtitles have been disabled for this download.", this);
            }

            return string.Join(",", selectedLangs);
        }

        private void LoadSelectedSubLanguages(string langs)
        {
            if (langs == "") return; // no saved languages

            List<string> selectedLangs = langs.Split(",").ToList();

            foreach (var lang in selectedLangs)
            {
                var languageToEnable = (SubtitleLanguages.FirstOrDefault(l => l.LanguageCode == lang));

                if (languageToEnable != null)
                    languageToEnable.IsSelected = true;
                else
                    Debug.WriteLine($"Language code \"{lang}\" was not found.");
            }
        }

        private void SubscribeToLanguages() // subscribe to languages for count selected display
        {
            foreach (var language in SubtitleLanguages)
            {
                language.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == nameof(SubtitleLanguage.IsSelected))
                    {
                        OnPropertyChanged(nameof(SubLangCountDisplay));
                    }
                };
            }
        }

        private void UnsubscribeFromLanguages()
        {
            foreach (var language in SubtitleLanguages)
            {
                language.PropertyChanged -= (_, e) =>
                {
                    if (e.PropertyName == nameof(SubtitleLanguage.IsSelected))
                    {
                        OnPropertyChanged(nameof(SubLangCountDisplay));
                    }
                };
            }
        }

        /* TRIMMING CURRENTLY DISABLED DUE TO INCONSISTENSIES
        private bool _trimEnabled = false;
        public bool TrimEnabled
        {
            get => _trimEnabled;
            set { _trimEnabled = value; OnPropertyChanged(); }
        }

        private string _trimStartH = string.Empty;
        public string TrimStartH
        {
            get => _trimStartH;
            set
            {
                _trimStartH = SetTrimValue(value);
                ValidateTrimValue();
                OnPropertyChanged();
            }
        }

        private string _trimStartM = string.Empty;
        public string TrimStartM
        {
            get => _trimStartM;
            set 
            {
                _trimStartM = SetTrimValue(value);
                ValidateTrimValue();
                OnPropertyChanged(); 
            }
        }

        private string _trimStartS = string.Empty;
        public string TrimStartS
        {
            get => _trimStartS;
            set
            {
                _trimStartS = SetTrimValue(value);
                ValidateTrimValue();
                OnPropertyChanged();
            }
        }

        private string _trimEndH = string.Empty;
        public string TrimEndH
        {
            get => _trimEndH;
            set
            {
                _trimEndH = SetTrimValue(value);
                ValidateTrimValue();
                OnPropertyChanged();
            }
        }

        private string _trimEndM = string.Empty;
        public string TrimEndM
        {
            get => _trimEndM;
            set
            {
                _trimEndM = SetTrimValue(value);
                ValidateTrimValue();
                OnPropertyChanged();
            }
        }

        private string _trimEndS = string.Empty;
        public string TrimEndS
        {
            get => _trimEndS;
            set
            {
                _trimEndS = SetTrimValue(value);
                ValidateTrimValue();
                OnPropertyChanged();
            }
        }

        private string BuildTrimStart()
        {
            string hour = string.IsNullOrWhiteSpace(TrimStartH) ? "00" : TrimStartH;
            string min = string.IsNullOrWhiteSpace(TrimStartM) ? "00" : TrimStartM;
            string sec = string.IsNullOrWhiteSpace(TrimStartS) ? "00" : TrimStartS;

            return $"{hour}:{min}:{sec}";
        }

        private string BuildTrimEnd()
        {
            string hour = string.IsNullOrWhiteSpace(TrimEndH) ? "00" : TrimEndH;
            string min = string.IsNullOrWhiteSpace(TrimEndM) ? "00" : TrimEndM;
            string sec = string.IsNullOrWhiteSpace(TrimEndS) ? "00" : TrimEndS;

            return $"{hour}:{min}:{sec}";
        }

        private void LoadTrimTimes(string start, string end)
        {
            if (start.Length == 8 && end.Length == 8) // ignore if trim is unused in preset
            {
                TrimStartH = start.Substring(0, 2);
                TrimStartM = start.Substring(3, 2);
                TrimStartS = start.Substring(6, 2);
                TrimEndH = end.Substring(0, 2);
                TrimEndM = end.Substring(3, 2);
                TrimEndS = end.Substring(6, 2);
            }
        }

        private string SetTrimValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return value;

            try
            {
                return Math.Clamp(int.Parse(value), 0, 59).ToString("D2");
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Invalid trim value", this);
                return string.Empty;
            }
        }

        private void ValidateTrimValue()
        {
            string trimStart = BuildTrimStart();
            string trimEnd = BuildTrimEnd();

            var intStart = int.Parse(trimStart.Replace(":", ""));
            var intEnd = int.Parse(trimEnd.Replace(":", ""));

            LogService.LogDebug($"Start: {trimStart}\nEnd: {trimEnd}");
            LogService.LogDebug($"Start: {intStart}\nEnd: {intEnd}");

            if (intStart == intEnd && intStart != 0)
            {
                LogService.LogError(null, "Trim timestamps cannot be the same");
                TrimWarning = "Trim timestamps cannot be the same";
                IsTrimWarningVisible = true;
            }

            else if (intStart > intEnd && intEnd != 0)
            {
                LogService.LogError(null, "Trim start time cannot be later than trim end time");
                TrimWarning = "Trim start time cannot be later than trim end time";
                IsTrimWarningVisible = true;
            }

            else
            {
                IsTrimWarningVisible = false;
            }
        }

        private bool IsTrimValid() // exists to add logging to ToPreset()
        {
            if (IsTrimWarningVisible)
                LogService.LogWarning("Trim disabled due to invalid timestamps.", this);

            return !IsTrimWarningVisible;
        }

        private string _trimWarning = string.Empty;
        public string TrimWarning
        {
            get => _trimWarning;
            set {  _trimWarning = value; OnPropertyChanged(); }
        }

        private bool _isTrimWarningVisible = false;
        public bool IsTrimWarningVisible
        {
            get => _isTrimWarningVisible;
            set { _isTrimWarningVisible = value; OnPropertyChanged(); }
        } */

        public List<string> SponsorblockPresets { get; set; } = ["None"];
        private string _selectedSponsorblockPreset = "None";
        public string SelectedSponsorblockPreset
        {
            get => _selectedSponsorblockPreset;
            set { _selectedSponsorblockPreset = value; OnPropertyChanged(); }
        }

        public void GetCustomSponsorblockPresets(IList<ICustomPreset> presets)
        {
            SponsorblockPresets.Clear();
            SponsorblockPresets.Add("None");
            SelectedSponsorblockPreset = "None";
            foreach (var item in presets.Where(e => e.PresetType == "Sponsorblock"))
                SponsorblockPresets.Add(item.Name);
        }

        private string _customArgs = "";
        public string CustomArgs
        {
            get => _customArgs;
            set { _customArgs = value; OnPropertyChanged(); }
        }

        private bool _customArgsOnly = false;
        public bool CustomArgsOnly
        {
            get => _customArgsOnly;
            set { _customArgsOnly = value; OnPropertyChanged(); }
        }

        public string? EditingPresetId { get; set; }

        public void RefreshUi() // For when info is received from DownloadView
        {
            OnPropertyChanged(string.Empty);
        }

        public void Reset()
        {
            PresetName = "";
            SelectedDownloadType = "Video"; // SelectedFileType loads because of this
            RecodeVideo = false;
            IsAudioQualityManual = false;
            ManualAudioQuality = "";
            EmbeddingEnabled = true;
            EmbedMetadata = true;
            EmbedThumbnail = true;
            SelectedThumbnailConversion = "Do not convert";
            EmbedChapters = true;
            SplitByChapters = false;
            SubtitlesEnabled = false;
            EnableAutoSubs = false;
            SelectedSubtitleFormat = "SubRip (.srt)";
            //TrimEnabled = false;
            //TrimStartH = "00";
            //TrimStartM = "00";
            //TrimStartS = "00";
            //TrimEndH = "00";
            //TrimEndM = "00";
            //TrimEndS = "00";
            CustomArgsOnly = false;
            CustomArgs = "";
            EditingPresetId = "";

            UnsubscribeFromLanguages();
            PopulateSubLanguages(); // clears selected languages            
            SubscribeToLanguages();
            _snapshot = ToPreset();
            RefreshUi();
        }

        public void LoadPreset(object preset)
        {
            var p = (FormatPreset)preset;
            PresetName = p.Name;
            SelectedDownloadType = p.DownloadType;
            SelectedFileType = p.FileType;
            SelectedVideoQuality = p.VideoQuality;
            SelectedVideoCodec = p.VideoCodec;
            RecodeVideo = p.RecodeVideo;
            SelectedAudioQuality = p.AudioQuality;
            IsAudioQualityManual = p.IsManualVbr;
            ManualAudioQuality = p.AudioBitrate;
            CompressionSliderValue = p.AudioCompression;
            SelectedAudioCodec = p.AudioCodec;
            SelectedThumbnailQuality = p.ThumbnailQuality;
            EmbedMetadata = p.EmbedMetadata;
            EmbedThumbnail = p.EmbedThumbnail;
            SelectedThumbnailConversion = p.ThumbnailConversion;
            EmbedChapters = p.EmbedChapters;
            SplitByChapters = p.SplitByChapters;
            SubtitlesEnabled = p.EmbedSubtitles;
            EnableAutoSubs = p.AutoSubs;
            SelectedSubtitleFormat = p.SubtitleFormat;
            SelectedSubtitleLanguages = p.SubtitleLanguages;
            //TrimEnabled = p.TrimEnabled;
            SelectedSponsorblockPreset = p.SponsorblockPreset;
            CustomArgsOnly = p.CustomArgsOnly;
            CustomArgs = p.CustomArgs;
            EditingPresetId = p.Id;

            //LoadTrimTimes(p.TrimStart, p.TrimEnd);
            LoadSelectedSubLanguages(p.SubtitleLanguages);
            _snapshot = ToPreset();
        }

        public object ToPreset() => new FormatPreset
        {
            Name = PresetName.Trim(),
            DownloadType = SelectedDownloadType,
            FileType = SelectedFileType,
            VideoQuality = SelectedVideoQuality,
            VideoCodec = SelectedVideoCodec,
            RecodeVideo = RecodeVideo,
            AudioQuality = SelectedAudioQuality,
            IsManualVbr = IsAudioQualityManual,
            AudioBitrate = ManualAudioQuality,
            AudioCompression = CompressionSliderValue,
            AudioCodec = SelectedAudioCodec,
            ThumbnailQuality = SelectedThumbnailQuality,
            EmbedMetadata = EmbedMetadata,
            EmbedThumbnail = EmbedThumbnail,
            ThumbnailConversion = SelectedThumbnailConversion,
            EmbedChapters = EmbedChapters,
            SplitByChapters = SplitByChapters,
            AutoSubs = EnableAutoSubs,
            SubtitleFormat = SelectedSubtitleFormat,
            SubtitleLanguages = SaveSelectedSubLanguages(),
            EmbedSubtitles = SubtitlesEnabled,
            //TrimEnabled = IsTrimValid(),
            //TrimStart = BuildTrimStart(),
            //TrimEnd = BuildTrimEnd(),
            SponsorblockPreset = SelectedSponsorblockPreset,
            CustomArgsOnly = CustomArgsOnly,
            CustomArgs = CustomArgs,
            // Id is given by save method, otherwise IsDirty is always true
        };

        public FormatPresetSettingsViewModel()
        {
            SelectedDownloadType = "Video";
            PopulateSubLanguages();
            SubscribeToLanguages();
            _snapshot = ToPreset(); // after every other load

            FilteredLanguages = CollectionViewSource.GetDefaultView(SubtitleLanguages);
            FilteredLanguages.Filter = FilterLanguages;
        }

    }
}
