using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static PlayerObject;
// File Created: 30/10/2025
// Author: F�lix Turgeon
// Handles the Interaction UI

//Ver. 0.0.1 27/01/2026: Felix Turgeon
// + Replaced calls to player object with player input manager

//Ver. 0.0.2 07/02/2026: Felix Turgeon
// + Added weapon information to panel

//Ver. 0.0.3 09/02/2026: Felix Turgeon
// + Updated bindings for weapon info

// Ver. 0.0.4: 13/02/2026: Filipe Botelho
// + added bool displayBind = true to functions to not show keybinds (Goose Shrine tooltip)

//Ver. 0.0.5 15/02/2026: Felix Turgeon
// + fixed conflicts
//
// Ver 0.06: 23/03/2026: Felix Turgeon
// + Interact prompt is hidden when inventory is open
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
    private EInteractPanelMode panelMode;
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
            if(GameManager.Instance.UI.IsInventoryOpen )
            {
                SetActive(false);
            }
        }
    }

    public void SetTarget(GameObject newTarget,bool displayBind = true, string title ="", string body = "")
    {
        target = newTarget;
        if (target != null)
        {
            if(target.TryGetComponent(out WeaponObject weapon))
            {
                panelMode = EInteractPanelMode.Weapon;
                if (weapon.honkEntity != null)
                {
                    container.Q("WeaponPanel").dataSource = weapon.honkEntity;
                    container.Q("WeaponPanel").Q("Type").dataSource = weapon.honkEntity.myDefinition;
                    container.Q("WeaponPanel").Q("Cooldown").dataSource = weapon.honkEntity.myDefinition;
                    titleText = weapon.honkEntity.Definition.entityName;
                }
            }
            else
            {
                panelMode = EInteractPanelMode.Text;
                titleText = title;
                bodyText = body;
            }
        SetActive(true,displayBind);
        }
    }
    public void ClearTarget()
    {
        target = null;
        titleText = "";
        bodyText = "";
        SetActive(false);
    }

    public void SetActive(bool active,bool displayBind=true)
    {
        if (isActive != active)
        {
            isActive = active;
            if (isActive)
            {
                container.style.display = DisplayStyle.Flex;
                SetKeybind(displayBind);
                if(panelMode == EInteractPanelMode.Text)
                {
                    container.Q("DefaultPanel").style.display = DisplayStyle.Flex;
                    container.Q("WeaponPanel").style.display = DisplayStyle.None;
                }else if(panelMode == EInteractPanelMode.Weapon)
                {
                    container.Q("WeaponPanel").style.display = DisplayStyle.Flex;
                    container.Q("DefaultPanel").style.display = DisplayStyle.None;
                }
            }
            else
            {
                container.style.display = DisplayStyle.None;
            }
        }
    }
    //public void SetText(string title, string body)
    //{
    //    titleText = title;
    //    bodyText = body;
    //    panelMode = EInteractPanelMode.Text;
    //}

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


public enum EInteractPanelMode
{
    none,
    Text,
    Weapon,
    Consumable
}
