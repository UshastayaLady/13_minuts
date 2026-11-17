using System;
using UnityEngine;

public sealed class PlayerPrefsLanguageSettings : ILanguageSettings
{
    private const string SaveKey = "Settings.Language";

    public GameLanguage Load(GameLanguage defaultLanguage)
    {
        int savedLanguage = PlayerPrefs.GetInt(SaveKey, (int)defaultLanguage);
        return Enum.IsDefined(typeof(GameLanguage), savedLanguage) ? (GameLanguage)savedLanguage : defaultLanguage;
    }

    public void Save(GameLanguage language)
    {
        PlayerPrefs.SetInt(SaveKey, (int)language);
        PlayerPrefs.Save();
    }
}
