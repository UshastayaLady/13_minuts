using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovePlayer : MonoBehaviour
{
    [SerializeField] private float _speed;
    private InputPlayerAction _inputMove;
    private Vector2 _inputDirection;
    private Vector3 _direction;
    private Rigidbody _rigidbody;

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
        _inputDirection = _inputMove.PlayerTransform.Move.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {        
        Move();        
    }

    private void Move()
    {
        _direction = new Vector3(_inputDirection.x, 0, _inputDirection.y).normalized;

        _rigidbody.MovePosition(_rigidbody.position + _direction * _speed * Time.fixedDeltaTime);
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
