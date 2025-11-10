using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static PlayerObject;
using static UnityEngine.GraphicsBuffer;
// File Created: 10/11/2025
// Author: Daniel Azevedo
// Handles the controls UI tutorial

//Ver. 0.0.1 10/11/2025: Daniel Azevedo
// + Setup this clas similar to other UI classes with Felix

public class TutorialUI : MonoBehaviour
{

    private GameManager gameManager;

    private bool isActive = true;
    private bool tutorialsFinished;
    private bool usingKeyboard = true;

    private Vector2 startingPosition;
    private UIDocument ControlsUI;
    private VisualElement container;
    private VisualElement InteractionKeybind;
    private VisualElement sprite;

    private Label TitleText;
    private Label BodyText;


    private List<TutorialScriptableObject> tutorialScriptableObjects;

    void OnEnable()
    {
        //Any UI related setup needs to be done within OnEnable, as the UIDocument isn't ready before then.
        try
        {
            gameManager = GameManager.Instance;
            tutorialScriptableObjects = GameManager.Instance.tutorialScriptableObjects;

        }
        catch (Exception e)
        {
            Debug.LogError("UI Controller could not find game manager. Details: " + e.Message);
        }

        if (TryGetComponent<UIDocument>(out ControlsUI))
        {
            container = ControlsUI.rootVisualElement.Q("Container");
            container.dataSource = this;
            startingPosition = container.transform.position;
            InteractionKeybind = container.Q("InteractionKeybind");
            sprite = container.Q("TutorialImage");
            
            TitleText = container.Q<Label>("TitleText");
            BodyText = container.Q<Label>("BodyText");

            SetActive(true);
            SetControllerType();
            SetText(tutorialScriptableObjects[0].TutorialTitle, tutorialScriptableObjects[0].TutorialKeyboardText, tutorialScriptableObjects[0].KeyboardImage);
        }
    }
    // Update is called once per frame
    void LateUpdate()
    {
        SetControllerType();
    }

    public void SetActive(bool active)
    {
        if (isActive != active)
        {
            isActive = active;
            if (isActive)
            {
                container.style.display = DisplayStyle.Flex;
                SetControllerType();
            }
            else
                container.style.display = DisplayStyle.None;
        }
    }
    public void SetText(string title, string body, Sprite spriteToAdd)
    {
        TitleText.text = title;
        BodyText.text = body;

        sprite.style.backgroundImage = new StyleBackground(spriteToAdd);
        sprite.transform.position = container.transform.position + new Vector3(10,0,10);
        sprite.style.unityBackgroundImageTintColor = Color.black;
    }

    //ripped from the UI controller
    public void SetControllerType()
    {
        //If UI is active and Player + Controls are not null
        if (isActive && GameManager.Instance.GetPlayer != null && GameManager.Instance.GetPlayer.controls != null)
        {
            if (GameManager.Instance.GetPlayer.controllerType == ControllerType.KeyboardMouse)
                usingKeyboard = true;
            else
                usingKeyboard = false;
        }
    }
}
