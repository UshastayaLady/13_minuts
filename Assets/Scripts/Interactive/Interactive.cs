using UnityEngine;

[RequireComponent(typeof(Outline))]
public abstract class Interactive : MonoBehaviour, IInteractive
{ 
    private Outline _outline;

    protected InputPlayerAction _inputMouse;

    public virtual MouseVariant CursorVariant => MouseVariant.Interactive;
    protected void Awake()
    {
        _inputMouse = new InputPlayerAction();
    }

    protected void Start()
    {
        SettingsOutline();
    }

    private void SettingsOutline()
    {
        _outline = GetComponent<Outline>();
        _outline.OutlineMode = OutLineManager.Instance.OutlineMode;
        _outline.OutlineColor = OutLineManager.Instance.ColorLine;
        _outline.OutlineWidth = OutLineManager.Instance.OutlineWidth;
        DisableLine();
    }
    protected void OnEnable()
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

    protected void OnDisable()
    {
        DisableLine();
        _inputMouse.Disable();
    }

    protected void OnDestroy()
    {
        _inputMouse.Dispose();
    }
}
