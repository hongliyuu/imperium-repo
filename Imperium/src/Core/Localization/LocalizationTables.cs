#region

using System.Collections.Generic;

#endregion

namespace Imperium.Core.Localization;

internal static class LocalizationTables
{
    internal static readonly Dictionary<string, string> English = new()
    {
        [Loc.Preferences.LanguageTitle] = "Language",
        [Loc.Preferences.LanguageEnglish] = "English",
        [Loc.Preferences.LanguageChinese] = "Chinese"
    };

    internal static readonly Dictionary<string, string> Chinese = new()
    {
        [Loc.Preferences.LanguageTitle] = "语言",
        [Loc.Preferences.LanguageEnglish] = "英文",
        [Loc.Preferences.LanguageChinese] = "中文"
    };
}
