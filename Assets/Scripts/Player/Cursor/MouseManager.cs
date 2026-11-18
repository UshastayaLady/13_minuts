using UnityEngine;
using UnityEngine.InputSystem;

public enum MouseVariant
{ 
    Dialogie,
    Interactive,
    TakeObject
}

[RequireComponent(typeof(MouseView))]
public class MouseManager : MonoBehaviour
{
    [Header("Чувствительность мышки")]
    [SerializeField] private float _mouseSensitivity = 0.1f;
    [SerializeField, Min(0f)] private float _mouseZoomSensitivity = 0.1f;
    
    [Header("Чувствительность геймпада")]
    [SerializeField, Min(0f)] private float _gamepadSensitivity = 120f;
    [SerializeField, Min(0f)] private float _gamepadZoomSensitivity = 1f;

    [Header("Дистанция для взаимодействия")]
    [SerializeField] private float _checkDistance;

    [SerializeField] private UIWindowsManager _windowsManager;
    [SerializeField] private HintView _hintView;

    private const string SensitivitySaveKey = "Settings.MouseSensitivity";

    private MouseView _mouseView;
    private IInteractive _currentInteractive;
    private bool _isFreeCursor;
    private bool _restorePlayerMovement;
    private bool _interactiveNeedsCursor;

    private Camera _inspectionCamera;
    private Transform _inspectionRoot;
    private bool _isInspecting;

    public static MouseManager Instance { get; private set; }
    public float MouseSensitivity => _mouseSensitivity;
        
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        _mouseSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(SensitivitySaveKey, _mouseSensitivity), 0.01f, 0.5f);

        Cursor.lockState = CursorLockMode.Locked;

        _mouseView = GetComponent<MouseView>();
    }

    private void Start()
    {
        if (_mouseView == null)
        {
            Debug.LogError("В MouseManager не назначен MouseView.", this);
            return;
        }

        _mouseView.SetFreeCursor(false);
        UpdateCursorMode();
    }

    private void OnEnable()
    {        
        transform.localRotation = Quaternion.Euler(0, 0, 0);
    }

    private void Update()
    {
        UpdateCursorMode();

        if (_windowsManager != null &&
            _windowsManager.IsAnyWindowOpen)
        {
            HideCurrentInterative();
            return;
        }

        CheckObject();
    }

    private void CheckObject()
    {
        Camera rayCamera = _isInspecting ? _inspectionCamera : Camera.main;

        if (rayCamera == null || Mouse.current == null || (_isInspecting && _inspectionRoot == null))
        {
            WorkWithInteractive(null);
            return;
        }

        Ray ray = rayCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        float distance = _isInspecting ? rayCamera.farClipPlane : _checkDistance;
        IInteractive nextInteractive = null;

        if (Physics.Raycast(ray, out RaycastHit hit, distance))
        {
            Transform hitTransform = hit.collider.transform;
            bool allowed = !_isInspecting || hitTransform == _inspectionRoot || hitTransform.IsChildOf(_inspectionRoot);

            if (allowed)
            {
                Transform current = hitTransform;

                while (current != null)
                {
                    if (current.TryGetComponent<IInteractive>(out var interactive) && interactive is Behaviour behaviour && behaviour.isActiveAndEnabled)
                    {
                        nextInteractive = interactive;
                        break;
                    }

                    if (_isInspecting && current == _inspectionRoot)
                        break;

                    current = current.parent;
                }
            }
        }

        WorkWithInteractive(nextInteractive);
    }

    private void WorkWithInteractive(IInteractive nextInteractive)
    {
        if (_currentInteractive != nextInteractive)
        {
            HideCurrentInterative();
            _currentInteractive = nextInteractive;

            if (_mouseView != null && _currentInteractive != null)
            {
                _mouseView.ChangeViewCursor(_currentInteractive.CursorVariant);
            }
        }

        if (_hintView != null)
        {
            ObjectHint hint = null;

            if (_currentInteractive is Behaviour target &&
                target != null &&
                target.isActiveAndEnabled)
            {
                hint = target.GetComponentInParent<ObjectHint>();
            }

            _hintView.Show(hint != null && hint.isActiveAndEnabled ? hint.Icon : null);
        }

        _currentInteractive?.ShowInteractive();
        _currentInteractive?.LaunchingInteractive();
    }

    private void HideCurrentInterative()
    {
        if (_hintView != null)
            _hintView.Hide();

        //Проверяем, что Unity-объект ещё не уничтожен
        if (_currentInteractive is UnityEngine.Object previous && previous != null)
        {
            _currentInteractive.HideInteractive();
        }

        _currentInteractive = null;

        if (_mouseView != null)
            _mouseView.ChangeViewCursorOnUsual();
    }

    public float GetSensitivity(InputAction action)
    {
        if (action.activeControl?.device is Gamepad)
            return _gamepadSensitivity * Time.deltaTime;

        return _mouseSensitivity;
    }
    public float GetZoomSensitivity(InputAction action)
    {
        if (action.activeControl?.device is Gamepad)
            return _gamepadZoomSensitivity * Time.deltaTime;

        return _mouseZoomSensitivity;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void ApplyFreeCursor(bool isFree)
    {
        if (_isFreeCursor == isFree)
            return;

        var inputManager = InputManagerTransformPlayer.Instance;

        if (inputManager == null || _mouseView == null)
            return;

        var playerMap = inputManager.Actions.PlayerTransform;

        if (isFree)
        {
            _restorePlayerMovement = playerMap.enabled;
            playerMap.Disable();
        }
        else if (_restorePlayerMovement)
        {
            playerMap.Enable();
            _restorePlayerMovement = false;
        }

        _isFreeCursor = isFree;
        _mouseView.SetFreeCursor(isFree);
    }
    public void SetFreeCursor(bool isFree)
    {
        _interactiveNeedsCursor = isFree;
        UpdateCursorMode();
    }
    public void SetMouseSensitivity(float sensitivity)
    {
        _mouseSensitivity = Mathf.Clamp(sensitivity, 0.01f, 0.5f);

        PlayerPrefs.SetFloat(SensitivitySaveKey, _mouseSensitivity);
    }

    public void BeginInspection(Camera inspectionCamera, Transform inspectionRoot)
    {
        HideCurrentInterative();

        _inspectionCamera = inspectionCamera;
        _inspectionRoot = inspectionRoot;
        _isInspecting = true;

        SetFreeCursor(true);
    }

    public void EndInspection(Transform inspectionRoot)
    {
        // Закрыть режим может только предмет, который сейчас осматриваем
        if (!_isInspecting || _inspectionRoot != inspectionRoot)
            return;

        HideCurrentInterative();

        _isInspecting = false;
        _inspectionCamera = null;
        _inspectionRoot = null;

        SetFreeCursor(false);
    }

    private void UpdateCursorMode()
    {
        bool uiNeedsCursor =
            _windowsManager != null &&
            _windowsManager.IsAnyWindowOpen;

        ApplyFreeCursor(_interactiveNeedsCursor || uiNeedsCursor);
    }
}
