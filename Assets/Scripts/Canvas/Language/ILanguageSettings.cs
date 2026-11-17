public interface ILanguageSettings
{
    GameLanguage Load(GameLanguage defaultLanguage);
    void Save(GameLanguage language);
}
