using UnityEngine;

public class RotationCamera : MonoBehaviour
{
    [Header("Ограничения наклона камеры")]
    [Tooltip("Предел взгляда вверх. Например: -80")]
    [SerializeField] private float _minAngleRotation;
    [Tooltip("Предел взгляда вниз. Например: 80")]
    [SerializeField] private float _maxAngleRotation;
    [Header("Чувствительность")]
    [SerializeField] private float _sensitivity = 0.1f;

    private InputPlayerAction _inputRotation;
    private float _inputDiraction;
    private float _angleRotation;

    void Awake()
    {
        _inputRotation = new InputPlayerAction();       
    }

    private void OnEnable()
    {
        _inputRotation.Enable();
        transform.localRotation = Quaternion.Euler(0, 0, 0);
    }

    void Update()
    {
        Rotation();
    }

    private void Rotation()
    {
        _inputDiraction = _inputRotation.PlayerTransform.RotationCamera.ReadValue<float>();
        _angleRotation += _inputDiraction * _sensitivity;

        _angleRotation = Mathf.Clamp(_angleRotation, _minAngleRotation, _maxAngleRotation);
        transform.localRotation = Quaternion.Euler(_angleRotation, 0, 0);
    }

    private void OnDisable()
    {
        _inputRotation.Disable();
    }
    private void OnDestroy()
    {
        _inputRotation.Dispose();
    }
}