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
//
// Ver 0.03: 29/09/2025: Daniel Azevedo
// + Added checking to see if we're using Keyboard or controller and enum to set it

using System;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using UnityEngine.UI;

//https://docs.unity3d.com/Packages/com.unity.inputsystem@1.5/manual/Concepts.html <- stuff i worked on
public class PlayerController : MonoBehaviour, HONKInputActions.IPlayerControlsActions
{
    //Keep track of what controller type we are using
    public enum ControllerType
    {
        MouseKeyboard,
        Controller,
    }

    //Game Manager
    private GameManager gameManager;

    //Controls interface setup
    public HONKInputActions Controls { get { return controls; } }
    private HONKInputActions controls;

    //Player Input
    private PlayerInput playerInput;

    //Movement Direction 
    public Vector2 MovementInput { get { return movementInput; } }
    private Vector2 movementInput;

    //Holdable buttons
    private bool holdingShield;
    private bool holdingFireRanged;

    public void Init()
    {
        gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
        if (controls == null)
        {
            controls = new HONKInputActions();
            controls.PlayerControls.SetCallbacks(this);
        }
        controls.PlayerControls.Enable();

        playerInput = GetComponent<PlayerInput>();

        //TODO make a UI one that disables this one and enables the UI one? Or have all use the same interface

        //var rebinds = PlayerPrefs.GetString("rebinds");
        //if (!string.IsNullOrEmpty(rebinds))
        //controls.LoadBindingOverridesFromJson(rebinds);
        InputUser.onChange += OnControlsChanged;


    }


    private void OnControlsChanged(InputUser user, InputUserChange change, InputDevice device)
    {

        if (change == InputUserChange.ControlSchemeChanged)
        {
            Debug.Log(change);
        }


        //if (device.displayName.Contains("Keyboard") || device.displayName.Contains("Mouse"))
        //{
        //    gameManager.CurrentController = ControllerType.MouseKeyboard;
        //    Debug.Log(gameManager.CurrentController + " " + device.name);
        //}
        //else
        //{
        //    gameManager.CurrentController = ControllerType.Controller;
        //    Debug.Log(gameManager.CurrentController + " " + device.name);
        //}

    }

    void RemapButtonClicked(InputAction actionToRebind)
    {


        //controls.PlayerControls.SlotB.ChangeBinding(0).WithPath(actionToRebind.ToString());
        //controls.PlayerControls.SlotB.ChangeBindingWithPath
    }

    public void DisableControls()
    {
        controls.PlayerControls.Disable();
        InputUser.onChange -= OnControlsChanged;
    }

    void Update()
    {
        //Debug.Log(playerInput.currentControlScheme);

        CallHoldableButtonActions();
    }

    void CallHoldableButtonActions()
    {
        if (holdingShield)
            Debug.Log("HoldingShield");

        if (holdingFireRanged)
            Debug.Log("range weapon");


    }

    //This is the Input actions function
    public void OnMovement(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    public void OnSlotA(InputAction.CallbackContext context)
    {
        //If button isn't currently being clicked but function got called (prevents 1 extra frame where this is called) unsure if necessary
        if (!context.ReadValueAsButton())
            return;

        Debug.Log("melee weapon");

    }

    public void OnSlotB(InputAction.CallbackContext context)
    {
        holdingFireRanged = context.ReadValueAsButton();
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

    public void OnThrowItem(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton())
            return;

        Debug.Log("Throw Item");
    }

    public void OnOpenInventory(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton())
            return;

        Debug.Log("OpenInventory");
    }
    public void OnOpenMenu(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton())
            return;

        Debug.Log("OpenMenu");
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

        Debug.Log("Interact");

        if (context.ReadValueAsButton())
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
