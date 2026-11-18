using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ArrayLocalizedText : MonoBehaviour
{
    [Serializable]
    private class Label
    {
        public TMP_Text Text;
        public string Key;
    }

    [SerializeField] private LocalizationTable _table;
    [SerializeField] private List<Label> _labels = new List<Label>();

    private readonly LocalizationBinding _localization = new LocalizationBinding();

    private void OnEnable()
    {
        _localization.Connect(Refresh);
    }

    private void OnDisable()
    {
        _localization.Disconnect();
    }

    public void Refresh()
    {
        if (_labels == null)
            return;

        foreach (Label label in _labels)
        {
            if (label == null || label.Text == null)
                continue;

            label.Text.text = _localization.Service.GetText(_table, label.Key);
        }
    }
}
