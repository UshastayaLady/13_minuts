using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MenuLocalization : MonoBehaviour
{
    [Serializable]
    private class Label
    {
        public TMP_Text Text;
        public string Key;
    }

    [SerializeField] private LocalizationTable _table;
    [SerializeField] private List<Label> _labels = new List<Label>();

    private void OnEnable()
    {
        LocalizationManager.LanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        LocalizationManager.LanguageChanged -= Refresh;
    }

    public void Refresh()
    {
        if (_table == null)
        {
            Debug.LogError("Ќе назначена таблица переводов меню.", this);

            return;
        }

        LocalizationManager manager = LocalizationManager.Instance;

        GameLanguage language = manager != null
            ? manager.CurrentLanguage
            : GameLanguage.Russian;

        foreach (Label label in _labels)
        {
            if (label == null || label.Text == null)
                continue;

            label.Text.text = _table.GetText(label.Key, language);
        }
    }
}