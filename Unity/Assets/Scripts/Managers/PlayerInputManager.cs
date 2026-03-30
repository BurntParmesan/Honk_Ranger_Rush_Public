// File Created: 27/01/2026
// Author: Felix Turgeon
// A manager to handle and query player input regardless of if a player object exists or not

// Ver 0.1.1: 31/01/2026: Felix Turgeon
// +Added null check in OnDestroy
//
// Ver. 0.1.2: 06/02/2026: Samuel Hogan
// + Added OnPointAim() functions for when the player moves the mouse while in a level
//
// Ver. 0.1.3: 08/02/2026: Samuel Hogan
// + Added safety checks to make sure the player object exists before inputs are called
//
// Ver 1.1.4: 11/02/2026: Felix Turgeon
// +added test call for scoreboard manager
// Ver 0.1.4: 12/02/2026: Daniel Azevedo
// - Removed Slot B
// + Added shield

// Ver 0.1.5: 02/27/2025: Daniel Azevedo
// + Added tutorial support
using UnityEngine;
using UnityEngine.InputSystem;
using static PlayerObject;
using static System.Collections.Specialized.BitVector32;
using static TutorialManager;

public class PlayerInputManager : MonoBehaviour, HONKInputActions.IPlayerControlsActions
{
    public static PlayerInputManager Instance;
    public ControllerType controllerType;
    public HONKInputActions controls { get; private set; }
    public PlayerInput PlayerInputComponent;

    public void OnDash(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnDash(context);
        }

        if (GameManager.Instance.inTutorial)
        {
            if (TutorialManager.Instance.tutorials[ETutorialType.Dash].IsActive)
            {
                TutorialManager.Instance.CompleteTutorial(ETutorialType.Dash);
            }
        }
    }

    public void OnShield(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnShield(context);
        }
    }

    public void OnAim(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnAim(context);
        }

    }

    public void OnCameraRotate(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnCameraRotate(context);
        }

        if (GameManager.Instance.inTutorial)
        {
            if (TutorialManager.Instance.tutorials[ETutorialType.CameraRotate].IsActive)
            {
                TutorialManager.Instance.CompleteTutorial(ETutorialType.CameraRotate);
            }
        }
    }

    public void OnCameraZoom(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnCameraZoom(context);
        }

        if (GameManager.Instance.inTutorial)
        {
            if (TutorialManager.Instance.tutorials[ETutorialType.CameraZoom].IsActive)
            {
                TutorialManager.Instance.CompleteTutorial(ETutorialType.CameraZoom);
            }
        }
    }

    public void OnDEBUG_EDITOR_BUFF(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnDEBUG_EDITOR_BUFF(context);
        }
    }

    public void OnDEBUG_EDITOR_SpawnGoosecalibur(InputAction.CallbackContext context)
    {
#if UNITY_EDITOR
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.DEBUG_SpawnGooseCalibur();
        }
#endif
    }


    public void OnInteract(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnInteract(context);
        }
    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnMovement(context);
        }

        if (GameManager.Instance.inTutorial)
        {
            if (TutorialManager.Instance.tutorials[ETutorialType.Moving].IsActive)
            {
                TutorialManager.Instance.CompleteTutorial(ETutorialType.Moving);
            }
        }
    }

    public void OnOpenInventory(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnOpenInventory(context);
        }

        if (GameManager.Instance.inTutorial)
        {
            if (TutorialManager.Instance.tutorials[ETutorialType.Inventory].IsActive)
            {
                TutorialManager.Instance.CompleteTutorial(ETutorialType.Inventory);
            }
        }
    }

    public void OnOpenMenu(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnOpenMenu(context);
        }
    }

    public void OnSlotA(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnSlotA(context);

            if (context.performed)
            {
                ScorekeeperManager.Instance.AddToScoreHandler("timesPressedAttackButton", 1);
            }
        }
    }

    public void OnThrowItem(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnThrowItem(context);
        }
    }

    public void OnUseHealthConsumable(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;

        if (playerObject == null || !context.performed)
            return;

        if (GameManager.Instance.inTutorial)
        {
            if (TutorialManager.Instance.tutorials[ETutorialType.Consumable].IsActive)
            {
                if (playerObject.honkEntity.playerInventory.slotHealth?.stackSize > 0)
                {
                    TutorialScriptableObject tut = TutorialManager.Instance.tutorials[TutorialManager.ETutorialType.Consumable];
                    tut.TimesRepeated++;

                    if (tut.TimesRepeated == tut.TimesToRepeat)
                        TutorialManager.Instance.CompleteTutorial(ETutorialType.Consumable);
                }
            }
            else if (!TutorialManager.Instance.tutorials[ETutorialType.Consumable].TutorialCompleted)
            {
                return;
            }
        }

        playerObject.OnUseHealthConsumable(context);
    }

    public void OnUseStaminaConsumable(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;

        if (playerObject == null || !context.performed)
            return;

        if (GameManager.Instance.inTutorial)
        {
            if (TutorialManager.Instance.tutorials[ETutorialType.Consumable].IsActive)
            {
                if (playerObject.honkEntity.playerInventory.slotStamina?.stackSize > 0)
                {
                    TutorialScriptableObject tut = TutorialManager.Instance.tutorials[TutorialManager.ETutorialType.Consumable];
                    tut.TimesRepeated++;

                    if (tut.TimesRepeated == tut.TimesToRepeat)
                        TutorialManager.Instance.CompleteTutorial(ETutorialType.Consumable);
                }
            }
            else if (!TutorialManager.Instance.tutorials[ETutorialType.Consumable].TutorialCompleted)
            {
                return;
            }
        }

        playerObject.OnUseStaminaConsumable(context);
    }
    public void OnSwapSlot(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnSwapSlots(context);
        }
    }
    public void OnPointAim(InputAction.CallbackContext context)
    {
        PlayerObject playerObject = GameManager.Instance.GetPlayer;
        if (playerObject != null)
        {
            playerObject.OnPointAim(context);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Instance != null && Instance != this)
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
