using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StepClimber : MonoBehaviour
{
    [SerializeField] private float _maxStepHeight = 0.3f;
    [SerializeField] private float _stepCheckDistance = 0.5f;
    [SerializeField] private LayerMask _groundLayer;

    [SerializeField] private float _climbForce = 5f;

    private CapsuleCollider _capsuleCollider;
    private Transform _transform;

    private void Awake()
    {
        _capsuleCollider = GetComponent<CapsuleCollider>();
        _transform = transform;
    }

    public bool CanClimbStep(Vector3 direction)
    {
        Vector3 lowerRayOrigin = new Vector3(_transform.position.x, _capsuleCollider.bounds.min.y, _transform.position.z);

        Vector3 upperRayOrigin = new Vector3(_transform.position.x, _capsuleCollider.bounds.min.y + _maxStepHeight, _transform.position.z);

        bool hasObstacleAtBottom = Physics.Raycast(lowerRayOrigin, direction, _stepCheckDistance, _groundLayer);

        if (hasObstacleAtBottom == false)
            return false;

        bool hasFreeSpaceAtTop = Physics.Raycast(upperRayOrigin, direction, _stepCheckDistance, _groundLayer) == false;

        return hasFreeSpaceAtTop;
    }

    public void ApplyClimbForce(Rigidbody rigidbody)
    {
        if (rigidbody.velocity.y < _climbForce)
        {
            rigidbody.velocity = new Vector3(rigidbody.velocity.x, _climbForce, rigidbody.velocity.z);
        }
    }
}