using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private GameManager _gameManager;

    [Header("Inputs")]
    [SerializeField]
    private PlayerInputs _inputs;

    [SerializeField]
    private Transform _player;

    [Header("Config")]
    [SerializeField]
    private float _sensitivity = 1;

    [SerializeField]
    private float _upAngleLimit = 40;

    [SerializeField]
    private float _downAngleLimit = 45;

    [SerializeField]
    private float _horizontalAngleLimit = 60;

    private float _verticalLookAngle;
    private float _horizontalLookAngle;

    void Awake()
    {
        _verticalLookAngle = transform.localRotation.x;
        _horizontalLookAngle = _player.rotation.y;
    }

    void Update()
    {
        if (_gameManager.State != GameState.Playing)
            return;

        ApplyCameraRotationMouse();
    }

    public void ApplyCameraRotationMouse()
    {
        _verticalLookAngle += -_inputs.LookInput.y * _sensitivity * Time.deltaTime;
        _verticalLookAngle = Mathf.Clamp(_verticalLookAngle, -_upAngleLimit, _downAngleLimit);

        _horizontalLookAngle += _inputs.LookInput.x * _sensitivity * Time.deltaTime;
        _horizontalLookAngle = Mathf.Clamp(
            _horizontalLookAngle,
            -_horizontalAngleLimit,
            _horizontalAngleLimit
        );

        transform.localRotation = Quaternion.Euler(_verticalLookAngle, 0, 0);
        _player.rotation = Quaternion.Euler(0, _horizontalLookAngle, 0);
    }

    public void SetSensitivity(float sensitivity)
    {
        if (sensitivity < 0 || sensitivity > 30)
            return;

        _sensitivity = sensitivity;
    }
}
