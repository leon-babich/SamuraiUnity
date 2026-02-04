using UnityEngine;
using UnityEngine.InputSystem;
using System;
using UnityEngine.EventSystems;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    PlayerInputActions playerInputActions;

    public event EventHandler OnPlayerAttack;
    public event EventHandler OnPlayerDash;

    void Awake() {
        Instance = this;

        playerInputActions = new PlayerInputActions();
        playerInputActions.Enable();

        playerInputActions.Combat.Attack.started += PlayerAttack_started;
        playerInputActions.Player.Dash.performed += Dash_performed;
    }

    public Vector2 getMovingVector() {
        Vector2 inputVector = playerInputActions.Player.SWADMove.ReadValue<Vector2>();

        return inputVector;
    }

    public Vector3 getMousePosition() {
        Vector3 mousePos = Mouse.current.position.ReadValue();

        return mousePos;
    }

    public void DisablePlayerMoving()
    {
        playerInputActions.Disable();
    }

    private void PlayerAttack_started(InputAction.CallbackContext obj)
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;

        OnPlayerAttack?.Invoke(this, EventArgs.Empty);
    }

    private void Dash_performed(InputAction.CallbackContext obj)
    {
        OnPlayerDash?.Invoke(this, EventArgs.Empty);
    }
}
