using JetBrains.Annotations;
using System;
using UnityEngine;

public class Timer : MonoBehaviour
{
    private double _timeGame = 13*60;
    private double _timeStart;
    private double _nextLogTome;
    private double _remaining;
    private bool _isRunning;

    public event Action _timeUp;

    public static Timer Instance;
    private void Awake()
    {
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

    private void TimerEnd()
    {
        TimerStop();
        _timeUp?.Invoke();
        Debug.Log("Время вышло!");
    }

    private void TimerRestart()
    {
        _timeStart = Time.realtimeSinceStartupAsDouble;
        _nextLogTome = _timeStart;
        _isRunning = true;
    }

    public int GetTime()
    {
        return (int)System.Math.Ceiling(_remaining);
    }
}
