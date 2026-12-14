using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{   
    public event Action<int> OnPositionSwitch;
    public event Action OnShoot;

    private GameInputs _inputs;
    public Vector2 LookInput {get; private set;}
    void Awake()
    {
        _inputs = new GameInputs();
        _inputs.Player.Enable();
    }

    void OnEnable()
    {
        _inputs.Player.Enable();

        _inputs.Player.Look.performed += Look;
        _inputs.Player.Look.canceled += Look;
        _inputs.Player.Move.performed += PositionSwitch;
        _inputs.Player.Attack.performed += Shoot;
    }

    void OnDisable()
    {
        _inputs.Player.Disable();

        _inputs.Player.Look.performed -= Look;
        _inputs.Player.Look.canceled -= Look;
        _inputs.Player.Move.performed -= PositionSwitch;
        _inputs.Player.Attack.performed -= Shoot;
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
    

}
