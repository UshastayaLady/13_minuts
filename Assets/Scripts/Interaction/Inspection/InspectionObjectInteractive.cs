using UnityEngine;

public class InspectionObjectInteractive : MonoBehaviour
{
    [Header("Камера для просмотра объекта")]
    [SerializeField] private Camera _inspectionCamera;

    [Header("Интерфейс осмотра")]
    [SerializeField] private GameObject _inspectionUI;

    [Header("Дистанция для просмотра объекта")]
    [SerializeField] private float _distanseForViewObject;
    [SerializeField] private float _minDistanseForZoom;
    [SerializeField] private float _maxDistanseForZoom;

    //[Header("Oбъекта для просмотра")]
    private StartInspectionObjectInteractive _gameWorldObject;
    private InputPlayerAction _inputMouse;
    private Vector3 _pointForViewObject;
    private Vector3 _originalPosition;
    private Quaternion _originalRotation;
    private float _currentInspectDistance;
    //private bool _isInspecting;

    private void Awake()
    {
        _inputMouse = new InputPlayerAction();
    }

    private void Start()
    {
        _gameWorldObject = transform.parent.GetComponentInChildren<StartInspectionObjectInteractive>(true);
        if (_gameWorldObject == null)
            Debug.Log($"Ошибка! На объекте {this.gameObject.name} нет ссылки. У родителя должны быть два объекта: для мира и для осмотра с двумя разными скриптами");
    }

    private void OnEnable()
    {
        if (_inspectionCamera == null)
        {
            Debug.LogError("Не назначена камера осмотра!", this);
            return;
        }

        _inputMouse.PlayerInteractive.Enable();
                
        _originalPosition = transform.position;
        _originalRotation = transform.rotation;
                
        _currentInspectDistance = Mathf.Clamp(_distanseForViewObject, _minDistanseForZoom, _maxDistanseForZoom);

        Transform cameraTransform = _inspectionCamera.transform;

        transform.position = cameraTransform.position + cameraTransform.forward * _currentInspectDistance;

        MouseManager.Instance.BeginInspection(_inspectionCamera, transform);

        if (_inspectionUI != null)
            _inspectionUI.SetActive(true);
    }

    private void Update()
    {
        //if (!_isInspecting)
        //    return;

        CloseInteractive();

        //if (_isInspecting)
        //{
            RotationObject();
            ZoomObject();
        //}

    }

    private void CloseInteractive()
    {
        if (_inputMouse.PlayerInteractive.CancelInspect.WasPressedThisFrame())
        {
            transform.SetPositionAndRotation(_originalPosition, _originalRotation);

            //_isInspecting = false;

            _gameWorldObject.gameObject.SetActive(true);
            this.gameObject.SetActive(false);
        }
    }

    private void RotationObject()
    {
        if (_inputMouse.PlayerInteractive.Inspect.inProgress)
        {
            var action = _inputMouse.PlayerInteractive.RotateInspect;
            Vector2 input = action.ReadValue<Vector2>();

            float rotationX = input.y * MouseManager.Instance.GetSensitivity(action);
            float rotationY = -input.x * MouseManager.Instance.GetSensitivity(action);

            transform.Rotate(Vector3.up, rotationY, Space.World);
            transform.Rotate(Vector3.right, rotationX, Space.World);
        }
    }

    private void ZoomObject()
    {
        if (_inspectionCamera == null)
            return;

        var action = _inputMouse.PlayerInteractive.ZoomInspect;
        float input = action.ReadValue<float>();

        _currentInspectDistance = Mathf.Clamp(_currentInspectDistance + input * MouseManager.Instance.GetZoomSensitivity(action), _minDistanseForZoom, _maxDistanseForZoom);

        Transform cameraTransform = _inspectionCamera.transform;

        transform.position = cameraTransform.position + cameraTransform.forward * _currentInspectDistance;
    }
    private void OnDisable()
    {
        if (MouseManager.Instance != null)
            MouseManager.Instance.EndInspection(transform);

        if (_inspectionUI != null)
            _inspectionUI.SetActive(false);

        _inputMouse.PlayerInteractive.Disable();
    }

    private void OnDestroy()
    {
        _inputMouse.Dispose();
    }
}
