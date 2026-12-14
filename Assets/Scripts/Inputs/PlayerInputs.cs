using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    private GameInputs _inputs;
    public Vector2 LookInput {get; private set;}
    void Awake()
    {
        _inputs = new GameInputs();
        _inputs.Player.Enable();
    }

    void OnEnable()
    {
        _inputs.Player.Look.performed += Look;
        _inputs.Player.Look.canceled += Look;
    }

    private void Look(InputAction.CallbackContext context)
    {
        LookInput = context.ReadValue<Vector2>();
    }
}
