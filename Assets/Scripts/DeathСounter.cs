using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathСounter : MonoBehaviour
{
    private int _countDeath;
    private Timer _timer;
    public static DeathСounter Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        _countDeath = 0;
    }

    private void OnEnable()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded += OnSceneLoaded;
        BindTimer();
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BindTimer();
    }
    private void BindTimer()
    {
        UnbindTimer();

        _timer = Timer.Instance;

        if (_timer != null)
            _timer.TimeUp += GameEnd;
    }

    private void UnbindTimer()
    {
        // ReferenceEquals позволяет отписаться от C#-события, даже если Unity уже уничтожила объект таймера
        if (!ReferenceEquals(_timer, null))
            _timer.TimeUp -= GameEnd;

        _timer = null;
    }


    private void GameEnd()
    {
        _countDeath++;
        Debug.Log(_countDeath);
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        UnbindTimer();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
