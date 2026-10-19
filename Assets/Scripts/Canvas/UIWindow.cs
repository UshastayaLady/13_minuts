using UnityEngine;
using UnityEngine.Events;

public enum WindowGroup
{
    Common,
    Modal,
    Overlay
}

public class UIWindow : MonoBehaviour
{
    [Header("Панель")]
    [SerializeField] private GameObject _panel;

    [Header("Правила")]
    [SerializeField] private WindowBehaviour _behaviour;
    [SerializeField] private WindowGroup _group;

    [Header("События")]
    [SerializeField] private UnityEvent _onOpened;
    [SerializeField] private UnityEvent _onClosed;

    public WindowGroup Group => _group;

    public bool IsOpen => _panel != null && _panel.activeSelf;

    public bool IsConfigured =>
        _panel != null && _behaviour != null;

    private void Awake()
    {
        if (!IsConfigured)
        {
            Debug.LogError(
                "Для окна нужно назначить Panel и Behaviour.",
                this);

            return;
        }

        _panel.SetActive(false);
    }

    public WindowInputRequest GetInputRequest()
    {
        if (!IsConfigured)
            return WindowInputRequest.None;

        return _behaviour.GetInputRequest(IsOpen);
    }

    public bool CanClose(WindowCloseReason reason)
    {
        if (!IsConfigured)
            return false;

        return _behaviour.CanClose(reason);
    }

    internal void Show()
    {
        if (!IsConfigured || IsOpen)
            return;

        _panel.SetActive(true);
        _onOpened?.Invoke();
    }

    internal void Hide()
    {
        if (_panel == null || !IsOpen)
            return;

        _panel.SetActive(false);
        _onClosed?.Invoke();
    }
}