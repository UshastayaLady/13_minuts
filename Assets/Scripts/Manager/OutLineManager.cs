using UnityEngine;

public class OutLineManager : MonoBehaviour
{
    [Header("Настройки обводки")]

    [SerializeField] private Color _colorLine;
    [SerializeField] private float _outlineWidth;

    private Outline.Mode _outlineMode = Outline.Mode.OutlineVisible;

    public Color ColorLine => _colorLine;
    public float OutlineWidth => _outlineWidth;
    public Outline.Mode OutlineMode => _outlineMode;

    public static OutLineManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
