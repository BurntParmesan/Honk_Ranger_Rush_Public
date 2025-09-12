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
//

public class MainMenu_Ui : MonoBehaviour
{
    //Main Documents
    private UIDocument mainMenuDoc;

    //VisualElements
    private VisualElement ClassSelectMenu;

    //Buttons
    private Button playButton;
    private Button backButton;
    private Button testButton;

    void Start()
    {
        mainMenuDoc = GetComponent<UIDocument>();

        playButton = mainMenuDoc.rootVisualElement.Q("Play__button") as Button;
        playButton.RegisterCallback<ClickEvent>(OpenClassSelector);

        backButton = mainMenuDoc.rootVisualElement.Q("Back__button") as Button;
        backButton.RegisterCallback<ClickEvent>(CloseClassSelector);

        testButton = mainMenuDoc.rootVisualElement.Q("class1__button") as Button;
        testButton.RegisterCallback<ClickEvent>(ClassSelect);

        ClassSelectMenu = mainMenuDoc.rootVisualElement.Q("ClassSelect");
    }
    private void OpenClassSelector(ClickEvent evt) //play button
    {
        if (ClassSelectMenu.ClassListContains("ClassSelectOffScreen"))
        {
            ClassSelectMenu.RemoveFromClassList("ClassSelectOffScreen");
            ClassSelectMenu.AddToClassList("ClassSelectOnScreen");
        }
    }

    private void CloseClassSelector(ClickEvent evt)
    {
        if (ClassSelectMenu.ClassListContains("ClassSelectOnScreen"))
        {
            ClassSelectMenu.RemoveFromClassList("ClassSelectOnScreen");
            ClassSelectMenu.AddToClassList("ClassSelectOffScreen");
        }
    }

    private void ClassSelect(ClickEvent evt) // Scene transition
    {
        SceneTransition();
    }

    private void SceneTransition()
    {
        Debug.Log("ChangeScene");
        SceneManager.LoadScene("Game", LoadSceneMode.Single);
    }

    private void QuitButton(ClickEvent evt) //quit button
    {
        Application.Quit();
    }
    void Update()
    {

    }

}


//Referenced videos/files
//https://www.youtube.com/watch?v=bRH73cF38c8
//https://drive.google.com/file/d/1x5nP_OkjZJMyXlCJ8es7J4ITx_L6j9YJ/view
//https://www.youtube.com/watch?v=FhIvEETXr78
