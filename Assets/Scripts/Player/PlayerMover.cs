using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMover : MonoBehaviour
{
    private const float MinimalVerticalVelocity = -1f;

    [SerializeField] private InputReader _inputReader;

    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _jumpForce = 9f;
    [SerializeField] private float _gravityFactor = 2f;

    private CharacterController _characterController;
    private Vector3 _velocity;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        _inputReader.Jumped += OnJump;
    }

    private void OnDisable()
    {
        _inputReader.Jumped -= OnJump;
    }

    private void Update()
    {
        ApplyGravity();
        Move();
    }

    private void Move()
    {
        Vector3 direction = _inputReader.GetMoveDirection();
        Vector3 moveDirection = transform.TransformDirection(direction) * _moveSpeed;
        _characterController.Move((moveDirection + _velocity) * Time.deltaTime);
    }

    private void OnJump()
    {
        if (_characterController.isGrounded)
        {
            _velocity.y = _jumpForce;
        }
    }

    private void ApplyGravity()
    {
        if (_characterController.isGrounded && _velocity.y < 0f)
        {
            _velocity.y = MinimalVerticalVelocity;
        }
        else
        {
            _velocity.y += Physics.gravity.y * _gravityFactor * Time.deltaTime;
        }
    }
}