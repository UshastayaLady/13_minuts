using TMPro;
using UnityEngine;

public class VewTimer : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Color _startColor;
    [SerializeField] private Color _finishedColor;
    [SerializeField] private Color _finishColor;

    private void Start()
    {
        ChangeColor(_startColor);
    }

    private void Update()
    {
        TakeTimer();
    }

    private void TakeTimer()
    {
        int totalSeconds = TimerManager.Instance.GetTime();
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;       

        if (totalSeconds <= 0 && seconds <= 15)
        {
            ChangeColor(_finishedColor);
        }
        else if (totalSeconds <= 0 && seconds <= 0)
        {
            ChangeColor(_finishColor);
        }

        UpdateDisplay(minutes, seconds);
    }

    private void ChangeColor(Color color)
    {
        timerText.color = color;
    }

    private void UpdateDisplay(int minutes, int seconds)
    {
        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}
