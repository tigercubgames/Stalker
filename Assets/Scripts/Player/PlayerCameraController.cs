using UnityEngine;

public class PlayerCameraController : MonoBehaviour
{
    private const float MaxLookAngle = 90f;
    private const float MinLookAngle = -90f;

    [SerializeField] private InputReader _inputReader;
    [SerializeField] private float _horizontalTurnSensitivity = 4f;
    [SerializeField] private float _verticalTurnSensitivity = 2f;
    
    private Transform _playerTransform;
    private Camera _camera;
    private float _cameraXAngle;

    private void Awake()
    {
        _playerTransform = transform;
        _camera = Camera.main;
    }

    private void Update()
    {
        RotateCamera();
    }

    private void RotateCamera()
    {
        Vector2 lookDelta = _inputReader.GetLookDelta();

        if (lookDelta.sqrMagnitude < 0.01f)
            return;

        float mouseX = lookDelta.x * _horizontalTurnSensitivity;
        float mouseY = lookDelta.y * _verticalTurnSensitivity;

        _playerTransform.Rotate(Vector3.up * mouseX);

        _cameraXAngle -= mouseY;
        _cameraXAngle = Mathf.Clamp(_cameraXAngle, MinLookAngle, MaxLookAngle);

        _camera.transform.localEulerAngles = Vector3.right * _cameraXAngle;
    }
}