using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField]
    private PlayerInputs _inputs;

    [SerializeField]
    private Transform _player;

    [Header("Config")]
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
        if (Services.Instance.GameManager.State != GameState.Playing)
            return;

        ApplyCameraRotationMouse();
    }

    public void ApplyCameraRotationMouse()
    {
        float sensitivity = Services.Instance.Settings.Sensitivity;

        _verticalLookAngle += -_inputs.LookInput.y * sensitivity * Time.deltaTime;
        _verticalLookAngle = Mathf.Clamp(_verticalLookAngle, -_upAngleLimit, _downAngleLimit);

        _horizontalLookAngle += _inputs.LookInput.x * sensitivity * Time.deltaTime;
        _horizontalLookAngle = Mathf.Clamp(
            _horizontalLookAngle,
            -_horizontalAngleLimit,
            _horizontalAngleLimit
        );

        transform.localRotation = Quaternion.Euler(_verticalLookAngle, 0, 0);
        _player.rotation = Quaternion.Euler(0, _horizontalLookAngle, 0);
    }
}
