using System;
using UnityEngine;

[DefaultExecutionOrder(-1)]
public class TimerManager : MonoBehaviour
{
    [SerializeField] private double _timeMinuts = 13;
    private double _timeGame;
    private double _timeStart;
    private double _nextLogTome;
    private double _remaining;
    private bool _isRunning;
    private bool _warningSent;

    public event Action TimeUp;

    public static TimerManager Instance { get; private set; }
    private void Awake()
    {
        _timeGame = 60 * _timeMinuts;
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    private void Start()
    {
        TimerRestart();
    }

    private void Update()
    {
        TimerRun();
    }

    private void TimerRun()
    {
        if (!_isRunning) return;

        double now = Time.realtimeSinceStartupAsDouble;
        double elapsed = now - _timeStart;
        _remaining = System.Math.Max(0, _timeGame - elapsed);


        if (_remaining <= 0)
        {
            TimerEnd();
            return;
        }

        if (!_warningSent && _remaining <= 5d)
        {
            _warningSent = true;
            GameAudio.GameAudioEvents.NotifyTimerWarning();
        }

        if (now >= _nextLogTome)
        {
            _nextLogTome = now+1;            
            return;
        }
    }

    private void TimerStop()
    {
        _isRunning = false;
    }
    private void TimerGo()
    {
        _isRunning = true;
    }

    private void TimerEnd()
    {
        TimerStop();
        TimeUp?.Invoke();
        Debug.Log("Время вышло!");
    }

    private void TimerRestart()
    {
        _remaining = _timeGame;
        _warningSent = false;
        _timeStart = Time.realtimeSinceStartupAsDouble;
        _nextLogTome = _timeStart;
        _isRunning = true;
    }

    public int GetTime()
    {
        return (int)System.Math.Ceiling(_remaining);
    }
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
