using UnityEngine;

public class MouseManager : MonoBehaviour
{
    [Header("Чувствительность мышки")]
    [SerializeField] private float _sensitivity = 0.1f;

    public static MouseManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public float GetSensitivity()
    {
        return _sensitivity;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
