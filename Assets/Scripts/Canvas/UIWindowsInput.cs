using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIWindowsInput : MonoBehaviour
{
    [Serializable]
    private class WindowBinding
    {
        [SerializeField] private InputActionReference _action;
        [SerializeField] private UIWindow _window;

        public InputActionReference Action => _action;
        public UIWindow Window => _window;
    }

    private class RuntimeBinding
    {
        public InputAction Action;
        public Action<InputAction.CallbackContext> Handler;
    }

    [Header("Менеджер")]
    [SerializeField] private UIWindowsManager _windowsManager;

    [Header("Кнопки окон")]
    [SerializeField] private WindowBinding[] _bindings;

    private readonly List<RuntimeBinding> _runtimeBindings =
        new List<RuntimeBinding>();

    private InputPlayerAction _actions;
    private bool _initialized;
    private bool _subscribed;

    private void Start()
    {
        if (_windowsManager == null ||
            InputManagerTransformPlayer.Instance == null)
        {
            Debug.LogError(
                "Не назначен менеджер окон или отсутствует менеджер ввода.",
                this);

            enabled = false;
            return;
        }

        _actions = InputManagerTransformPlayer.Instance.Actions;

        CreateRuntimeBindings();

        _initialized = true;

        Subscribe();
    }

    private void OnEnable()
    {
        // При первом включении инициализация произойдёт в Start
        if (_initialized)
            Subscribe();
    }

    private void CreateRuntimeBindings()
    {
        if (_bindings == null)
            return;

        var usedActions = new HashSet<Guid>();

        foreach (WindowBinding binding in _bindings)
        {
            if (binding == null ||
                binding.Action == null ||
                binding.Action.action == null ||
                binding.Window == null ||
                !binding.Window.IsConfigured)
            {
                Debug.LogWarning(
                    "Пропущена некорректная привязка окна.",
                    this);

                continue;
            }

            InputAction action = _actions.asset.FindAction(
                binding.Action.action.id.ToString());

            if (action == null)
            {
                Debug.LogWarning(
                    "Действие не найдено в экземпляре InputPlayerAction.",
                    this);

                continue;
            }

            InputActionMap expectedMap =
                binding.Window.Group == WindowGroup.Common
                    ? _actions.WindowsCommon.Get()
                    : _actions.WindowsModal.Get();

            if (action.actionMap != expectedMap)
            {
                Debug.LogWarning(
                    $"Действие {action.name} находится не в карте группы окна.",
                    this);

                continue;
            }

            if (!usedActions.Add(action.id))
            {
                Debug.LogWarning(
                    $"Действие {action.name} уже назначено другому окну.",
                    this);

                continue;
            }

            UIWindow window = binding.Window;

            _runtimeBindings.Add(new RuntimeBinding
            {
                Action = action,
                Handler = context =>
                    _windowsManager.HandleWindowInput(window)
            });
        }
    }

    private void Subscribe()
    {
        if (_subscribed)
            return;

        _subscribed = true;

        foreach (RuntimeBinding binding in _runtimeBindings)
            binding.Action.performed += binding.Handler;

        _actions.EscapeMap.Escape.performed += OnEscapePerformed;

        _windowsManager.StateChanged += UpdateActionMaps;

        UpdateActionMaps();
    }

    private void OnEscapePerformed(
        InputAction.CallbackContext context)
    {
        _windowsManager.OpenEscape();
    }

    private void UpdateActionMaps()
    {
        bool canOpenWindows =
            !_windowsManager.IsEscapeOpen &&
            !_windowsManager.IsModalOpen;

        if (canOpenWindows)
        {
            _actions.WindowsCommon.Enable();
            _actions.WindowsModal.Enable();
        }
        else
        {
            _actions.WindowsCommon.Disable();
            _actions.WindowsModal.Disable();
        }

        _actions.EscapeMap.Enable();
    }

    private void OnDisable()
    {
        if (!_subscribed)
            return;

        _subscribed = false;

        foreach (RuntimeBinding binding in _runtimeBindings)
            binding.Action.performed -= binding.Handler;

        _actions.EscapeMap.Escape.performed -= OnEscapePerformed;

        if (_windowsManager != null)
            _windowsManager.StateChanged -= UpdateActionMaps;

        _actions.WindowsCommon.Disable();
        _actions.WindowsModal.Disable();
        _actions.EscapeMap.Disable();
    }
}