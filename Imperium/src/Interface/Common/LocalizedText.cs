#region

using Imperium.Core.Localization;
using Imperium.Util;
using TMPro;
using UnityEngine;

#endregion

namespace Imperium.Interface.Common;

internal sealed class LocalizedText : MonoBehaviour
{
    internal string Key { get; set; }

    private TMP_Text text;
    private TMP_FontAsset originalFont;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
        originalFont = text.font;
        ImpLocalization.OnLanguageChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        ImpLocalization.OnLanguageChanged -= Refresh;
    }

    internal void Refresh()
    {
        if (!text || string.IsNullOrEmpty(Key)) return;

        text.text = ImpLocalization.T(Key);
        var chineseFont = ImpLocalization.CurrentLanguage.Value == ImpLanguage.Chinese ? ImpAssets.GetChineseFont() : null;
        text.font = chineseFont ? chineseFont : originalFont;
    }
}
