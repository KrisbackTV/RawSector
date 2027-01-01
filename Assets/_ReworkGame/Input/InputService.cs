using System;
using UnityEngine;


public class InputService : IInputProvider
{
    private GameInput inputActions;
    public float Sensivity { get; set; } = 4;

    //Player
    public event Action OnJumpPressed;
    public event Action OnPronePressed;
    public event Action OnInteractPressed;
    public event Action<bool> OnCrouchPressed;
    public event Action<bool> OnSprintPressed;
    public event Action<int> OnSlotPressed;
    public event Action<bool> OnAttackPressed;
    public event Action<bool> OnScopePressed;
    public event Action OnReloadPressed;


    //Inventory
    public event Action OnOpenInventory;
    public event Action OnClosedWindowPressed;
    public event Action OnDropItem;
    public event Action LeftMouseForInventoryPressed;
    public event Action RightMouseForInventoryPressed;


    public void Initialize()
    {
        inputActions = new GameInput();


        inputActions.GamePlay.Disable();
        inputActions.UI.Disable();
        inputActions.Menu.Disable();
        inputActions.Pause.Disable();
        inputActions.Dead.Disable();

        inputActions.GamePlay.JumpPressed.performed += _ => OnJumpPressed?.Invoke();
        inputActions.GamePlay.PronePressed.performed += _ => OnPronePressed?.Invoke();
        inputActions.GamePlay.InventoryPressed.performed += _ => OnOpenInventory?.Invoke();
        inputActions.GamePlay.InteractPressed.performed += _ => OnInteractPressed?.Invoke();
        inputActions.GamePlay.EscMenu.performed += _ => OnClosedWindowPressed?.Invoke();

        inputActions.GamePlay.Sprint.started += _ => OnSprintPressed?.Invoke(true);
        inputActions.GamePlay.Sprint.canceled += _ => OnSprintPressed?.Invoke(false);

        inputActions.GamePlay.Crouch.started += _ => OnCrouchPressed?.Invoke(true);
        inputActions.GamePlay.Crouch.canceled += _ => OnCrouchPressed?.Invoke(false);

        inputActions.GamePlay.Hotbar.performed += ctx =>
        {
            int slot = (int)ctx.ReadValue<float>();
            OnSlotPressed?.Invoke(slot);
        };

        inputActions.GamePlay.Attack.started += _ => OnAttackPressed?.Invoke(true);
        inputActions.GamePlay.Attack.canceled += _ => OnAttackPressed?.Invoke(false);

        inputActions.GamePlay.Scope.started += _ => OnScopePressed?.Invoke(true);
        inputActions.GamePlay.Scope.canceled += _ => OnScopePressed?.Invoke(false);

        inputActions.GamePlay.ReloadGun.performed += _ => OnReloadPressed?.Invoke();


        inputActions.UI.Drop.performed += _ => OnDropItem?.Invoke();

        inputActions.UI.LeftMouse.performed += _ => LeftMouseForInventoryPressed?.Invoke();
        inputActions.UI.RightMouse.performed += _ => RightMouseForInventoryPressed?.Invoke();
        inputActions.UI.Close.performed += _ => OnClosedWindowPressed?.Invoke();


        CoreScene.Instance._gameStateMachine.OnStateChanged += SwitchControlMap;

        SwitchControlMap(GameState.Menu);
    }

    public Vector3 GetMovement 
    {
        get
        {
            Vector2 move = inputActions.GamePlay.Movement.ReadValue<Vector2>();
            return new Vector3(move.x, 0, move.y);
        }
    }

    public Vector2 GetLook => inputActions.GamePlay.Look.ReadValue<Vector2>();

    public void SwitchControlMap(GameState mapName)
    {
        inputActions.GamePlay.Disable();
        inputActions.UI.Disable();
        inputActions.Menu.Disable();
        inputActions.Pause.Disable();
        inputActions.Dead.Disable();

        switch (mapName)
        {
            case GameState.Menu: 
                inputActions.Menu.Enable();
                CursorVisible(true);
                break;
            case GameState.Gameplay: 
                inputActions.GamePlay.Enable(); 
                CursorVisible(false);
                break;
            case GameState.UI: 
                inputActions.UI.Enable(); 
                CursorVisible(true);
                break;
            case GameState.Pause: 
                inputActions.Pause.Enable(); 
                CursorVisible(true);
                break;
            case GameState.Dead: 
                inputActions.Dead.Enable(); 
                CursorVisible(true);
                break;
        }
    }

    private void CursorVisible(bool value)
    {
        if (!value)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void Dispose()
    {
        inputActions?.Dispose();
    }
}
