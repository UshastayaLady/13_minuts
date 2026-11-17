using System;
using UnityEngine;

[RequireComponent (typeof(UIWindowsInput))]
public class UIWindowsManager : MonoBehaviour
{
    private UIWindow _commonWindow;
    private UIWindow _modalWindow;
    private UIWindow _overlayWindow;

    private bool _isTransitioning;

    public static UIWindowsManager Instance { get; private set; }

    public bool IsModalOpen => _modalWindow != null;
    public bool IsOverlayOpen => _overlayWindow != null;

    public event Action StateChanged;

    public bool IsAnyWindowOpen =>
    _commonWindow != null ||
    _modalWindow != null ||
    _overlayWindow != null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void HandleWindowInput(UIWindow window)
    {
        if (_isTransitioning ||
            window == null ||
            !window.IsConfigured)
        {
            return;
        }

        // ѕод верхним окном остальные кнопки окон не работают.
        // —амо верхнее окно может обработать свою кнопку.
        if (IsOverlayOpen && window != _overlayWindow)
            return;

        if (IsModalOpen &&
            window.Group != WindowGroup.Overlay &&
            window != _modalWindow)
        {
            return;
        }

        WindowInputRequest request = window.GetInputRequest();

        switch (request)
        {
            case WindowInputRequest.Open:
                TryOpen(window);
                break;

            case WindowInputRequest.Close:
                TryClose(
                    window,
                    WindowCloseReason.RepeatedInput);
                break;
        }
    }

    public bool TryOpen(UIWindow window)
    {
        if (_isTransitioning ||
            window == null ||
            !window.IsConfigured ||
            window.IsOpen)
        {
            return false;
        }

        // ≈сли верхнее окно уже открыто,
        // новое окно открыть нельз€ даже через код.
        if (IsOverlayOpen)
            return false;

        // ¬ерхнее окно разрешено открывать поверх модального.
        if (window.Group == WindowGroup.Overlay)
        {
            RunTransition(() =>
            {
                _overlayWindow = window;
                window.Show();
            });

            return true;
        }

        if (IsModalOpen)
            return false;

        switch (window.Group)
        {
            case WindowGroup.Common:
                return OpenCommon(window);

            case WindowGroup.Modal:
                return OpenModal(window);

            default:
                return false;
        }
    }

    private bool OpenCommon(UIWindow window)
    {
        UIWindow previous = _commonWindow;

        if (previous != null &&
            !previous.CanClose(
                WindowCloseReason.GroupReplacement))
        {
            return false;
        }

        RunTransition(() =>
        {
            _commonWindow = window;

            if (previous != null)
                previous.Hide();

            window.Show();
        });

        return true;
    }

    private bool OpenModal(UIWindow window)
    {
        UIWindow previous = _commonWindow;

        RunTransition(() =>
        {
            _commonWindow = null;
            _modalWindow = window;

            // ћодальное окно по правилам системы
            // принудительно закрывает обычное.
            if (previous != null)
                previous.Hide();

            window.Show();
        });

        return true;
    }

    private bool TryClose(
        UIWindow window,
        WindowCloseReason reason)
    {
        if (_isTransitioning || window == null)
            return false;

        bool isCommon = _commonWindow == window;
        bool isModal = _modalWindow == window;
        bool isOverlay = _overlayWindow == window;

        if (!isCommon && !isModal && !isOverlay)
            return false;

        if (!window.CanClose(reason))
            return false;

        RunTransition(() =>
        {
            if (isCommon)
                _commonWindow = null;

            if (isModal)
                _modalWindow = null;

            if (isOverlay)
                _overlayWindow = null;

            window.Hide();
        });

        return true;
    }

    public bool Complete(UIWindow window)
    {
        return TryClose(
            window,
            WindowCloseReason.ExternalCompletion);
    }

    private void RunTransition(Action transition)
    {
        _isTransitioning = true;

        try
        {
            transition();
        }
        finally
        {
            _isTransitioning = false;

            StateChanged?.Invoke();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}