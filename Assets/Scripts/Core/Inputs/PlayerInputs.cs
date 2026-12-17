using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    public event Action<int> OnPositionSwitch;
    public event Action OnShoot;
    public event Action OnPause;

    private GameInputs _inputs;
    public Vector2 LookInput { get; private set; }

    void Awake()
    {
        _inputs = new GameInputs();
        _inputs.Player.Enable();
        Services.Instance.GameManager.RegisterInput(this);
    }

    void OnEnable()
    {
        _inputs.Player.Enable();

        _inputs.Player.Look.performed += Look;
        _inputs.Player.Look.canceled += Look;
        _inputs.Player.Move.performed += PositionSwitch;
        _inputs.Player.Attack.performed += Shoot;
        _inputs.Player.Pause.performed += Pause;
    }

    void OnDisable()
    {
        _inputs.Player.Disable();

        _inputs.Player.Look.performed -= Look;
        _inputs.Player.Look.canceled -= Look;
        _inputs.Player.Move.performed -= PositionSwitch;
        _inputs.Player.Attack.performed -= Shoot;
        _inputs.Player.Pause.performed -= Pause;
    }

    private void OnDestroy()
    {
        Services.Instance.GameManager.UnregisterInput(this);
    }

    private void Look(InputAction.CallbackContext context)
    {
        LookInput = context.ReadValue<Vector2>();
    }

    private void PositionSwitch(InputAction.CallbackContext context)
    {
        int axis = (int)context.ReadValue<Vector2>().x;
        OnPositionSwitch?.Invoke(axis);
    }

    private void Shoot(InputAction.CallbackContext context)
    {
        OnShoot?.Invoke();
    }

    private void Pause(InputAction.CallbackContext context)
    {
        OnPause?.Invoke();
    }
}
