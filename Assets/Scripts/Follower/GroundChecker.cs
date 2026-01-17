using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    [SerializeField] private Transform _feetPosition;
    [SerializeField] private float _checkRadius = 0.2f;
    [SerializeField] private LayerMask _groundLayer;

    public bool IsGrounded()
    {
        Collider[] colliders = Physics.OverlapSphere(_feetPosition.position, _checkRadius, _groundLayer);

        return colliders.Length > 0;
    }
    
    private void OnDrawGizmos()
    {
        if (_feetPosition == null)
            return;

        Gizmos.color = IsGrounded() ? Color.green : Color.red;
        Gizmos.DrawWireSphere(_feetPosition.position, _checkRadius);
    }
}
