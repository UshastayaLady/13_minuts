using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

[DefaultExecutionOrder(-1000)]
public class LocalizationManager : MonoBehaviour
{
    private const string LanguageSaveKey = "Settings.Language";

    public static LocalizationManager Instance { get; private set; }

    public static event Action LanguageChanged;

    [SerializeField]
    private GameLanguage _defaultLanguage =
        GameLanguage.Russian;

    public GameLanguage CurrentLanguage { get; private set; }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
        LanguageChanged = null;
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

        int savedLanguage = PlayerPrefs.GetInt(
            LanguageSaveKey,
            (int)_defaultLanguage);

        CurrentLanguage = Enum.IsDefined(
            typeof(GameLanguage), savedLanguage)
                ? (GameLanguage)savedLanguage
                : _defaultLanguage;

        LanguageChanged?.Invoke();
    }

    public void SetLanguage(GameLanguage language)
    {
        if (!Enum.IsDefined(typeof(GameLanguage), language))
            return;

        if (CurrentLanguage == language)
            return;

        CurrentLanguage = language;

        PlayerPrefs.SetInt(LanguageSaveKey, (int)language);
        PlayerPrefs.Save();

        LanguageChanged?.Invoke();
    }

    // ƒл€ Dropdown: 0 Ч русский, 1 Ч английский.
    public void SetLanguageByIndex(int index)
    {
        if (!Enum.IsDefined(typeof(GameLanguage), index))
            return;

        SetLanguage((GameLanguage)index);
    }

    public void UseRussian()
    {
        SetLanguage(GameLanguage.Russian);
    }

    public void UseEnglish()
    {
        SetLanguage(GameLanguage.English);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}