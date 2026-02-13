using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static PlayerObject;
// File Created: 30/10/2025
// Author: F�lix Turgeon
// Handles the Interaction UI

//Ver. 0.0.1 27/01/2026: Felix Turgeon
// + Replaced calls to player object with player input manager

// Ver. 0.0.2: 13/02/2026: Filipe Botelho
// + added bool displayBind = true to functions to not show keybinds (Goose Shrine tooltip)

public class InteractionUIController : MonoBehaviour
{
    GameObject target;
    public string titleText;
    public string bodyText;
    private UIDocument InteractionUI;
    bool isActive = true;
    private VisualElement container;
    Vector2 startingPosition;
    VisualElement InteractionKeybind;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    void OnEnable()
    {
        if (TryGetComponent<UIDocument>(out InteractionUI))
        {
            container = InteractionUI.rootVisualElement.Q("Container");
            container.dataSource = this;
            startingPosition = container.transform.position;
            InteractionKeybind = container.Q("InteractionKeybind");
            SetActive(false);
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (isActive)
        {
            if (target != null)
            {
                //get target position in the world relative to the screen
                Vector3 pos = Camera.main.WorldToScreenPoint(target.transform.position);
                pos = RuntimePanelUtils.ScreenToPanel(InteractionUI.rootVisualElement.panel, pos);
                //move the container to that position
                container.transform.position = new Vector2(pos.x, InteractionUI.rootVisualElement.worldBound.height - pos.y) + startingPosition;
            }
        }
    }

    public void SetTarget(GameObject newTarget,bool displayBind = true)
    {
        target = newTarget;
        if (target != null)
        {
            SetActive(true,displayBind);
        }
    }
    public void ClearTarget()
    {
        target = null;
        SetActive(false);
    }

    public void SetActive(bool active,bool displayBind=true)
    {
        if(isActive != active)
        {
            isActive = active;
            if (isActive)
            {
                container.style.display = DisplayStyle.Flex;
                SetKeybind(displayBind);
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
    public void SetKeybind(bool showBind = true)
    {
        var controls = PlayerInputManager.Instance.controls;
        var InteractAction = controls.asset["Interact"];
        var bindingIndex = InteractAction.GetBindingIndex(InputBinding.MaskByGroup(PlayerInputManager.Instance.controllerType.ToString()));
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
        if (!showBind)
            InteractionKeybind.Q<Label>("KeybindText").text = "!";
    }
}
