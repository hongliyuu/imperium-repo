#region

using System;
using System.Collections.Generic;
using Librarium.Binding;

#endregion

namespace Imperium.Core.Localization;

internal static class ImpLocalization
{
    internal static readonly ImpBinding<ImpLanguage> CurrentLanguage = new(ImpLanguage.English);

    internal static event Action OnLanguageChanged;

    internal static void SetLanguage(ImpLanguage language)
    {
        if (CurrentLanguage.Value == language) return;

        CurrentLanguage.Set(language);
        OnLanguageChanged?.Invoke();
    }

    internal static string T(string key)
    {
        var currentTable = CurrentLanguage.Value == ImpLanguage.Chinese
            ? LocalizationTables.Chinese
            : LocalizationTables.English;

        if (currentTable.TryGetValue(key, out var value)) return value;
        return LocalizationTables.English.GetValueOrDefault(key, key);
    }

    internal static string T(string key, params object[] args) => string.Format(T(key), args);
}
