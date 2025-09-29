// File Created: 26/09/2025
// Author: Daniel Azevedo
// Handles the Options menu calls functions to update settings in game and swap controls

// Ver 0.0.1: 26/09/2025: Daniel Azevedo
// + Setup option class and added Rebinding class to rebind
// + created rebind class temporarily in here

// Ver 0.02: 28/09/2025: Daniel Azevedo
// + Got rebinding working properly through the player controller.

// Ver 0.03: 29/09/2025: Daniel Azevedo
// - Removed ButtonRemapping stuff and put it into its own class
// + Refactored rebindings
// + Added a public inputActions to get the actions


using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Options_Ui : MonoBehaviour
{
    public InputActionAsset inputActions;

    //UIDocument References
    private UIDocument OptionsMenu;

    //Health bar
    private Button swapInputs;

    private ButtonRemapping buttonRemapping;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{

    //}

  //TODO Swap this into RebindScript class

    
    

    private Button rebindingButton;
    private Label rebindingLabel;
    private VisualElement rebindingUIRootElement;



    private void Awake()
    {
        //I could probably find a better way to do this, just seeing if this works
        rebindingUIRootElement = GetComponent<UIDocument>().rootVisualElement;
        buttonRemapping = new ButtonRemapping();
        rebindingButton = rebindingUIRootElement.Q<Button>("RebindButton");
        if (rebindingButton != null)
            Debug.Log("Button found");

        rebindingLabel = rebindingUIRootElement.Q<Label>("RebindText");
        if (rebindingLabel != null)
            Debug.Log("Rebinding Label found");

        enabled = false;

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
        buttonRemapping.Init(this);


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

        rebindingLabel.text = "Choose button";
        //Disable the button from being used again
        rebindingButton.SetEnabled(false);
        buttonRemapping.Rebind();
    }

    public void RebindComplete(string newButtonBinding)
    {
        rebindingLabel.text = $"Rebind Completed: {newButtonBinding}";
        rebindingButton.SetEnabled(true);

        //TODO implement this through Micheal's settings class
        //var rebinds = inputActions.SaveBindingOverridesAsJson();
        //PlayerPrefs.SetString("rebinds", rebinds);
    }

}
//https://www.youtube.com/watch?v=JfuqMaOiNPs input rebind video