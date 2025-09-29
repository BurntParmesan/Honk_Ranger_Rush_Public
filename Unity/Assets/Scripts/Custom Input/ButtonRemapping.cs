// File Created: 29/09/2025
// Author: Daniel Azevedo
// Rebinds buttons in tandem with the options class, this is a class created by and 
// called from the Options_UI class

// Ver 0.0.1: 29/09/2025: Daniel Azevedo
// + Moved logic from Options_UI to this


using UnityEditor.Purchasing;
using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonRemapping: MonoBehaviour
{
    private GameManager gameManager;
    private Options_Ui optionsUi;
    //Input actions
    private InputAction slotBAction;

    //Things for remapping
    private string pathDisplay;

    private InputActionAsset inputActions;
    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;
    private HONKInputActions controls;

    public void Init(Options_Ui options)
    {
        optionsUi = options;
        gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
        inputActions = optionsUi.inputActions;
        controls = gameManager.PlayerController.Controls;
        slotBAction = inputActions.FindAction("SlotB");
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
        controls.PlayerControls.SlotB.ChangeBinding(1).WithPath(slotBAction.bindings[1].effectivePath);

        //Dipose of old bindings
        rebindingOperation.Dispose();

        inputActions.FindActionMap("PlayerControls").Enable();

        //Display new button
        string newButtonBinding = slotBAction.bindings[0].effectivePath;

        //Invoke(nameof(optionsUi.RebindComplete), 0.001f);
        optionsUi.RebindComplete(newButtonBinding);
    }
}
