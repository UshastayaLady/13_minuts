using UnityEngine;
using UnityEngine.InputSystem;

public class UIWindowsController : MonoBehaviour
{
    [SerializeField] private InputActionReference _action;
    [SerializeField] private GameObject _window;

    private InputAction _resolvedAction;

    private void Start()
    {
        if (_action == null || _action.action == null || _window == null)
        {
            Debug.LogWarning("Назначь Action и Window.", this);
            enabled = false;
            return;
        }

        // Получаем действие из общего экземпляра ввода игрока.
        var inputManager = InputManagerTransformPlayer.Instance;

        if (inputManager == null)
        {
            Debug.LogWarning("Не найден InputManagerTransformPlayer.", this);
            enabled = false;
            return;
        }

        _resolvedAction = inputManager.Actions.asset.FindAction(
            _action.action.id.ToString()
        );

        if (_resolvedAction == null)
        {
            Debug.LogWarning("Action не найден в InputPlayerAction.", this);
            enabled = false;
            return;
        }

        _resolvedAction.performed += ToggleWindow;
    }

    private void OnEnable()
    {
        // При первом включении действие ещё не найдено.
        if (_resolvedAction != null)
            _resolvedAction.performed += ToggleWindow;
    }

    private void OnDisable()
    {
        if (_resolvedAction != null)
            _resolvedAction.performed -= ToggleWindow;
    }

    private void ToggleWindow(InputAction.CallbackContext context)
    {
        _window.SetActive(!_window.activeSelf);
    }
}
