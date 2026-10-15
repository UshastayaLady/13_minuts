using System;
using UnityEngine;

public class UIWindowsManager : MonoBehaviour
{
    [Header("Панель поверх остальных окон")]
    [SerializeField] private GameObject _escapePanel;

    private UIWindow _commonWindow;
    private UIWindow _modalWindow;

    public bool IsEscapeOpen =>
        _escapePanel != null && _escapePanel.activeSelf;

    public bool IsModalOpen => _modalWindow != null;

    // Следующий компонент будет по этому событию обновлять карты ввода
    public event Action StateChanged;

    private void Awake()
    {
        if (_escapePanel != null)
            _escapePanel.SetActive(false);
    }

    // Вызывается при нажатии кнопки конкретного окна
    public void HandleWindowInput(UIWindow window)
    {
        if (window == null || !window.IsConfigured || IsEscapeOpen)
            return;

        WindowInputRequest request = window.GetInputRequest();

        switch (request)
        {
            case WindowInputRequest.Open:
                TryOpen(window);
                break;

            case WindowInputRequest.Close:
                TryClose(window, WindowCloseReason.RepeatedInput);
                break;
        }
    }

    // Можно вызывать и из других скриптов
    public bool TryOpen(UIWindow window)
    {
        if (window == null || !window.IsConfigured)
            return false;

        if (IsEscapeOpen || IsModalOpen)
            return false;

        if (window.IsOpen)
            return false;

        if (window.Group == WindowGroup.Common)
            return OpenCommon(window);

        if (window.Group == WindowGroup.Modal)
            return OpenModal(window);

        return false;
    }

    private bool OpenCommon(UIWindow window)
    {
        UIWindow previous = _commonWindow;

        if (previous != null &&
            !previous.CanClose(WindowCloseReason.GroupReplacement))
        {
            return false;
        }

        // Сначала сохраняем новое состояние менеджера
        _commonWindow = window;

        previous?.Hide();
        window.Show();

        StateChanged?.Invoke();
        return true;
    }

    private bool OpenModal(UIWindow window)
    {
        UIWindow previous = _commonWindow;

        _commonWindow = null;
        _modalWindow = window;

        // Модальная группа имеет приоритет над обычной
        previous?.Hide();
        window.Show();

        StateChanged?.Invoke();
        return true;
    }

    private bool TryClose(
        UIWindow window,
        WindowCloseReason reason)
    {
        if (window == null)
            return false;

        bool isCommon = _commonWindow == window;
        bool isModal = _modalWindow == window;

        if (!isCommon && !isModal)
            return false;

        if (!window.CanClose(reason))
            return false;

        if (isCommon)
            _commonWindow = null;

        if (isModal)
            _modalWindow = null;

        window.Hide();

        StateChanged?.Invoke();
        return true;
    }

    // Вызывает система диалога, анимации и тп
    public bool Complete(UIWindow window)
    {
        return TryClose(
            window,
            WindowCloseReason.ExternalCompletion);
    }

    public void OpenEscape()
    {
        if (_escapePanel == null || IsEscapeOpen)
            return;

        _escapePanel.SetActive(true);

        StateChanged?.Invoke();
    }

    public void CloseEscape()
    {
        if (!IsEscapeOpen)
            return;

        _escapePanel.SetActive(false);

        StateChanged?.Invoke();
    }
}