using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class TransformPlayer : MonoBehaviour
{
    [Header("Скорость")]
    [SerializeField] private float _speed;
    [SerializeField] private float _startRotate;

    private Rigidbody _rigidbody;
    private InputPlayerAction _inputMove;
    private Vector2 _directionMove;
    private Vector3 _direction;
    private float _directionRotation;
    private float _angleRotation;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        // Rotation is controlled by input, never by physics (including while input is blocked).
        _rigidbody.constraints |= RigidbodyConstraints.FreezeRotation;

        Vector3 angles = transform.localEulerAngles;
        angles.y = _startRotate;
        transform.localEulerAngles = angles;

        _angleRotation = _startRotate;

    }

    private void Start()
    {
        _inputMove = InputManagerTransformPlayer.Instance.Actions;
    }
    private void Update()
    {
        if (_inputMove == null || !_inputMove.PlayerTransform.enabled)
        {
            _directionMove = Vector2.zero;
            _directionRotation = 0f;
            return;
        }

        TakeInputData();
        Rotation();
    }

    void FixedUpdate()
    {
        if (_inputMove == null || !_inputMove.PlayerTransform.enabled)
            return;

        Move();
    }

    private void TakeInputData()
    {
        _directionMove = _inputMove.PlayerTransform.Move.ReadValue<Vector2>();
        _directionRotation = _inputMove.PlayerTransform.RotationCapsul.ReadValue<float>();
    }

    private void Move()
    {
        _direction = (transform.right * _directionMove.x + transform.forward * _directionMove.y).normalized;
        _rigidbody.MovePosition(_rigidbody.position + _direction * _speed * Time.fixedDeltaTime);
    }

    private void Rotation()
    {
        var action = _inputMove.PlayerTransform.RotationCapsul;
        _angleRotation += _directionRotation * MouseManager.Instance.GetSensitivity(action);
        transform.localRotation = Quaternion.Euler(0, _angleRotation, 0);

    }

}
