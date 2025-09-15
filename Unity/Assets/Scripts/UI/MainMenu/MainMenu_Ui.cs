using Mono.Cecil.Cil;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

// File Created: 12/09/2025
// Author: Daniel Azevedo
// This file will control the UI transitions and the scene loader for the main menu of our game.
// It will have three main buttons, Play, Options and Quit. Play and Options have their own sub menus
// whereas quit closes the application (does not work in editor)
//
// Ver. 0.01: 12/09/2025: Daniel Azevedo
// +Created file, addded transitions from example UI I created.
// 15/09/2025: Daniel Azevedo
// +Added safety features to prevent buttons from being clicked when dim is up
//

public class MainMenu_Ui : MonoBehaviour
{
    //Main Documents
    private UIDocument mainMenuDoc;
    //private StyleSheet styleSheet;

    //VisualElements
    private VisualElement classSelectMenu;
    private VisualElement backgroundDim;
    private VisualElement gameTitle;

    //Buttons
    private Button playButton;
    private Button backButton;
    private Button testButton;

    //
    private List<VisualElement> visualElements = new List<VisualElement>();
    private Dictionary<VisualElement, string> initialState = new Dictionary<VisualElement, string>();
    private Dictionary<VisualElement, string> animatedState = new Dictionary<VisualElement, string>();

    //
    private bool onScreen = true;

    //GameManager
    public GameManager manager;

    void Start()
    {
        //Register Doc
        mainMenuDoc = GetComponent<UIDocument>();

        //Registering Buttons

        playButton = mainMenuDoc.rootVisualElement.Q("Play__button") as Button;
        playButton.RegisterCallback<ClickEvent>(OpenClassSelector);

        backButton = mainMenuDoc.rootVisualElement.Q("Back__button") as Button;
        backButton.RegisterCallback<ClickEvent>(CloseClassSelector);

        testButton = mainMenuDoc.rootVisualElement.Q("class1__button") as Button;
        testButton.RegisterCallback<ClickEvent>(ClassSelect);

        //Registering VisualElements

        classSelectMenu = mainMenuDoc.rootVisualElement.Q("ClassSelect");
        backgroundDim = mainMenuDoc.rootVisualElement.Q("BackgroundDim");
        gameTitle = mainMenuDoc.rootVisualElement.Q("GameTitle");

        AddAnimations();
    }

    private void AddAnimations()
    {
        //Play button animations
        initialState.Add(playButton, "playButtonOnScreen");
        animatedState.Add(playButton, "playButtonOffScreen");
        visualElements.Add(playButton);

        //Background dim animations
        initialState.Add(backgroundDim, "backGroundDimOff");
        animatedState.Add(backgroundDim, "backGroundDimOn");
        visualElements.Add(backgroundDim);

        //Class select animations
        initialState.Add(classSelectMenu, "ClassSelectOffScreen");
        animatedState.Add(classSelectMenu, "ClassSelectOnScreen");
        visualElements.Add(classSelectMenu);

        //Game name animations
        initialState.Add(gameTitle, "gameNameOnScreen");
        animatedState.Add(gameTitle, "gameNameOffScreen");
        visualElements.Add(gameTitle);
    }

    private void OpenClassSelector(ClickEvent evt) //play button
    {
        ToggleOnScreenAnimation();
        //AnimateBackgroundDim();
        //AnimateClassSelector();
        //AnimateGameName();
    }
    private void CloseClassSelector(ClickEvent evt)
    {
        ToggleOnScreenAnimation();
        //AnimateBackgroundDim();
        //AnimateClassSelector();
        //AnimateGameName();
    }

    private void ToggleOnScreenAnimation()
    {
        string addAnimName;
        string removeAnimName;

        foreach (VisualElement visualElement in visualElements)
        {
            if (onScreen)
            {
                addAnimName = animatedState[visualElement];
                removeAnimName = initialState[visualElement];
                visualElement.AddToClassList(addAnimName);
                visualElement.RemoveFromClassList(removeAnimName);
                backgroundDim.pickingMode = PickingMode.Position;
            }
            else
            {
                addAnimName = initialState[visualElement];
                removeAnimName = animatedState[visualElement];
                visualElement.AddToClassList(addAnimName);
                visualElement.RemoveFromClassList(removeAnimName);
                backgroundDim.pickingMode = PickingMode.Ignore;
            }

        }

        onScreen = !onScreen;
    }


    private void AnimateBackgroundDim()
    {
        //Check if its on screen or off screen before animating it
        if (backgroundDim.ClassListContains("backGroundDimOff"))
        {
            backgroundDim.RemoveFromClassList("backGroundDimOff");
            backgroundDim.AddToClassList("backGroundDimOn");
            //Prevents buttons behind dim from being clicked
            backgroundDim.pickingMode = PickingMode.Position;
        }
        else if (backgroundDim.ClassListContains("backGroundDimOn"))
        {
            backgroundDim.RemoveFromClassList("backGroundDimOn");
            backgroundDim.AddToClassList("backGroundDimOff");
            //Allows buttons behind dim from being clicked
            backgroundDim.pickingMode = PickingMode.Ignore;
        }
    }

    private void AnimateClassSelector()
    {
        //Check if its on screen or off screen before animating it
        if (classSelectMenu.ClassListContains("ClassSelectOnScreen"))
        {
            classSelectMenu.RemoveFromClassList("ClassSelectOnScreen");
            classSelectMenu.AddToClassList("ClassSelectOffScreen");
        }
        else if (classSelectMenu.ClassListContains("ClassSelectOffScreen"))
        {
            classSelectMenu.RemoveFromClassList("ClassSelectOffScreen");
            classSelectMenu.AddToClassList("ClassSelectOnScreen");

        }
    }

    private void AnimateGameName()
    {
        if (gameTitle.ClassListContains("gameNameOnScreen"))
        {
            gameTitle.RemoveFromClassList("gameNameOnScreen");
            gameTitle.AddToClassList("gameNameOffScreen");

        }
        else if (gameTitle.ClassListContains("gameNameOffScreen"))
        {
            gameTitle.RemoveFromClassList("gameNameOffScreen");
            gameTitle.AddToClassList("gameNameOnScreen");
        }
    }

    private void ClassSelect(ClickEvent evt) // Scene transition
    {
        SceneTransition();
    }

    private void SceneTransition()
    {
        SceneManager.LoadScene("OutdoorsScene", LoadSceneMode.Single);
    }

    private void QuitButton(ClickEvent evt) //quit button
    {
        Application.Quit();
    }
}


//Referenced videos/files
//https://www.youtube.com/watch?v=bRH73cF38c8
//https://drive.google.com/file/d/1x5nP_OkjZJMyXlCJ8es7J4ITx_L6j9YJ/view
//https://www.youtube.com/watch?v=FhIvEETXr78
