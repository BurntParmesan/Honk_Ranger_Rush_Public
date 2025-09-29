// File Created: 26/09/2025
// Author: Daniel Azevedo
// Handles the Options menu calls functions to update settings in game and swap controls

// Ver 0.0.1: 26/09/2025: Daniel Azevedo
// + Setup option class and added Rebinding class to rebind
// + created rebind class temporarily in here

// Ver 0.02: 28/09/2025: Daniel Azevedo
// + Got rebinding working properly through the player controller.

// Ver 0.03: 29/09/2025: Daniel Azevedo
// + Added

using UnityEditor.Purchasing;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Options_Ui : MonoBehaviour
{


    //UIDocument References
    private UIDocument OptionsMenu;

    //Health bar
    private Button swapInputs;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{

    //}

  //TODO Swap this into RebindScript class

    
    

    private InputAction slotBAction;
    private Button rebindingButton;
    private Label rebindingLabel;
    private VisualElement rebindingUIRootElement;


    public InputActionAsset inputActions;
    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;
    private HONKInputActions controls;

    private void Awake()
    {
        //I could probably find a better way to do this, just seeing if this works
        rebindingUIRootElement = GetComponent<UIDocument>().rootVisualElement;

        slotBAction = inputActions.FindAction("SlotB");
        if (slotBAction != null)
            Debug.Log("Found input action");

        rebindingButton = rebindingUIRootElement.Q<Button>("RebindButton");
        if (rebindingButton != null)
            Debug.Log("Button found");

        rebindingLabel = rebindingUIRootElement.Q<Label>("RebindText");
        if (rebindingLabel != null)
            Debug.Log("Rebinding Label found");
    }

    //private void FixedUpdate()
    //{
    //    if (controls == null)
    //    {
    //        PlayerController controller = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    //        if (controller != null)
    //        {

    //            controls = controller.Controls;
    //            if (controls != null)
    //                Debug.Log("controls found");
    //        }
    //    }

    //}

    private void OnEnable()
    {
        rebindingButton.Focus();
        rebindingButton.clicked += Rebind;
        //rebindingButton.RegisterCallback<ClickEvent>(Rebind);
    }

    private void OnDisable()
    {
        //Maybe unesseasry could do this in start/awake like i did for main menu
        //rebindingButton.UnregisterCallback<ClickEvent>(Rebind);
        rebindingButton.clicked -= Rebind;
    }

    private void Rebind()
    {
        //Disable the action map to swap buttons
        inputActions.FindActionMap("PlayerControls").Disable();
        rebindingLabel.text = "Choose button";
        //Disable the button from being used again
        rebindingButton.SetEnabled(false);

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

        //Display new button
        string newButtonBinding = slotBAction.bindings[0].effectivePath;
        rebindingLabel.text = $"Rebind Completed: {newButtonBinding}";

        inputActions.FindActionMap("PlayerControls").Enable();

        rebindingButton.SetEnabled(true);
        //TODO implement this through Micheal's settings class
        //var rebinds = inputActions.SaveBindingOverridesAsJson();
        //PlayerPrefs.SetString("rebinds", rebinds);
    }

}
//https://www.youtube.com/watch?v=JfuqMaOiNPs input rebind video