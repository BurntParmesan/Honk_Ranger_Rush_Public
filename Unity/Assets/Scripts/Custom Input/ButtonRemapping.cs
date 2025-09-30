// File Created: 29/09/2025
// Author: Daniel Azevedo
// Rebinds buttons in tandem with the options class, this is a class created by and 
// called from the Options_UI class

// Ver 0.0.1: 29/09/2025: Daniel Azevedo
// + Moved logic from Options_UI to this

// Ver 0.02: 30/09/2025: Daniel Azevedo
// + Begun implementing a function to note all of the bindings at start
// # This will be used to prevent players from binding buttons to a button already in use 
// # It will either override the old one or create a warning (probably override both)

using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor.Purchasing;
using UnityEngine;
using UnityEngine.Accessibility;
using UnityEngine.InputSystem;

public class ButtonRemapping : MonoBehaviour
{
    //Objects that creates it
    private Options_Ui optionsUi;
    //Game manager
    private GameManager gameManager;
    //Input actions
    private InputAction slotBAction;
    private List<InputAction> actionList = new List<InputAction>();
    //Remapping
    private string pathDisplay;
    private HONKInputActions controls;
    private InputActionAsset inputActions;
    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;

    //List of Buttons in use
    private Dictionary<InputAction, string> KeyBoardCurrentInputs = new Dictionary<InputAction, string>();
    private Dictionary<InputAction, string> GamePadCurrentInputs = new Dictionary<InputAction, string>();
    //List of Default button values
    private Dictionary<InputAction, string> KeyBoardDefaultInputs = new Dictionary<InputAction, string>();
    private Dictionary<InputAction, string> GamePadDefaultInputs = new Dictionary<InputAction, string>();


    public void Init(Options_Ui options)
    {
        optionsUi = options;
        gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
        inputActions = optionsUi.inputActions;
        controls = gameManager.PlayerController.Controls;
        //Debug.Log(slotBAction.bindings[0].effectivePath);
        SetupActionList();
    }

    private void SetupActionList()
    {
        InputAction tempInputAction = null;

        //SlotA
        tempInputAction = inputActions.FindAction("SlotA");
        InitializeDictionaries(tempInputAction);
        //SlotB
        tempInputAction = inputActions.FindAction("SlotB");
        InitializeDictionaries(tempInputAction);

        //Interact

        //Dash
        //Shield
        //ThrowItem
        //OpenInventory
        //Open Menu

        //Initialize default inputs
        KeyBoardCurrentInputs = KeyBoardDefaultInputs;
        GamePadCurrentInputs = GamePadDefaultInputs;
    }

    private void InitializeDictionaries(InputAction inputAction)
    {
        KeyBoardDefaultInputs.Add(inputAction, inputAction.bindings[0].effectivePath);
        GamePadDefaultInputs.Add(inputAction, inputAction.bindings[1].effectivePath);
        actionList.Add(inputAction);
    }

    public void Rebind()
    {
        //Disable the action map to swap buttons
        inputActions.FindActionMap("PlayerControls").Disable();
        
        //Call rebind complete when rebinding is done
        rebindingOperation = slotBAction.PerformInteractiveRebinding().OnComplete(operation => RebindComplete());
        rebindingOperation.Start();
    }

    private void RebindComplete()
    {
        //TODO make a Dictionary of <action, string> default path to reset defaults
        //if controller index = 1; if keyboard index = 0;
        // if index == 1 and path contains keyboard/mouse stap it don't do that
        
        controls.PlayerControls.Movement.ChangeBinding(0).WithPath(slotBAction.bindings[0].effectivePath);

        //Dipose of old bindings
        rebindingOperation.Dispose();

        inputActions.FindActionMap("PlayerControls").Enable();

        //Display new button
        string newButtonBinding = slotBAction.bindings[0].effectivePath;

        //Invoke(nameof(optionsUi.RebindComplete), 0.001f);
        optionsUi.RebindComplete(newButtonBinding);
    }
}
