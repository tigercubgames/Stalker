using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class Follower : MonoBehaviour
{
    private const float MinRotationThreshold = 0.01f;

    [SerializeField] private Target _target;
    [SerializeField] private GroundChecker _groundChecker;
    [SerializeField] private StepClimber _stepClimber;

    [SerializeField] private float _moveSpeed = 3f;
    [SerializeField] private float _rotationSpeed = 5f;
    [SerializeField] private float _stoppingDistance = 2f;

    private Rigidbody _rigidbody;
    private Transform _transform;
    private Vector3 _directionToTarget;
    private float _stoppingDistanceSquared;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _transform = transform;
        _stoppingDistanceSquared = _stoppingDistance * _stoppingDistance;
    }

    private void FixedUpdate()
    {
        if (_target == null)
            return;

        UpdateDirection();
        ChaseTarget();
    }

    private void Update()
    {
        if (_target == null)
            return;

        RotateTowardsTarget();
    }
    
    private void UpdateDirection()
    {
        _directionToTarget = _target.Position - _transform.position;
        _directionToTarget.y = 0f;
    }

    private void ChaseTarget()
    {
        if (_directionToTarget.sqrMagnitude <= _stoppingDistanceSquared)
        {
            Stop();
            return;
        }

        Vector3 direction = _directionToTarget.normalized;

        Move(direction);
        TryClimbStep(direction);
    }
    
    private void RotateTowardsTarget()
    {
        if (_directionToTarget.sqrMagnitude < MinRotationThreshold)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(_directionToTarget, Vector3.up);
        _transform.rotation = Quaternion.Slerp(_transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
    }

    private void Move(Vector3 direction)
    {
        _rigidbody.velocity = new Vector3(direction.x * _moveSpeed, _rigidbody.velocity.y, direction.z * _moveSpeed);
    }

    private void TryClimbStep(Vector3 direction)
    {
        if (_groundChecker.IsGrounded() == false)
            return;

        if (_stepClimber.CanClimbStep(direction))
        {
            _stepClimber.ApplyClimbForce(_rigidbody);
        }
    }
    
    private void Stop()
    {
        _rigidbody.velocity = Vector3.zero;
    }
}