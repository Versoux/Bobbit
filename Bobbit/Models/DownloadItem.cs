// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Windows.Input;
using System.Windows.Media.Imaging;
using Bobbit.Helpers;
using Bobbit.Models.Enums;
using Bobbit.ViewModels;

namespace Bobbit.Models
{
    public class DownloadItem : BaseViewModel
    {
        public string Url { get; set; } = string.Empty;
        public Task? DownloadTask { get; set; }
        public CancellationTokenSource? CancellationTokenSource { get; set; }
        public ICommand? RemoveDownloadFromList { get; set; }
        public ICommand? PauseOrResumeDownload { get; set; }
        public ICommand? CopyDownloadUrl { get; set; }
        public string DownloadArgs { get; set; } = string.Empty;

        private string _errorMessage = "";
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value.Length > 100 ? value.Substring(0, 100) + "..." : value; OnPropertyChanged();
            }
        }

        private string _durationString = "unknown";
        public string DurationString
        {
            get => _durationString;
            set
            {
                if (value.Length == 2)
                    _durationString = $"00:{value}";
                else if (value.Length == 1)
                    _durationString = $"00:0{value}";
                else
                    _durationString = value;

                OnPropertyChanged();
            }
        }
        public string DurationAndSizeText { get => $"Duration: {DurationString}\nApprox. Size: {SizeText}"; }
        public string Id { get; set; } = string.Empty;
        private string _percentText = string.Empty;
        public string PercentText
        {
            get => _percentText;
            set { _percentText = value; OnPropertyChanged(); }
        }
        private string _sizeText = "unknown";
        public string SizeText
        {
            get => _sizeText;
            set { _sizeText = value; OnPropertyChanged(); }
        }

        private string _rateText = string.Empty;
        public string RateText
        {
            get => _rateText;
            set { _rateText = value; OnPropertyChanged(); }
        }
        public string UploaderText { get => $"by {Uploader}"; }

        public string StatusText
        {
            get
            {
                return State switch
                {
                    DownloadState.FetchingInfo => "Fetching metadata...",
                    DownloadState.Ready => "Ready",
                    DownloadState.Queued => "In queue",
                    DownloadState.Starting => "Starting download...",
                    DownloadState.Downloading => "Downloading...",
                    DownloadState.DownloadingVideo => $"Downloading video...",
                    DownloadState.DownloadingAudio => $"Downloading audio...",
                    DownloadState.Merging => $"Merging files...",
                    DownloadState.Cleaning => $"Cleaning up...",
                    DownloadState.Completed => "Completed",
                    DownloadState.Failed => "Failed",
                    DownloadState.Paused => "Paused",
                    _ => ""
                };
            }
        }

        private BitmapImage? _thumbnail;
        public BitmapImage? Thumbnail
        {
            get => _thumbnail;
            set { _thumbnail = value; OnPropertyChanged(); }
        }

        private string _title = string.Empty;
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }
        public string TitleText => Title.Length > 75 ? Title.Substring(0, 75).TrimEnd() + "..." : Title;

        private string _uploader = string.Empty;
        public string Uploader
        {
            get => _uploader;
            set { _uploader = value; OnPropertyChanged(); }
        }
        private string _status = string.Empty;
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        private double _progress = 0;
        public double Progress
        {
            get => _progress;
            set { _progress = value; OnPropertyChanged(); }
        }

        private double _duration = 0;
        public double Duration
        {
            get => _duration;
            set
            {
                _duration = value; OnPropertyChanged();
            }
        }

        private double _fileSize = 0;
        public double FileSize
        {
            get => _fileSize;
            set { _fileSize = value; OnPropertyChanged(); }
        }

        public bool IsDownloading => State switch
        {
            DownloadState.Ready or
            DownloadState.Queued or
            DownloadState.Paused or
            DownloadState.Failed or
            DownloadState.Completed => false,

            _ => true
        };

        private DownloadState _state;
        public DownloadState State
        {
            get => _state;
            set
            {
                _state = value; OnPropertyChanged(string.Empty); // trigger on prop changed on all to refresh info
            }
        }

        private DownloadProgress _downloadProgress = new();
        public DownloadProgress DownloadProgress
        {
            get => _downloadProgress;
            set
            {
                _downloadProgress = value;

                if (value != null)
                {
                    State = value.State;
                    PercentText = $"{value.Percent,5:0.0}%";
                    RateText = $"{Parsers.ParseBytes(value.Rate)} MB/s";

                    if (SizeText.Contains("unknown") && value.TotalBytes != "NA") // fallback estimate
                    {
                        var approxSize = double.Parse(value.TotalBytes) * 1.07; // audio usually increases filesize by 7% ish
                        SizeText = $"{Parsers.ParseBytes(approxSize.ToString())} MB";
                        OnPropertyChanged(nameof(DurationAndSizeText));
                    }
                }
            }
        }

        public DownloadItem(ICommand? removeDownloadFromList = null, ICommand? pauseOrResumeDownload = null, ICommand? copyDownloadUrl = null)
        {
            RemoveDownloadFromList = removeDownloadFromList;
            PauseOrResumeDownload = pauseOrResumeDownload;
            CopyDownloadUrl = copyDownloadUrl;
        }
    }
}
