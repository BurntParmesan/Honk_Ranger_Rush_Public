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

    private int tutorialIndex = 0;

    private bool isActive = true;
    private bool tutorialsFinished;
    private bool usingKeyboard = true;

    private Vector2 startingPosition;
    private UIDocument ControlsUI;
    private VisualElement container;
    private VisualElement bodyContainer;
    private VisualElement sprite;

    private Label TitleText;
    private Label BodyText;

    private Button closeTutorial;

    private List<TutorialScriptableObject> tutorialScriptableObjects;
    private TutorialScriptableObject currentScriptableObject;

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
            bodyContainer = container.Q("BodyContainer");
            sprite = container.Q("TutorialImage");

            TitleText = container.Q<Label>("TitleText");
            BodyText = container.Q<Label>("BodyText");

            closeTutorial = container.Q<Button>("CloseTutorial");
            if (closeTutorial != null)
                Debug.Log("weoop");
      
            closeTutorial.RegisterCallback<ClickEvent>(CloseCurrentTutorial);

            SetActive(true);
            SetControllerType();
            SetCurrentObject(tutorialScriptableObjects[0]);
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

    void CloseCurrentTutorial(ClickEvent clickEvent)
    {
        Debug.Log("weoo222p");
        TutorialDisappear();
    }

    void TutorialAppear()
    {
        //container.RemoveFromClassList("tutorialInvisible");
        //container.AddToClassList("tutorialVisible");
    }

    void TutorialDisappear()
    {
        tutorialScriptableObjects.Remove(currentScriptableObject);
        if (tutorialScriptableObjects.Count > 0)
            currentScriptableObject = tutorialScriptableObjects[0];

        container.RemoveFromClassList("tutorialVisible");
        container.AddToClassList("tutorialInvisible");
    }

    public void SetCurrentObject(TutorialScriptableObject tutorial)
    {
        currentScriptableObject = tutorial;
        SetContent();
    }
    public void SetContent()
    {
        if (currentScriptableObject == null)
            return;

        TitleText.text = currentScriptableObject.TutorialTitle;

        if (usingKeyboard)
        {
            BodyText.text = currentScriptableObject.TutorialKeyboardText;
            sprite.style.backgroundImage = new StyleBackground(currentScriptableObject.KeyboardImage);
        }
        else
        {
            BodyText.text = currentScriptableObject.TutorialControllerText;
            sprite.style.backgroundImage = new StyleBackground(currentScriptableObject.ControllerImage);
        }

        sprite.style.unityBackgroundImageTintColor = Color.black;
        TutorialAppear();
    }

    //ripped from the UI controller
    public void SetControllerType()
    {
        //If UI is active and Player + Controls are not null
        if (isActive && GameManager.Instance.GetPlayer != null && GameManager.Instance.GetPlayer.controls != null)
        {
            if (GameManager.Instance.GetPlayer.controllerType == ControllerType.KeyboardMouse)
            {
                usingKeyboard = true;
                SetContent();
            }
            else
            {
                usingKeyboard = false;
                SetContent();
            }
        }
    }
}
