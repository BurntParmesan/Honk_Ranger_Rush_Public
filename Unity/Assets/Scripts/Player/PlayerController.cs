// File Created: 12/09/2025
// Author: Michael Vogl
// A script which receives input for the player and allows it to interact with the world
//
// Ver. 0.01: 12/09/2025: Michael Vogl
// +Features present in the initial version are listed here.
//
// Ver 0.02: 25/09/2025: Daniel Azevedo
// + Starting to reshape how our movement looks to resemble how Konstantine taught us
// + Inherited from Interface made from Input action event
// + Implemented button holding functionality

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

//https://docs.unity3d.com/Packages/com.unity.inputsystem@1.5/manual/Concepts.html <- stuff i worked on
public class PlayerController : MonoBehaviour, HONKInputActions.IPlayerControlsActions
{
    private HONKInputActions controls;
    private Vector2 movementInput;
    public Vector2 MovementInput { get { return movementInput; } }

    //Holdable buttons
    private bool holdingShield;

    public void Init()
    {
        if (controls == null)
        {
            controls = new HONKInputActions();
            controls.PlayerControls.SetCallbacks(this);
        }
        controls.PlayerControls.Enable();
        //TODO make a UI one that disables this one and enables the UI one
    }

    public void DisableControls()
    {
        controls.PlayerControls.Disable();
    }

    void Update()
    {
        CallHoldableButtonActions();
    }

    void CallHoldableButtonActions()
    {
        if (holdingShield)
            Debug.Log("HoldingShield");
    }

    //This is the Input actions function
    public void OnMovement(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
        Debug.Log(context.ReadValue<Vector2>());
    }

    void RemapButtonClicked(InputAction actionToRebind)
    {
        //Rebinding stuff
        var rebindOperation = actionToRebind
            .PerformInteractiveRebinding()
            .WithControlsExcluding("Mouse")
            .OnMatchWaitForAnother(0.1f).Start();
    }

    public void OnMeleeAttack(InputAction.CallbackContext context)
    {
        //If button isn't currently being clicked but function got called (prevents 1 extra frame where this is called)
        if (!context.ReadValueAsButton())
            return;


        Debug.Log("melee weapon");
    }

    public void OnRangedAttack(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton())
            return;

        Debug.Log("range weapon");
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton())
            return;

        Debug.Log("Dash");
    }

    public void OnShield(InputAction.CallbackContext context)
    {
        holdingShield = context.ReadValueAsButton();
    }

    public void OnOpenInventory(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton())
            return;

        Debug.Log("OpenInventory");
    }

    //Item Interaction
    private PlayerInteractionTrigger playerInteractionTrigger;
    public PlayerInteractionTrigger PlayerInteractionTrigger { get { return playerInteractionTrigger; } set { playerInteractionTrigger = value; } }

    //UI Stuff (Temporary)
    public Canvas uiItemPickupCanvas;
    public Text uiItemText;
    public Image uiItemIcon;

    //Item Interaction Input Handling
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton())
            return;

        bool hasInteracted = context.ReadValueAsButton();


        if (hasInteracted)
        {

        }
    }

    /* Called by the PlayerInteractionTrigger to tell the player that there is an item to be interacted with
     * -Shows & Hides the UI. This will be replaced by whoever does the UI stuff                            */
    public void RefreshItemInteraction()
    {
        if (playerInteractionTrigger.ItemPresent())
        {
            uiItemPickupCanvas.gameObject.SetActive(true);
            uiItemText.text = playerInteractionTrigger.ActiveObject.MyInstance.Definition.itemName;
            uiItemIcon.sprite = playerInteractionTrigger.ActiveObject.MyInstance.Definition.itemIcon;
        }
        else
        {
            uiItemPickupCanvas.gameObject.SetActive(false);
        }
    }


}
