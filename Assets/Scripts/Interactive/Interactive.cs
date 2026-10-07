using UnityEngine;

[RequireComponent(typeof(Outline))]
public abstract class Interactive : MonoBehaviour, IInteractive
{
    [Header("Настройки обводки")]    
    [SerializeField] private Color _colorLine = Color.violet;    
    [SerializeField] private float _outlineWidth = 10;

    private Outline.Mode _outlineMode = Outline.Mode.OutlineVisible;
    private Outline _outline;

    protected InputPlayerAction _inputMouse;

    private void Awake()
    {
        _inputMouse = new InputPlayerAction();
        SettingsOutline();
    }

    private void SettingsOutline()
    {
        _outline = GetComponent<Outline>();
        _outline.OutlineMode = _outlineMode;
        _outline.OutlineColor = _colorLine;
        _outline.OutlineWidth = _outlineWidth;
        DisableLine();
    }
    private void OnEnable()
    {
        _inputMouse.Enable();
    }

    protected void EnableLine()
    {
        _outline.enabled = true;
    }
    protected void DisableLine()
    {
        _outline.enabled = false;
    }

    public void LaunchingInteractive()
    {
        if (_inputMouse.PlayerInteractive.Inspect.WasPressedThisFrame())
        {
            StartInteractive();
        }
    }

    protected abstract void StartInteractive();

    public virtual void ShowInteractive()
    {
        EnableLine();
    }
    public void HideInteractive()
    {
        DisableLine();
    }

    private void OnDisable()
    {
        DisableLine();
        _inputMouse.Disable();
    }

    private void OnDestroy()
    {
        _inputMouse.Dispose();
    }
}
