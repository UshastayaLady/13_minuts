using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Dropdown))]
public class LanguageDropdown : MonoBehaviour
{
    [Serializable]
    private class LanguageOption
    {
        public GameLanguage Language;
        public string DisplayName;
    }

    [SerializeField] private List<LanguageOption> _languages = new List<LanguageOption>
    {
        new LanguageOption { Language = GameLanguage.Russian, DisplayName = "Русский" },
        new LanguageOption { Language = GameLanguage.English, DisplayName = "English" }
    };

    private readonly LocalizationBinding _localization = new LocalizationBinding();
    private readonly List<GameLanguage> _availableLanguages = new List<GameLanguage>();
    private TMP_Dropdown _dropdown;

    private void Awake()
    {
        _dropdown = GetComponent<TMP_Dropdown>();
        var options = new List<string>();
        if (_languages != null)
        {
            foreach (LanguageOption option in _languages)
            {
                if (option == null || !Enum.IsDefined(typeof(GameLanguage), option.Language) || _availableLanguages.Contains(option.Language))
                    continue;

                _availableLanguages.Add(option.Language);
                options.Add(string.IsNullOrWhiteSpace(option.DisplayName) ? option.Language.ToString() : option.DisplayName);
            }
        }

        _dropdown.ClearOptions();
        _dropdown.AddOptions(options);
    }

    private void OnEnable()
    {
        _dropdown.onValueChanged.AddListener(OnLanguageSelected);
        _localization.Connect(Refresh);
    }

    private void OnDisable()
    {
        _dropdown.onValueChanged.RemoveListener(OnLanguageSelected);
        _localization.Disconnect();
    }

    private void OnLanguageSelected(int index)
    {
        if (index >= 0 && index < _availableLanguages.Count)
            _localization.Service.SetLanguage(_availableLanguages[index]);
    }

    private void Refresh()
    {
        int index = _availableLanguages.IndexOf(_localization.Service.CurrentLanguage);
        _dropdown.interactable = _availableLanguages.Count > 0;
        if (index < 0)
        {
            // Keep the selected value valid even if the Inspector list omits the saved language.
            index = _availableLanguages.Count;
            _availableLanguages.Add(_localization.Service.CurrentLanguage);
            _dropdown.AddOptions(new List<string> { _localization.Service.CurrentLanguage.ToString() });
            _dropdown.interactable = true;
        }

        _dropdown.SetValueWithoutNotify(index);
        _dropdown.RefreshShownValue();
    }
}
