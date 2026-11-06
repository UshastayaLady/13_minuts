using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class AnswerButtonDialogue : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    private Button _button;
    private Answer _answer;

    public event Action<Answer> Selected;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(OnClick);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnClick);
    }

    public void Initialize(Answer answer, string translatedText)
    {
        _answer = answer;
        _text.text = translatedText;
    }

    private void OnClick()
    {
        if (_answer != null)
            Selected?.Invoke(_answer);
    }
}