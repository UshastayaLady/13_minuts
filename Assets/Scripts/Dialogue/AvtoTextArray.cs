using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class PrologScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private LocalizationTable _table;
    [SerializeField] private List<string> _keysText = new();

    [SerializeField] private float _textDuration = 5f;
    [SerializeField] private UnityEvent _onCompleted;

    private void Start()
    {
        StartCoroutine(ShowTexts());
    }

    private IEnumerator ShowTexts()
    {
        foreach (string key in _keysText)
        {
            _text.text = LocalizationManager.Service.GetText(_table, key);
            yield return new WaitForSeconds(_textDuration);
        }

        _onCompleted?.Invoke();
    }
}
