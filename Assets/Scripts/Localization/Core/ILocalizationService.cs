using System;

public interface ILocalizationService
{
    GameLanguage CurrentLanguage { get; }
    event Action LanguageChanged;
    string GetText(LocalizationTable table, string key);
    void SetLanguage(GameLanguage language);
}
