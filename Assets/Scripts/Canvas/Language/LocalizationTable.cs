using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LocalizationTable", menuName = "UI/LocalizationTable/Table")]
public class LocalizationTable : ScriptableObject
{
    [Serializable]
    private class Translation
    {
        public GameLanguage Language;
        [TextArea(2, 6)] public string Text;
    }

    [Serializable]
    private class Entry
    {
        public string Key;
        public List<Translation> Translations = new List<Translation>();
    }

    [SerializeField] private List<Entry> _entries = new List<Entry>();

    private Dictionary<string, Dictionary<GameLanguage, string>> _lookup;

    private void OnEnable()
    {
        _lookup = null;
    }

    public bool TryGetText(string key, GameLanguage language, out string text)
    {
        text = null;
        if (string.IsNullOrWhiteSpace(key))
            return false;

        if (_lookup == null)
            BuildLookup();

        return _lookup.TryGetValue(key, out var translations) && translations.TryGetValue(language, out text) && !string.IsNullOrWhiteSpace(text);
    }

    private void BuildLookup()
    {
        _lookup = new Dictionary<string, Dictionary<GameLanguage, string>>(StringComparer.Ordinal);
        if (_entries == null)
            return;

        foreach (Entry entry in _entries)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.Key) || _lookup.ContainsKey(entry.Key))
                continue;

            var translations = new Dictionary<GameLanguage, string>();
            _lookup.Add(entry.Key, translations);
            if (entry.Translations == null)
                continue;

            foreach (Translation translation in entry.Translations)
            {
                if (translation == null || !Enum.IsDefined(typeof(GameLanguage), translation.Language) || string.IsNullOrWhiteSpace(translation.Text) || translations.ContainsKey(translation.Language))
                    continue;

                translations.Add(translation.Language, translation.Text);
            }
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        _lookup = null;
        ValidateEntries();
    }

    [ContextMenu("Validate translations")]
    private void ValidateEntries()
    {
        if (_entries == null)
            return;

        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (Entry entry in _entries)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.Key))
            {
                Debug.LogError("Localization table contains an empty key.", this);
                continue;
            }

            if (!keys.Add(entry.Key))
                Debug.LogError($"Duplicate localization key: {entry.Key}", this);

            var languages = new HashSet<GameLanguage>();
            if (entry.Translations != null)
            {
                foreach (Translation translation in entry.Translations)
                {
                    if (translation == null)
                        continue;
                    if (!Enum.IsDefined(typeof(GameLanguage), translation.Language))
                        Debug.LogError($"Key '{entry.Key}' has an invalid language.", this);
                    if (!languages.Add(translation.Language))
                        Debug.LogError($"Key '{entry.Key}' repeats language '{translation.Language}'.", this);
                    if (string.IsNullOrWhiteSpace(translation.Text))
                        Debug.LogWarning($"Key '{entry.Key}' has an empty translation for '{translation.Language}'.", this);
                }
            }

            foreach (GameLanguage language in Enum.GetValues(typeof(GameLanguage)))
            {
                if (!languages.Contains(language))
                    Debug.LogWarning($"Key '{entry.Key}' is missing language '{language}'.", this);
            }
        }
    }
#endif
}
