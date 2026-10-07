using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.EventSystems.StandaloneInputModule;

public class InspectionObjectInteractive : Interactive
{
    [Header("Дистанция для просмотра объекта")]
    [SerializeField] private float _distanseForViewObject;
    [SerializeField] private float _minDistanseForZoom;
    [SerializeField] private float _maxDistanseForZoom;

    private Vector3 _pointForViewObject;    
    private Vector3 _originalPosition;
    private Quaternion _originalRotation;
    private float _currentInspectDistance;
    private bool _isInspecting;
      
    protected override void StartInteractive()
    {
        if (_isInspecting)
            return;

        InputManagerTransformPlayer.Instance.Actions.PlayerTransform.Disable();
        HideInteractive();

        _pointForViewObject = Camera.main.transform.position + Camera.main.transform.forward * _distanseForViewObject;

        _currentInspectDistance = Mathf.Clamp(_distanseForViewObject, _minDistanseForZoom, _maxDistanseForZoom);

        _originalPosition = transform.position;
        _originalRotation = transform.rotation;

        _isInspecting = true;
        transform.position = _pointForViewObject;
        Debug.Log("Я осматриваю объект");
                
    }
    public override void ShowInteractive()
    {
        if (_isInspecting)
            return;

        base.ShowInteractive();
    }

    private void Update()
    {
        if (!_isInspecting)
            return;

        CloseInteractive();

        if (_isInspecting)
        {
            RotationObject();
            ZoomObject();
        }

    }

    private void CloseInteractive()
    {      
        if (_inputMouse.PlayerInteractive.CancelInspect.WasPressedThisFrame())
        {
            transform.SetPositionAndRotation(
                _originalPosition,
                _originalRotation
            );

            _isInspecting = false;
            InputManagerTransformPlayer.Instance.Actions.PlayerTransform.Enable();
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
}
