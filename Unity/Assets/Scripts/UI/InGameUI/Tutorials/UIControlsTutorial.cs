using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static PlayerObject;
// File Created: 10/11/2025
// Author: Daniel Azevedo
// Handles the controls UI tutorial

public class UIControlsTutorial : MonoBehaviour
{
    public string titleText;
    public string bodyText;

    bool isActive = true;
    Vector2 startingPosition;
    
    private UIDocument ControlsUI;
    private VisualElement container;
    private VisualElement InteractionKeybind;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    void OnEnable()
    {
        if (TryGetComponent<UIDocument>(out ControlsUI))
        {
            container = ControlsUI.rootVisualElement.Q("Container");
            container.dataSource = this;
            startingPosition = container.transform.position;
            InteractionKeybind = container.Q("InteractionKeybind");
            SetActive(false);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetActive(bool active)
    {
        if(isActive != active)
        {
            isActive = active;
            if (isActive)
            {
                container.style.display = DisplayStyle.Flex;
                SetKeybind();
            }
            else
            {
                container.style.display = DisplayStyle.None;
            }
        }
    }
    public void SetText(string title,string body)
    {
        titleText = title;
        bodyText = body;
    }

    //ripped from the UI controller
    public void SetKeybind()
    {
        if (GameManager.Instance.PlayerInstance != null)
        {
            if (GameManager.Instance.PlayerInstance?.honkObject?.controls != null)
            {
                var controls = GameManager.Instance.PlayerInstance.honkObject.controls;
                var InteractAction = controls.asset["Interact"];
                var bindingIndex = InteractAction.GetBindingIndex(InputBinding.MaskByGroup(GameManager.Instance.GetPlayer.controllerType.ToString()));
                if (InteractAction != null)
                {
                    string deviceLayout = "";
                    string controlPath = "";
                    var bindingStr = InteractAction.GetBindingDisplayString(bindingIndex, out deviceLayout, out controlPath);
                    if (controlPath != null)
                    {
                        InteractionKeybind.Q<Label>("KeybindText").text = $"<sprite name=\"{controlPath}\" tint=1>";
                    }
                }
            }
        }
    }
}
