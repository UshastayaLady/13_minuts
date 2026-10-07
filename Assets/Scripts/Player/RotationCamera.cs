using UnityEngine;

public class RotationCamera : MonoBehaviour
{
    [Header("Ограничения наклона камеры")]
    [Tooltip("Предел взгляда вверх. Например: -80")]
    [SerializeField] private float _minAngleRotation;
    [Tooltip("Предел взгляда вниз. Например: 80")]
    [SerializeField] private float _maxAngleRotation;

    private InputPlayerAction _inputRotation;
    private float _inputDiraction;
    private float _angleRotation;

    private void Start()
    {
        _inputRotation = InputManagerTransformPlayer.Instance.Actions;
    }

    private void OnEnable()
    {        
        transform.localRotation = Quaternion.Euler(0, 0, 0);
    }

    void Update()
    {
        Rotation();
    }

    private void Rotation()
    {
        _inputDiraction = _inputRotation.PlayerTransform.RotationCamera.ReadValue<float>();

        var action = _inputRotation.PlayerTransform.RotationCamera;

        _angleRotation += _inputDiraction * MouseManager.Instance.GetSensitivity(action);

        _angleRotation = Mathf.Clamp(_angleRotation, _minAngleRotation, _maxAngleRotation);
        transform.localRotation = Quaternion.Euler(_angleRotation, 0, 0);
    }
}