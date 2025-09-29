using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonRemapping : MonoBehaviour
{
    //Input actions
    private InputAction slotBAction;

    //Things for remapping
    private string pathDisplay;

    public InputActionAsset inputActions;
    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;
    private HONKInputActions controls;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slotBAction = inputActions.FindAction("SlotB");

    }

    void Rebind()
    {
        //Disable the action map to swap buttons
        inputActions.FindActionMap("PlayerControls").Disable();

        //Call rebind complete when rebinding is done
        rebindingOperation = slotBAction.PerformInteractiveRebinding().OnComplete(operation => RebindComplete());
        rebindingOperation.Start();
    }

    void RebindComplete()
    {
        //TODO make a Dictionary of <action, string> default path to reset defaults
        //if controller index = 1; if keyboard index = 0;
        controls.PlayerControls.SlotB.ChangeBinding(1).WithPath(slotBAction.bindings[1].effectivePath);

        //Dipose of old bindings
        rebindingOperation.Dispose();

        //Display new button
        string newButtonBinding = slotBAction.bindings[0].effectivePath;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
