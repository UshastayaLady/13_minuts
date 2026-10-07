using UnityEngine;
using UnityEngine.InputSystem;

public class MouseManager : MonoBehaviour
{
    [Header("Чувствительность мышки")]
    [SerializeField] private float __mouseSensitivity = 0.1f;
    [SerializeField, Min(0f)] private float _mouseZoomSensitivity = 0.1f;

    [Header("Чувствительность геймпада")]
    [SerializeField, Min(0f)] private float _gamepadSensitivity = 120f;    
    [SerializeField, Min(0f)] private float _gamepadZoomSensitivity = 1f;

    [Header("Дистанция для взаимодействия")]
    [SerializeField] private float _checkDistance;

    private IInteractive _currentInteractive;
    
    public static MouseManager Instance { get; private set; }


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Cursor.lockState = CursorLockMode.Locked;        
    }

    private void OnEnable()
    {        
        transform.localRotation = Quaternion.Euler(0, 0, 0);
    }

    private void Update()
    {
        CheckObject();       
    }

    private void CheckObject()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        RaycastHit hit;

        IInteractive nextInteractive = null;

        if (Physics.Raycast(ray, out hit, _checkDistance))
        {
            hit.collider.gameObject.TryGetComponent<IInteractive>(out nextInteractive);
            if (nextInteractive is Behaviour behaviour && !behaviour.isActiveAndEnabled)
            {
                nextInteractive = null;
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
        }

        _currentInteractive?.ShowInteractive();
        _currentInteractive?.LaunchingInteractive();
    }

    private void HideCurrentInterative()
    {
        //Проверяем, что Unity-объект ещё не уничтожен
        if (_currentInteractive is UnityEngine.Object previous && previous != null)
        {
            _currentInteractive.HideInteractive();
        }

        _currentInteractive = null;
    }

    public float GetSensitivity(InputAction action)
    {
        if (action.activeControl?.device is Gamepad)
            return _gamepadSensitivity * Time.deltaTime;

        return __mouseSensitivity;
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
}
