// File Created: 27/01/2026
// Author: Felix Turgeon
// A manager to handle and query player input regardless of if a player object exists or not

// Ver 0.1: 31/01/2026: Felix Turgeon
// +Added null check in OnDestroy

using UnityEngine;
using UnityEngine.InputSystem;
using static PlayerObject;

public class PlayerInputManager : MonoBehaviour, HONKInputActions.IPlayerControlsActions
{
    public static PlayerInputManager Instance;
    public ControllerType controllerType;
    public HONKInputActions controls { get; private set; }
    public PlayerInput PlayerInputComponent;
    public void OnAbility(InputAction.CallbackContext context)
    {
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnDash(context);
    }

    public void OnShield(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnShield(context);
    }

    public void OnAim(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnAim(context);

    }

    public void OnCameraRotate(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnCameraRotate(context);

    }

    public void OnCameraZoom(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnCameraZoom(context);

    }

    public void OnDEBUG_EDITOR_BUFF(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnDEBUG_EDITOR_BUFF(context);

    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnInteract(context);

    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnMovement(context);

    }

    public void OnOpenInventory(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnOpenInventory(context);

    }

    public void OnOpenMenu(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnOpenMenu(context);

    }

    public void OnSlotA(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnSlotA(context);

    }

    public void OnSlotB(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnSlotB(context);

    }

    public void OnThrowItem(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnThrowItem(context);

    }

    public void OnUseHealthConsumable(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnUseHealthConsumable(context);

    }

    public void OnUseStaminaConsumable(InputAction.CallbackContext context)
    {
        GameManager.Instance.GetPlayer?.OnUseStaminaConsumable(context);

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(Instance != null && Instance != this)
        {
            GameObject.Destroy(this);
        }
        Instance = this;
        PlayerInputComponent = GetComponent<PlayerInput>();
        PlayerInputComponent.onControlsChanged += OnControlsChanged;
        //Initialize Controls
        if (controls == null)
        {
            controls = new HONKInputActions();
            controls.PlayerControls.SetCallbacks(this);
        }
        controls.PlayerControls.Enable();
    }

    private void OnControlsChanged(PlayerInput input)
    {
        if (PlayerInputComponent)
        {
            if (PlayerInputComponent.currentControlScheme.Contains("Mouse") || PlayerInputComponent.currentControlScheme.Contains("Keyboard"))
            {
                controllerType = ControllerType.KeyboardMouse;
            }
            else
            {
                controllerType = ControllerType.Controller;
            }
            GameManager.Instance.UI?.SetKeyBinds();
        }
    }

    void OnDisable()
    {
        if (controls != null)
        {
            controls.PlayerControls.Disable();
            PlayerInputComponent.onControlsChanged -= OnControlsChanged;

        }

    }


    // Update is called once per frame
    void Update()
    {
    }
}
