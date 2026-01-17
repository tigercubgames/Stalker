using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private InputActions _inputActions;

    public event Action Jumped;

    private void Awake()
    {
        _inputActions = new InputActions();
    }

    private void OnEnable()
    {
        _inputActions.Enable();
        _inputActions.Player.Jump.performed += context => Jumped?.Invoke();
    }

    private void OnDisable()
    {
        _inputActions.Disable();
    }

    public Vector3 GetMoveDirection()
    {
        Vector2 input = _inputActions.Player.Move.ReadValue<Vector2>();
        return new Vector3(input.x, 0f, input.y);
    }

    public Vector2 GetLookDelta()
    {
        return _inputActions.Player.Look.ReadValue<Vector2>();
    }
}
