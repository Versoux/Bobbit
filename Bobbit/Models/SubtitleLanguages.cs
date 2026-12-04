// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Bobbit.ViewModels;

namespace Bobbit.Models
{
    public class SubtitleLanguage : BaseViewModel
    {
        public string LanguageCode { get; set; } = string.Empty;
        public string EnglishName { get; set; } = string.Empty;
        public string NativeName { get; set; } = string.Empty;
        public string Args => $"{LanguageCode}.*";

        private bool _isSelected = false;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }


        public static List<SubtitleLanguage> Languages => new List<SubtitleLanguage>
        {
            new SubtitleLanguage
            {
                LanguageCode = "en",
                EnglishName = "English",
                NativeName = "English"
            },
            new SubtitleLanguage
            {
                LanguageCode = "es",
                EnglishName = "Spanish",
                NativeName = "Español"
            },
            new SubtitleLanguage
            {
                LanguageCode = "fr",
                EnglishName = "French",
                NativeName = "Français"
            },
            new SubtitleLanguage
            {
                LanguageCode = "de",
                EnglishName = "German",
                NativeName = "Deutsch"
            },
            new SubtitleLanguage
            {
                LanguageCode = "it",
                EnglishName = "Italian",
                NativeName = "Italiano"
            },
            new SubtitleLanguage
            {
                LanguageCode = "pt",
                EnglishName = "Portuguese",
                NativeName = "Português"
            },
            new SubtitleLanguage
            {
                LanguageCode = "nl",
                EnglishName = "Dutch",
                NativeName = "Nederlands"
            },
            new SubtitleLanguage
            {
                LanguageCode = "pl",
                EnglishName = "Polish",
                NativeName = "Polski"
            },
            new SubtitleLanguage
            {
                LanguageCode = "uk",
                EnglishName = "Ukrainian",
                NativeName = "Українська"
            },
            new SubtitleLanguage
            {
                LanguageCode = "ru",
                EnglishName = "Russian",
                NativeName = "Русский"
            },
            new SubtitleLanguage
            {
                LanguageCode = "el",
                EnglishName = "Greek",
                NativeName = "Ελληνικά"
            },
            new SubtitleLanguage
            {
                LanguageCode = "sv",
                EnglishName = "Swedish",
                NativeName = "Svenska"
            },
            new SubtitleLanguage
            {
                LanguageCode = "no",
                EnglishName = "Norwegian",
                NativeName = "Norsk"
            },
            new SubtitleLanguage
            {
                LanguageCode = "da",
                EnglishName = "Danish",
                NativeName = "Dansk"
            },
            new SubtitleLanguage
            {
                LanguageCode = "fi",
                EnglishName = "Finnish",
                NativeName = "Suomi"
            },
            new SubtitleLanguage
            {
                LanguageCode = "cs",
                EnglishName = "Czech",
                NativeName = "Čeština"
            },
            new SubtitleLanguage
            {
                LanguageCode = "ro",
                EnglishName = "Romanian",
                NativeName = "Română"
            },
            new SubtitleLanguage
            {
                LanguageCode = "hu",
                EnglishName = "Hungarian",
                NativeName = "Magyar"
            },
            new SubtitleLanguage
            {
                LanguageCode = "tr",
                EnglishName = "Turkish",
                NativeName = "Türkçe"
            },
            new SubtitleLanguage
            {
                LanguageCode = "ar",
                EnglishName = "Arabic",
                NativeName = "العربية"
            },
            new SubtitleLanguage
            {
                LanguageCode = "he",
                EnglishName = "Hebrew",
                NativeName = "עברית"
            },
            new SubtitleLanguage
            {
                LanguageCode = "fa",
                EnglishName = "Persian",
                NativeName = "فارسی"
            },
            new SubtitleLanguage
            {
                LanguageCode = "ur",
                EnglishName = "Urdu",
                NativeName = "اردو"
            },
            new SubtitleLanguage
            {
                LanguageCode = "hi",
                EnglishName = "Hindi",
                NativeName = "हिन्दी"
            },
            new SubtitleLanguage
            {
                LanguageCode = "bn",
                EnglishName = "Bengali",
                NativeName = "বাংলা"
            },
            new SubtitleLanguage
            {
                LanguageCode = "ta",
                EnglishName = "Tamil",
                NativeName = "தமிழ்"
            },
            new SubtitleLanguage
            {
                LanguageCode = "zh",
                EnglishName = "Chinese",
                NativeName = "中文"
            },
            new SubtitleLanguage
            {
                LanguageCode = "ja",
                EnglishName = "Japanese",
                NativeName = "日本語"
            },
            new SubtitleLanguage
            {
                LanguageCode = "ko",
                EnglishName = "Korean",
                NativeName = "한국어"
            },
            new SubtitleLanguage
            {
                LanguageCode = "th",
                EnglishName = "Thai",
                NativeName = "ไทย"
            },
            new SubtitleLanguage
            {
                LanguageCode = "vi",
                EnglishName = "Vietnamese",
                NativeName = "Tiếng Việt"
            },
            new SubtitleLanguage
            {
                LanguageCode = "id",
                EnglishName = "Indonesian",
                NativeName = "Bahasa Indonesia"
            },
            new SubtitleLanguage
            {
                LanguageCode = "ms",
                EnglishName = "Malay",
                NativeName = "Bahasa Melayu"
            },
            new SubtitleLanguage
            {
                LanguageCode = "fil",
                EnglishName = "Filipino",
                NativeName = "Filipino"
            },
            new SubtitleLanguage
            {
                LanguageCode = "sw",
                EnglishName = "Swahili",
                NativeName = "Kiswahili"
            },
            new SubtitleLanguage
            {
                LanguageCode = "sr",
                EnglishName = "Serbian",
                NativeName = "Српски"
            },
            new SubtitleLanguage
            {
                LanguageCode = "hr",
                EnglishName = "Croatian",
                NativeName = "Hrvatski"
            },
            new SubtitleLanguage
            {
                LanguageCode = "bg",
                EnglishName = "Bulgarian",
                NativeName = "Български"
            },
            new SubtitleLanguage
            {
                LanguageCode = "sk",
                EnglishName = "Slovak",
                NativeName = "Slovenčina"
            },
            new SubtitleLanguage
            {
                LanguageCode = "ca",
                EnglishName = "Catalan",
                NativeName = "Català"
            }
        };

