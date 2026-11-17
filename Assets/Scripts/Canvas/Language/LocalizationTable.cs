using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameLanguage
{
    Russian = 0,
    English = 1
}

[CreateAssetMenu(fileName = "LocalizationTable", menuName = "UI/LocalizationTable/Table")]
public class LocalizationTable : ScriptableObject
{
    [Serializable]
    private class Translation
    {
        public GameLanguage Language;

        [TextArea(2, 6)]
        public string Text;
    }

    [Serializable]
    private class Entry
    {
        public string Key;
        public List<Translation> Translations = new List<Translation>();
    }

    [SerializeField] private List<Entry> _entries = new List<Entry>();

    private Dictionary<string, Entry> _lookup;

    private void OnEnable()
    {
        _lookup = null;
    }

    private string FindTranslation(Entry entry, GameLanguage language)
    {
        if (entry.Translations == null)
            return null;

        foreach (Translation translation in entry.Translations)
        {
            if (translation == null)
                continue;

            if (translation.Language == language
                && !string.IsNullOrWhiteSpace(translation.Text))
            {
                return translation.Text;
            }
        }

        return null;
    }

    private void BuildLookup()
    {
        _lookup = new Dictionary<string, Entry>(StringComparer.Ordinal);

        foreach (Entry entry in _entries)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.Key))
                continue;

            if (_lookup.ContainsKey(entry.Key))
            {
                Debug.LogWarning($"Повторяющийся ключ локализации: {entry.Key}", this);

                continue;
            }

            _lookup.Add(entry.Key, entry);
        }
    }
    public string GetText(string key, GameLanguage language)
    {
        if (string.IsNullOrWhiteSpace(key))
            return string.Empty;

        if (_lookup == null)
            BuildLookup();

        if (!_lookup.TryGetValue(key, out Entry entry))
            return $"[{key}]";

        string translation = FindTranslation(entry, language);

        // Если нужного перевода нет, используем русский.
        if (string.IsNullOrWhiteSpace(translation)
            && language != GameLanguage.Russian)
        {
            translation = FindTranslation(entry, GameLanguage.Russian);
        }

        return string.IsNullOrWhiteSpace(translation)
            ? $"[{key}]"
            : translation;
    }

    #if UNITY_EDITOR
    private void OnValidate()
    {
        _lookup = null;

        foreach (Entry entry in _entries)
        {
            if (entry == null || entry.Translations == null)
                continue;

            var usedLanguages = new HashSet<GameLanguage>();

            foreach (Translation translation in entry.Translations)
            {
                if (translation == null)
                    continue;

                if (!usedLanguages.Add(translation.Language))
                {
                    Debug.LogError(
                        $"Ключ '{entry.Key}': язык " +
                        $"'{translation.Language}' указан несколько раз. " +
                        "Оставь только один перевод для этого языка.",
                        this);
                }
            }
        }
    }
    #endif
}