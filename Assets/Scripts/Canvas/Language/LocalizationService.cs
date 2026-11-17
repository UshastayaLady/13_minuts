using System;

public sealed class LocalizationService : ILocalizationService
{
    private readonly ILanguageSettings _settings;
    private readonly GameLanguage _fallbackLanguage;

    public GameLanguage CurrentLanguage { get; private set; }
    public event Action LanguageChanged;

    public LocalizationService(ILanguageSettings settings, GameLanguage defaultLanguage, GameLanguage fallbackLanguage = GameLanguage.Russian)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        if (!Enum.IsDefined(typeof(GameLanguage), defaultLanguage))
            throw new ArgumentOutOfRangeException(nameof(defaultLanguage));
        if (!Enum.IsDefined(typeof(GameLanguage), fallbackLanguage))
            throw new ArgumentOutOfRangeException(nameof(fallbackLanguage));

        _fallbackLanguage = fallbackLanguage;
        GameLanguage savedLanguage = _settings.Load(defaultLanguage);
        CurrentLanguage = Enum.IsDefined(typeof(GameLanguage), savedLanguage) ? savedLanguage : defaultLanguage;
    }

    public string GetText(LocalizationTable table, string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return string.Empty;
        if (table == null)
            return $"[{key}]";
        if (table.TryGetText(key, CurrentLanguage, out string text))
            return text;
        if (CurrentLanguage != _fallbackLanguage && table.TryGetText(key, _fallbackLanguage, out text))
            return text;

        return $"[{key}]";
    }

    public void SetLanguage(GameLanguage language)
    {
        if (!Enum.IsDefined(typeof(GameLanguage), language) || CurrentLanguage == language)
            return;

        _settings.Save(language);
        CurrentLanguage = language;
        LanguageChanged?.Invoke();
    }
}
