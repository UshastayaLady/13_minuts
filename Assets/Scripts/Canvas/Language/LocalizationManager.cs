using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class LocalizationManager : MonoBehaviour
{
    [SerializeField] private GameLanguage _defaultLanguage = GameLanguage.Russian;

    private static ILocalizationService _service;

    public static LocalizationManager Instance { get; private set; }
    public static ILocalizationService Service => _service ??= CreateService(GameLanguage.Russian);
    public GameLanguage CurrentLanguage => Service.CurrentLanguage;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
        _service = null;
    }

    private static ILocalizationService CreateService(GameLanguage defaultLanguage)
    {
        return new LocalizationService(new PlayerPrefsLanguageSettings(), defaultLanguage);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        _service ??= CreateService(_defaultLanguage);
    }

    public void SetLanguage(GameLanguage language)
    {
        Service.SetLanguage(language);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
