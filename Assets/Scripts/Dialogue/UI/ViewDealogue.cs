using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ViewDealogue : MonoBehaviour
{
    [SerializeField] private TMP_Text _nameNps;
    [SerializeField] private TMP_Text _textNps;

    [SerializeField] private Transform _answersContainer;
    [SerializeField] private AnswerButtonDialogue _answerPrefab;

    private readonly List<AnswerButtonDialogue> _buttons = new();

    public event Action<Answer> AnswerSelected;

    private void ClearAnswers()
    {
        foreach (AnswerButtonDialogue button in _buttons)
        {
            if (button != null)
                button.gameObject.SetActive(false);
        }
    }

    private void OnAnswerSelected(Answer answer)
    {
        AnswerSelected?.Invoke(answer);
    }

    public void Clear()
    {
        ClearAnswers();

        _nameNps.text = string.Empty;
        _textNps.text = string.Empty;
    }

    public void Show(string npcName, string replica, IReadOnlyList<Answer> availableAnswers, Func<Answer, string> getAnswerText)
    {
        // Скрываем только лишние кнопки от предыдущей реплики.
        for (int i = availableAnswers.Count; i < _buttons.Count; i++)
        {
            _buttons[i].gameObject.SetActive(false);
        }

        _nameNps.text = npcName;
        _textNps.text = replica;

        for (int i = 0; i < availableAnswers.Count; i++)
        {
            if (i >= _buttons.Count)
            {
                AnswerButtonDialogue button =
                    Instantiate(_answerPrefab, _answersContainer);

                button.Selected += OnAnswerSelected;
                _buttons.Add(button);
            }

            Answer answer = availableAnswers[i];
            AnswerButtonDialogue currentButton = _buttons[i];

            currentButton.Initialize(answer, getAnswerText(answer));
            currentButton.gameObject.SetActive(true);
        }
    }

    private void OnDestroy()
    {
        foreach (AnswerButtonDialogue button in _buttons)
        {
            if (button != null)
                button.Selected -= OnAnswerSelected;
        }
    }
}