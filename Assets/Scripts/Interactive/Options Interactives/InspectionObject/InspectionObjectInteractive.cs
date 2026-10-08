using UnityEngine;

public class InspectionObjectInteractive : MonoBehaviour
{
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
        _inputMouse.PlayerInteractive.Enable();
        InputManagerTransformPlayer.Instance.Actions.PlayerTransform.Disable();

        _pointForViewObject = Camera.main.transform.position + Camera.main.transform.forward * _distanseForViewObject;

        _currentInspectDistance = Mathf.Clamp(_distanseForViewObject, _minDistanseForZoom, _maxDistanseForZoom);

        _originalPosition = transform.position;
        _originalRotation = transform.rotation;

        //_isInspecting = true;
        transform.position = _pointForViewObject;
        Debug.Log("Я осматриваю объект");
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

            InputManagerTransformPlayer.Instance.Actions.PlayerTransform.Enable();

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
        if (_inputMouse.PlayerInteractive.Inspect.inProgress)
        {
            var action = _inputMouse.PlayerInteractive.ZoomInspect;
            float input = action.ReadValue<float>();

            _currentInspectDistance = Mathf.Clamp(_currentInspectDistance - input * MouseManager.Instance.GetZoomSensitivity(action), _minDistanseForZoom, _maxDistanseForZoom);

            transform.position = Camera.main.transform.position + Camera.main.transform.forward * _currentInspectDistance;
        }
    }
    private void OnDisable()
    {
        _inputMouse.PlayerInteractive.Disable();
    }

    private void OnDestroy()
    {
        _inputMouse.Dispose();
    }
}
