#region

using System;
using System.Linq;
using Imperium.Core.Localization;
using Imperium.Util;
using Librarium.Binding;
using TMPro;
using UnityEngine;

#endregion

namespace Imperium.Interface.Common;

internal static class ImpLocalizedDropdown
{
    internal static void BindLanguage(TMP_Dropdown dropdown, ImpConfig<ImpLanguage> binding)
    {
        var values = new[] { ImpLanguage.English, ImpLanguage.Chinese };
        var label = dropdown.captionText ? dropdown.captionText : dropdown.transform.Find("Label")?.GetComponent<TMP_Text>();
        var itemLabel = dropdown.itemText ? dropdown.itemText : dropdown.template?.Find("Viewport/Content/Item/Item Label")?.GetComponent<TMP_Text>();
        if (label) dropdown.captionText = label;
        if (itemLabel) dropdown.itemText = itemLabel;

        var originalLabelFont = label ? label.font : null;
        var originalItemLabelFont = itemLabel ? itemLabel.font : null;

        void Refresh()
        {
            ApplyFont();

            dropdown.options = values
                .Select(value => new TMP_Dropdown.OptionData(ImpLocalization.T(GetLanguageKey(value))))
                .ToList();
            dropdown.value = Array.IndexOf(values, binding.Value);
            dropdown.RefreshShownValue();
        }

        void ApplyFont()
        {
            var chineseFont = ImpLocalization.CurrentLanguage.Value == ImpLanguage.Chinese ? ImpAssets.GetChineseFont() : null;
            if (label) label.font = chineseFont ? chineseFont : originalLabelFont;
            if (itemLabel) itemLabel.font = chineseFont ? chineseFont : originalItemLabelFont;
            if (dropdown.captionText) dropdown.captionText.font = label ? label.font : originalLabelFont;
            if (dropdown.itemText) dropdown.itemText.font = itemLabel ? itemLabel.font : originalItemLabelFont;
        }

        void ApplyFontToOpenList(TMP_Dropdown target)
        {
            var chineseFont = ImpLocalization.CurrentLanguage.Value == ImpLanguage.Chinese ? ImpAssets.GetChineseFont() : null;
            var font = chineseFont ? chineseFont : originalItemLabelFont;
            var dropdownList = target.transform.Find("Dropdown List");
            if (!dropdownList) return;

            foreach (var text in dropdownList.GetComponentsInChildren<TMP_Text>(true)) text.font = font;
        }

        dropdown.onValueChanged.AddListener(_ => ApplyFontToOpenList(dropdown));

        Refresh();
        ImpLocalization.OnLanguageChanged += Refresh;

        dropdown.onValueChanged.AddListener(index =>
        {
            if (index < 0 || index >= values.Length) return;

            binding.Set(values[index]);
        });

        binding.OnUpdate += _ => Refresh();
    }

    private static string GetLanguageKey(ImpLanguage language) => language switch
    {
        ImpLanguage.Chinese => Loc.Preferences.LanguageChinese,
        _ => Loc.Preferences.LanguageEnglish
    };
}
