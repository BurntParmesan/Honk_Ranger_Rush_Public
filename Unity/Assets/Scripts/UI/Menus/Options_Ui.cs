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
    void Start()
    {

    }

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

    private InputAction rangedAttackAction;
    private Button rebindingButton;
    private Label rebindingLabel;

    private VisualElement rebindingUIRootElement;

    private void Awake()
    {
        //I could probably find a better way to do this, just seeing if this works
        rebindingUIRootElement = GetComponent<UIDocument>().rootVisualElement;

        rangedAttackAction = inputActions.FindAction("RangedAttack");
        if (rangedAttackAction != null)
            Debug.Log("Found input action");

        rebindingButton = rebindingUIRootElement.Q<Button>("RebindButton");
        if (rebindingButton != null)
            Debug.Log("Button found");

        rebindingLabel = rebindingUIRootElement.Q<Label>("RebindingText");
        if (rebindingLabel != null)
            Debug.Log("RebindingLabel found");
    }

    private void OnEnable()
    {
        rebindingButton.Focus();
        rebindingButton.RegisterCallback<ClickEvent>(Rebind);
    }

    private void OnDisable()
    {
        //Maybe unesseasry could do this in start/awake like i did for main menu
        rebindingButton.UnregisterCallback<ClickEvent>(Rebind);
    }

    private void Rebind(ClickEvent evt)
    {
        
        inputActions.FindActionMap("PlayerControls").Disable();
        rebindingOperation = rangedAttackAction.PerformInteractiveRebinding().OnComplete(operation => RebindComplete());
        rebindingOperation.Start();
    }

    private void RebindComplete()
    {
        rebindingOperation.Dispose();

        //TODO Keep track of default button for each button for reset all button
        string newButtonBinding = rangedAttackAction.bindings[0].effectivePath;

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
