using System.Collections.Generic;
using UnityEngine;

public class InputManagerTransformPlayer : MonoBehaviour
{
    public static InputManagerTransformPlayer Instance { get; private set; }
    public InputPlayerAction Actions { get; private set; }

    private readonly HashSet<Object> _blockers = new();
    private UIWindowsManager _windows;
    private bool _initialized;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Actions = new InputPlayerAction();
    }

    private void Start()
    {
        if (Instance != this)
            return;

        _windows = UIWindowsManager.Instance;
        if (_windows != null)
            _windows.StateChanged += RefreshInput;

        _initialized = true;
        RefreshInput();
    }

    public void SetBlocked(Object owner, bool blocked)
    {
        if (blocked)
            _blockers.Add(owner);
        else
            _blockers.Remove(owner);

        RefreshInput();
    }

    private void RefreshInput()
    {
        if (Actions == null)
            return;

        bool canControl = _initialized && isActiveAndEnabled && _blockers.Count == 0 && (_windows == null || !_windows.IsAnyWindowOpen);
        var map = Actions.PlayerTransform;
        if (canControl == map.enabled)
            return;

        if (canControl)
            map.Enable();
        else
            map.Disable();
    }

    private void OnEnable()
    {
        if (Instance == this)
            RefreshInput();
    }

    private void OnDisable()
    {
        if (Instance == this && Actions != null)
            Actions.PlayerTransform.Disable();
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        if (_windows != null)
            _windows.StateChanged -= RefreshInput;

        Actions?.Dispose();
        Instance = null;
    }
}
