using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static PlayerObject;
// File Created: 30/10/2025
// Author: Félix Turgeon
// Handles the Interaction UI

public class InteractionUIController : MonoBehaviour
{
    GameObject target;
    public string titleText;
    public string BodyText;
    private UIDocument InteractionUI;
    bool isActive = false;
    private VisualElement container;
    public Vector2 startingPosition;
    public Vector2 targetPosition;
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
                //get target position in the world
                //figure out where that is relative to the screen
                Vector3 pos = Camera.main.WorldToScreenPoint(target.transform.position);
                pos = RuntimePanelUtils.ScreenToPanel(InteractionUI.rootVisualElement.panel, pos);
                //move the container to that position
                container.transform.position = new Vector2(pos.x, InteractionUI.rootVisualElement.worldBound.height - pos.y) + startingPosition;
                targetPosition = container.transform.position;
            }
        }
    }

    public void SetTarget(GameObject newTarget)
    {
        target = newTarget;
        if (target != null)
        {
            SetActive(true);
        }
    }
    public void ClearTarget()
    {
        target = null;
        SetActive(false);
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
        BodyText = body;
    }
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
