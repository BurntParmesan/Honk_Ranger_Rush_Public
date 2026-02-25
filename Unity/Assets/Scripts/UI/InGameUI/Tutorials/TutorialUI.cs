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

//Ver. 0.0.2 27/01/2026: Felix Turgeon
// + Replaced calls to player object with player input manager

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
    //private VisualElement sprite;

    private Label TitleText;
    private Label BodyText;
    private Label TimesCompleted;

    private Button closeTutorial;

    private TutorialScriptableObject currentScriptableObject;
    private TutorialScriptableObject nextTutorial;

    private void Start()
    {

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
            //sprite = container.Q("TutorialImage");

            TitleText = container.Q<Label>("TitleText");
            BodyText = container.Q<Label>("BodyText");
            TimesCompleted = container.Q<Label>("TimesCompleted");

            SetActive(true);
            SetControllerType();
        }

    }
    // Update is called once per frame
    void LateUpdate()
    {
        if (tutorialsFinished)
        {
            DisableUI();
            Destroy(this);
            return;
        }

        //todo change this to a different way to show turoials (not auto go, swap when the next one gets activated)
        //if (TutorialManager.Instance.tutorials[tutorialIndex].TutorialCompleted && !changingTutorial)
        //{
        //    changingTutorial = true;
        //    TutorialDisappear();
        //}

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

    public void SetActiveTutorial(TutorialScriptableObject tutorial)
    {
        currentScriptableObject = tutorial;
        Invoke("TutorialAppear", 0.1f);
    }

    public void ClearActiveTutorial(TutorialScriptableObject tutorial)
    {
        currentScriptableObject.IsActive = false;
        TutorialDisappear();
    }
    void IncrementTutorial()
    {
        //while (TutorialManager.Instance.tutorials[tutorialIndex].TutorialCompleted)
        //{
        //    if (tutorialIndex < GameManager.Instance.tutorials.Count - 1)
        //    {
        //        if (GameManager.Instance.tutorials[tutorialIndex++].TutorialCompleted)
        //            continue;
        //        else
        //            break;
        //    }
        //    else
        //    {
        //        tutorialsFinished = true;
        //        Debug.Log("TutorialDone");
        //        break;
        //    }
        //}

        //currentScriptableObject = GameManager.Instance.tutorials[tutorialIndex];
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

        if (currentScriptableObject.InputActionTexts.Count <= 1)
        {
            string keyBind = GetKeybind(currentScriptableObject.InputActionTexts[0]);

            if (usingKeyboard)
            {
                BodyText.text = string.Format(currentScriptableObject.TutorialKeyboardText, keyBind);
            }
            else
            {
                BodyText.text = string.Format(currentScriptableObject.TutorialControllerText, keyBind);
            }
        }
        else if (currentScriptableObject.InputActionTexts.Count == 2)
        {
            string keyBind = GetKeybind(currentScriptableObject.InputActionTexts[0]);
            string keyBind2 = GetKeybind(currentScriptableObject.InputActionTexts[1]);

            if (usingKeyboard)
            {
                BodyText.text = string.Format(currentScriptableObject.TutorialKeyboardText, keyBind, keyBind2);
            }
            else
            {
                BodyText.text = string.Format(currentScriptableObject.TutorialControllerText, keyBind, keyBind2);
            }

        }
        UpdateTimesCompleted();
        //sprite.style.unityBackgroundImageTintColor = Color.black;
    }

    public void UpdateTimesCompleted()
    {
        if (currentScriptableObject.TimesRepeated == 0 && currentScriptableObject.TimesToRepeat == 0)
        {
            TimesCompleted.text = "";
        }
        else
        {
            TimesCompleted.text = (currentScriptableObject.TimesRepeated + " / " + currentScriptableObject.TimesToRepeat);
        }
    }

    public string GetKeybind(string inputAction)
    {
        if (inputAction == "")
            return "";


        var controls = PlayerInputManager.Instance.controls;
        var InteractAction = controls.asset[inputAction];
        var bindingIndex = InteractAction.GetBindingIndex(InputBinding.MaskByGroup(PlayerInputManager.Instance.controllerType.ToString()));
        if (InteractAction != null)
        {
            string deviceLayout = "";
            string controlPath = "";
            var bindingStr = InteractAction.GetBindingDisplayString(bindingIndex, out deviceLayout, out controlPath);
            if (controlPath != null)
            {
                string text = $"<sprite name=\"{controlPath}\" tint=1>";
                return text;
            }
        }
        return "";
    }

    //ripped from the UI controller
    public void SetControllerType()
    {
        //If UI is active and Player + Controls are not null
        if (isActive && GameManager.Instance.GetPlayer != null && PlayerInputManager.Instance.controls != null)
        {
            if (PlayerInputManager.Instance.controllerType == ControllerType.KeyboardMouse)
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

