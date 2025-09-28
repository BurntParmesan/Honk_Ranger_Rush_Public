// File Created: 26/09/2025
// Author: Daniel Azevedo
// Handles the Options menu calls functions to update settings in game and swap controls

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

    private void SwapInputs(ClickEvent evt)
    {

    }

    void RemapButtonClicked(InputAction actionToRebind)
    {
        //Rebinding stuff
        var rebindOperation = actionToRebind
            .PerformInteractiveRebinding()
            .WithControlsExcluding("Mouse")
            .OnMatchWaitForAnother(0.1f).Start();
    }

    public InputActionAsset inputActions;

    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;

    private InputAction slotBAction;
    private Button rebindingButton;
    private Label rebindingLabel;

    private VisualElement rebindingUIRootElement;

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

    private void FixedUpdate()
    {
        if (controls == null)
        {
            PlayerController controller = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
            if (controller != null)
            {

                controls = controller.Controls;
                if (controls != null)
                    Debug.Log("controls found");
            }
        }

    }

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

        inputActions.FindActionMap("PlayerControls").Disable();
        rebindingLabel.text = "Choose button";
        rebindingButton.SetEnabled(false);
        //slotBAction.ChangeBinding(0).WithPath(evt.actionKey.ToString());
        rebindingOperation = slotBAction.PerformInteractiveRebinding().OnComplete(operation => RebindComplete());
        rebindingOperation.Start();
        Debug.Log(slotBAction.bindings[0].effectivePath);
        Debug.Log(controls.PlayerControls.SlotB.bindings[0].effectivePath);
        //RebindComplete();
    }

    private void RebindComplete()
    {

        controls.PlayerControls.SlotB.ChangeBinding(0).WithPath(slotBAction.bindings[0].effectivePath);
        Debug.Log("AFTER");
        Debug.Log(slotBAction.bindings[0].effectivePath);
        Debug.Log(controls.PlayerControls.SlotB.bindings[0].effectivePath);
        rebindingOperation.Dispose();

        //TODO Keep track of default button for each button for reset all button
        string newButtonBinding = slotBAction.bindings[0].effectivePath;
        rebindingLabel.text = $"Rebind Completed: {newButtonBinding}";

        inputActions.FindActionMap("PlayerControls").Enable();

        //??? Could be cool
        var rebinds = inputActions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString("rebinds", rebinds);
    }

}
//https://www.youtube.com/watch?v=JfuqMaOiNPs input rebind video

public class RebindScript : MonoBehaviour
{

}
