using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class TransformPlayer : MonoBehaviour
{
    [Header("Скорость")]
    [SerializeField] private float _speed;

    private Rigidbody _rigidbody;
    private InputPlayerAction _inputMove;
    private Vector2 _directionMove;
    private Vector3 _direction;
    private float _directionRotation;
    private float _angleRotation;

    void Awake()
    {
        _inputMove = new InputPlayerAction();
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.constraints = RigidbodyConstraints.FreezeRotationX| RigidbodyConstraints.FreezeRotationZ;
    }
    private void OnEnable()
    {        
        _inputMove.Enable();
    }
    private void Update()
    {
        TakeInputData();
        Rotation();        
    }

    void FixedUpdate()
    {        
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
        _angleRotation += _directionRotation * MouseManager.Instance.GetSensitivity();
        transform.localRotation = Quaternion.Euler(0, _angleRotation, 0);

    }

    private void OnDisable()
    {
        _inputMove.Disable();
    }
    private void OnDestroy()
    {
        _inputMove.Dispose();
    }

    
    
}
