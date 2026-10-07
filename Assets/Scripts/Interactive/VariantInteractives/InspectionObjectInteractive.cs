using UnityEngine;
using UnityEngine.InputSystem;

public class InspectionObjectInteractive : Interactive
{
    [SerializeField] private float _distanseForViewObject;
    private Vector3 _pointForViewObject;    
    private Vector3 _originalPosition;
    private Quaternion _originalRotation;
    private bool _isInspecting;
      
    public override void LaunchingInteractive()
    {
        if (_isInspecting || _pointForViewObject == null)
            return;

        if (Mouse.current == null ||
            !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        InputManagerTransformPlayer.Instance.Actions.PlayerTransform.Disable();
        HideInteractive();

        _pointForViewObject = Camera.main.transform.position + Camera.main.transform.forward * _distanseForViewObject;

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
        if (!_isInspecting || Mouse.current == null)
            return;

        CloseInteractive();
        RotationObject();

    }

    private void CloseInteractive()
    {      
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            transform.SetPositionAndRotation(
                _originalPosition,
                _originalRotation
            );

            _isInspecting = false;
            InputManagerTransformPlayer.Instance.Actions.PlayerTransform.Enable();
            ShowInteractive();
        }
    }

    private void RotationObject()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            float rotationX = mouseDelta.y * MouseManager.Instance.GetSensitivity();
            float rotationY = -mouseDelta.x * MouseManager.Instance.GetSensitivity();

            transform.Rotate(Vector3.up, rotationY, Space.World);
            transform.Rotate(Vector3.right, rotationX, Space.World);
        }
    }
}
