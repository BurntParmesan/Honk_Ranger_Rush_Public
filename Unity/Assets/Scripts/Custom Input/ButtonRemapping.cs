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


    public void Init()
    {
        optionsUi = GetComponent<Options_Ui>();
        gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
        inputActions = optionsUi.inputActions;
        //controls = gameManager.GetPlayer.Controls;
        //Debug.Log(slotBAction.bindings[0].effectivePath);
        SetupActionList();
    }

    private void SetupActionList()
    {
        InputAction tempInputAction = null;

        //SlotA
        tempInputAction = inputActions.FindAction("SlotA");
        actionList.Add(tempInputAction);

        //SlotB
        tempInputAction = inputActions.FindAction("SlotB");
        actionList.Add(tempInputAction);

        //Interact
        tempInputAction = inputActions.FindAction("Interact");
        actionList.Add(tempInputAction);

        //Dash
        tempInputAction = inputActions.FindAction("Dash");
        actionList.Add(tempInputAction);

        //Shield
        tempInputAction = inputActions.FindAction("Shield");
        actionList.Add(tempInputAction);

        //ThrowItem
        tempInputAction = inputActions.FindAction("ThrowItem");
        actionList.Add(tempInputAction);

        //OpenInventory
        tempInputAction = inputActions.FindAction("OpenInventory");
        actionList.Add(tempInputAction);

        //Open Menu
        tempInputAction = inputActions.FindAction("OpenMenu");
        actionList.Add(tempInputAction);

        //Initialize default inputs
        InitializeDictionaries();
        KeyBoardCurrentInputs = KeyBoardDefaultInputs;
        GamePadCurrentInputs = GamePadDefaultInputs;
    }

    private void InitializeDictionaries()
    {
        //If check to see if there are any duplicate bindings?

        foreach (var action in actionList)
        {
            KeyBoardDefaultInputs.Add(action, action.bindings[0].effectivePath);
            GamePadDefaultInputs.Add(action, action.bindings[1].effectivePath);
        }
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

        //PlayerScript.ControllerType controllerType = gameManager.GetPlayer.CurrentController;
        //int bindingIndex = -1;

        //if (controllerType == PlayerScript.ControllerType.MouseKeyboard)
        //{
        //    bindingIndex = 0;
        //}
        //else if (controllerType == PlayerScript.ControllerType.Controller)
        //{
        //    bindingIndex = 1;
        //}

        //TODO: .Movement swap to different functions
        //TODO: swap slotBAction to InputAction actionToRebind;
        //controls.PlayerControls.Movement.ChangeBinding(bindingIndex).WithPath(slotBAction.bindings[bindingIndex].effectivePath);

        //Dipose of old bindings
        rebindingOperation.Dispose();

        inputActions.FindActionMap("PlayerControls").Enable();

        //Display new button
        string newButtonBinding = slotBAction.bindings[0].effectivePath;

        //Invoke(nameof(optionsUi.RebindComplete), 0.001f);
        optionsUi.RebindComplete(newButtonBinding);
    }
}