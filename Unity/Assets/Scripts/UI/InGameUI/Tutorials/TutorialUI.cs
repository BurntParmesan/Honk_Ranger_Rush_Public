using System;
using System.Collections.Generic;
using Unity.VisualScripting;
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
    private bool tutorialsFinished = false;
    private bool usingKeyboard = true;
    private bool changingTutorial = false;

    private Vector2 startingPosition;
    private UIDocument ControlsUI;
    private VisualElement container;
    private VisualElement bodyContainer;
    private VisualElement sprite;

    private Label TitleText;
    private Label BodyText;

    private Button closeTutorial;

    private TutorialScriptableObject currentScriptableObject;

    private void Start()
    {
        foreach (TutorialScriptableObject obj in gameManager.tutorialScriptableObjects)
        {
            obj.TutorialCompleted = false;
        }
    }

    void OnEnable()
    {
        //Any UI related setup needs to be done within OnEnable, as the UIDocument isn't ready before then.
        try
        {
            gameManager = GameManager.Instance;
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

            SetActive(true);
            SetControllerType();
            SetCurrentObject(GameManager.Instance.tutorialScriptableObjects[0]);
        }

        //foreach (TutorialScriptableObject obj in gameManager.tutorialScriptableObjects)
        //{
        //    if (!obj.TutorialCompleted)
        //        SetActive(true);
        //}
    }
    // Update is called once per frame
    void LateUpdate()
    {
        if (tutorialsFinished)
        {
            DisableUI();
            return;
        }

        if (GameManager.Instance.tutorialScriptableObjects[tutorialIndex].TutorialCompleted && !changingTutorial)
        {
            changingTutorial = true;
            TutorialDisappear();
        }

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

    void IncrementTutorial()
    {
        while (GameManager.Instance.tutorialScriptableObjects[tutorialIndex].TutorialCompleted)
        {
            if (tutorialIndex < GameManager.Instance.tutorialScriptableObjects.Count - 1)
            {
                if (GameManager.Instance.tutorialScriptableObjects[tutorialIndex++].TutorialCompleted)
                    continue;
                else
                    break;
            }
            else
            {
                tutorialsFinished = true;
                Debug.Log("TutorialDone");
                break;
            }
        }
       
        currentScriptableObject = GameManager.Instance.tutorialScriptableObjects[tutorialIndex];
        Invoke("TutorialAppear", 0.1f);
    }

    void TutorialAppear()
    {
        container.RemoveFromClassList("tutorialInvisible");
        container.AddToClassList("tutorialVisible");
        changingTutorial = false;
    }

    void TutorialDisappear()
    {
        if (!tutorialsFinished)
            Invoke("IncrementTutorial", 1.0f);

        container.RemoveFromClassList("tutorialVisible");
        container.AddToClassList("tutorialInvisible");
    }

    void DisableUI()
    {
        Debug.Log("DisabledUI");
        container.RemoveFromClassList("tutorialVisible");
        container.AddToClassList("tutorialInvisible");
        SetActive(false);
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
        //TutorialAppear();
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