        /*public static SubtitleLanguage English()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "en",
                EnglishName = "English",
                NativeName = "English"
            };
        }

        public static SubtitleLanguage Spanish()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "es",
                EnglishName = "Spanish",
                NativeName = "Español"
            };
        }

        public static SubtitleLanguage French()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "fr",
                EnglishName = "French",
                NativeName = "Français"
            };
        }

        public static SubtitleLanguage German()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "de",
                EnglishName = "German",
                NativeName = "Deutsch"
            };
        }

        public static SubtitleLanguage Italian()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "it",
                EnglishName = "Italian",
                NativeName = "Italiano"
            };
        }

        public static SubtitleLanguage Portuguese()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "pt",
                EnglishName = "Portuguese",
                NativeName = "Português"
            };
        }

        public static SubtitleLanguage Dutch()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "nl",
                EnglishName = "Dutch",
                NativeName = "Nederlands"
            };
        }

        public static SubtitleLanguage Polish()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "pl",
                EnglishName = "Polish",
                NativeName = "Polski"
            };
        }

        public static SubtitleLanguage Ukrainian()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "uk",
                EnglishName = "Ukrainian",
                NativeName = "Українська"
            };
        }

        public static SubtitleLanguage Russian()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "ru",
                EnglishName = "Russian",
                NativeName = "Русский"
            };
        }

        public static SubtitleLanguage Greek()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "el",
                EnglishName = "Greek",
                NativeName = "Ελληνικά"
            };
        }

        public static SubtitleLanguage Swedish()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "sv",
                EnglishName = "Swedish",
                NativeName = "Svenska"
            };
        }

        public static SubtitleLanguage Norwegian()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "no",
                EnglishName = "Norwegian",
                NativeName = "Norsk"
            };
        }

        public static SubtitleLanguage Danish()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "da",
                EnglishName = "Danish",
                NativeName = "Dansk"
            };
        }

        public static SubtitleLanguage Finnish()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "fi",
                EnglishName = "Finnish",
                NativeName = "Suomi"
            };
        }

        public static SubtitleLanguage Czech()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "cs",
                EnglishName = "Czech",
                NativeName = "Čeština"
            };
        }

        public static SubtitleLanguage Romanian()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "ro",
                EnglishName = "Romanian",
                NativeName = "Română"
            };
        }

        public static SubtitleLanguage Hungarian()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "hu",
                EnglishName = "Hungarian",
                NativeName = "Magyar"
            };
        }

        public static SubtitleLanguage Turkish()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "tr",
                EnglishName = "Turkish",
                NativeName = "Türkçe"
            };
        }

        public static SubtitleLanguage Arabic()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "ar",
                EnglishName = "Arabic",
                NativeName = "العربية"
            };
        }

        public static SubtitleLanguage Hebrew()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "he",
                EnglishName = "Hebrew",
                NativeName = "עברית"
            };
        }

        public static SubtitleLanguage Persian()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "fa",
                EnglishName = "Persian",
                NativeName = "فارسی"
            };
        }

        public static SubtitleLanguage Urdu()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "ur",
                EnglishName = "Urdu",
                NativeName = "اردو"
            };
        }

        public static SubtitleLanguage Hindi()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "hi",
                EnglishName = "Hindi",
                NativeName = "हिन्दी"
            };
        }

        public static SubtitleLanguage Bengali()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "bn",
                EnglishName = "Bengali",
                NativeName = "বাংলা"
            };
        }

        public static SubtitleLanguage Tamil()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "ta",
                EnglishName = "Tamil",
                NativeName = "தமிழ்"
            };
        }

        public static SubtitleLanguage Chinese()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "zh",
                EnglishName = "Chinese",
                NativeName = "中文"
            };
        }

        public static SubtitleLanguage Japanese()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "ja",
                EnglishName = "Japanese",
                NativeName = "日本語"
            };
        }

        public static SubtitleLanguage Korean()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "ko",
                EnglishName = "Korean",
                NativeName = "한국어"
            };
        }

        public static SubtitleLanguage Thai()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "th",
                EnglishName = "Thai",
                NativeName = "ไทย"
            };
        }

        public static SubtitleLanguage Vietnamese()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "vi",
                EnglishName = "Vietnamese",
                NativeName = "Tiếng Việt"
            };
        }

        public static SubtitleLanguage Indonesian()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "id",
                EnglishName = "Indonesian",
                NativeName = "Bahasa Indonesia"
            };
        }

        public static SubtitleLanguage Malay()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "ms",
                EnglishName = "Malay",
                NativeName = "Bahasa Melayu"
            };
        }

        public static SubtitleLanguage Filipino()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "fil",
                EnglishName = "Filipino",
                NativeName = "Filipino"
            };
        }

        public static SubtitleLanguage Swahili()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "sw",
                EnglishName = "Swahili",
                NativeName = "Kiswahili"
            };
        }

        public static SubtitleLanguage Serbian()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "sr",
                EnglishName = "Serbian",
                NativeName = "Српски"
            };
        }

        public static SubtitleLanguage Croatian()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "hr",
                EnglishName = "Croatian",
                NativeName = "Hrvatski"
            };
        }

        public static SubtitleLanguage Bulgarian()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "bg",
                EnglishName = "Bulgarian",
                NativeName = "Български"
            };
        }

        public static SubtitleLanguage Slovak()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "sk",
                EnglishName = "Slovak",
                NativeName = "Slovenčina"
            };
        }

        public static SubtitleLanguage Catalan()
        {
            return new SubtitleLanguage()
            {
                LanguageCode = "ca",
                EnglishName = "Catalan",
                NativeName = "Català"
            };
        }*/
    }
}
