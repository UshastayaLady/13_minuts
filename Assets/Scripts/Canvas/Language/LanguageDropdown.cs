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

    [SerializeField]
    private List<LanguageOption> _languages = new List<LanguageOption>
    {
        new LanguageOption
        {
            Language = GameLanguage.Russian,
            DisplayName = "Русский"
        },
        new LanguageOption
        {
            Language = GameLanguage.English,
            DisplayName = "English"
        }
    };

    private TMP_Dropdown _dropdown;

    private void Awake()
    {
        _dropdown = GetComponent<TMP_Dropdown>();

        var options = new List<string>();

        foreach (LanguageOption option in _languages)
            options.Add(option.DisplayName);

        _dropdown.ClearOptions();
        _dropdown.AddOptions(options);
    }

    private void OnEnable()
    {
        _dropdown.onValueChanged.AddListener(OnLanguageSelected);
        LocalizationManager.LanguageChanged += Refresh;

        Refresh();
    }

    private void OnDisable()
    {
        _dropdown.onValueChanged.RemoveListener(OnLanguageSelected);
        LocalizationManager.LanguageChanged -= Refresh;
    }

    private void OnLanguageSelected(int index)
    {
        if (index < 0 || index >= _languages.Count)
            return;

        LocalizationManager manager = LocalizationManager.Instance;

        if (manager == null)
            return;

        manager.SetLanguage(_languages[index].Language);
    }

    private void Refresh()
    {
        LocalizationManager manager = LocalizationManager.Instance;

        _dropdown.interactable =
            manager != null && _languages.Count > 0;

        if (manager == null)
            return;

        int index = _languages.FindIndex(
            option => option.Language == manager.CurrentLanguage);

        if (index < 0)
            return;

        // Обновляем отображение без повторного переключения языка.
        _dropdown.SetValueWithoutNotify(index);
        _dropdown.RefreshShownValue();
    }
}