#region

using System.Collections.Generic;
using TMPro;
using UnityEngine;

#endregion

namespace Imperium.Interface.Common;

internal static class ImpLocalize
{
    internal static void Text(Transform root, string path, string key)
    {
        var text = root.Find(path)?.GetComponent<TMP_Text>();
        if (!text) return;

        var localizedText = text.GetComponent<LocalizedText>() ?? text.gameObject.AddComponent<LocalizedText>();
        localizedText.Key = key;
        localizedText.Refresh();
    }

    internal static void ApplyMap(Transform root, IReadOnlyDictionary<string, string> map)
    {
        foreach (var entry in map)
        {
            Text(root, entry.Key, entry.Value);
        }
    }
}
