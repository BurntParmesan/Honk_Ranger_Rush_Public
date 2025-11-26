using HonkSceneTools;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using AudioEnums;
using System.Linq;

// File Created: 12/09/2025
// Author: Daniel Azevedo
// This file will control the UI transitions and the scene loader for the main menu of our game.
// It will have three main buttons, Play, Options and Quit. Play and Options have their own sub menus
// whereas quit closes the application (does not work in editor)
//
// Ver. 0.01: 12/09/2025: Daniel Azevedo
// +Created file, addded transitions from example UI I created.
//
// 15/09/2025: Daniel Azevedo
// +Added safety features to prevent buttons from being clicked when dim is up
// +Added Quit and Options Animations
//
// 18/09/2025: Michael Vogl
// +Changed the loaded scene to PrototypeScene
//
// 01/10/2025: Filipe Botelho
// + added a extra param to manager.LoadScene(manager.sceneGame,true) to load a new map
//
// 24/10/2025: Michael Vogl
// + Replaced old scene management interface with HonkScenes
//
// 26/10/2025: Michael Vogl
// + Replaced class selection calls to align with new class initialization interface
//
// 1/11/2025: Felix Turgeon
// + Replaced manual ref to game manager with call to instance
//
// 2/11/2025: Filipe Botelho
// + Destory map if found to create a new one in the manager
//
// 12/11/2025: Felix Turgeon
// + Added reference to new options screen
//
// 25/11/2025: Felix Turgeon
// + Added reference to new options screen
public class MainMenu_Ui : MonoBehaviour
{
    //Main Documents
    private UIDocument mainMenuDoc;

    //VisualElements
    private VisualElement classSelectMenu;
    private VisualElement backgroundDim;
    private VisualElement gameTitle;

    //Buttons
    private Button playButton;
    private Button backButton;
    private Button optionsButton;
    private Button quitButton;
    private Button class1Button; //Class 1 selector
    private Button class2Button; //Class 1 selector
    private Button class3Button; //Class 1 selector
    private Button class4Button; //Class 1 selector

    private RadioButton easyButton;
    private RadioButton standardButton;
    private RadioButton hardButton;
    //Lists and Dictionaries
    private List<VisualElement> visualElements = new List<VisualElement>();
    private Dictionary<VisualElement, string> initialState = new Dictionary<VisualElement, string>();
    private Dictionary<VisualElement, string> animatedState = new Dictionary<VisualElement, string>();

    //Variables
    private bool onScreen = true;


    //ScriptableObject
    public PlayerClassScriptableObject DashPreset;
    public PlayerClassScriptableObject ShieldPreset;
    public PlayerClassScriptableObject StealthPreset;
    public PlayerClassScriptableObject ParryPreset;
    //options UI
    private OptionsMenuController OptionsMenuController;

    void Start()
    {
        //Register Doc
        mainMenuDoc = GetComponent<UIDocument>();
        OptionsMenuController = GameObject.FindFirstObjectByType<OptionsMenuController>()?.GetComponent<OptionsMenuController>();

        //Registering Buttons

        playButton = mainMenuDoc.rootVisualElement.Q("Play__button") as Button;
        playButton.RegisterCallback<ClickEvent>(OpenClassSelector);

        backButton = mainMenuDoc.rootVisualElement.Q("Back__button") as Button;
        backButton.RegisterCallback<ClickEvent>(CloseClassSelector);

        class1Button = mainMenuDoc.rootVisualElement.Q("class1__button") as Button;
        class1Button.RegisterCallback<ClickEvent>(Class1Select);

        class2Button = mainMenuDoc.rootVisualElement.Q("class2__button") as Button;
        class2Button.RegisterCallback<ClickEvent>(Class2Select);

        class3Button = mainMenuDoc.rootVisualElement.Q("class3__button") as Button;
        class3Button.RegisterCallback<ClickEvent>(Class3Select);

        class4Button = mainMenuDoc.rootVisualElement.Q("class4__button") as Button;
        class4Button.RegisterCallback<ClickEvent>(Class4Select);

        optionsButton = mainMenuDoc.rootVisualElement.Q("Options__button") as Button;
        optionsButton.RegisterCallback<ClickEvent>(ShowOptionsPanel);

        quitButton = mainMenuDoc.rootVisualElement.Q("Quit__button") as Button;
        quitButton.RegisterCallback<ClickEvent>(QuitGame);

        easyButton= mainMenuDoc.rootVisualElement.Q("EasyButton") as RadioButton;
        easyButton.RegisterCallback<ChangeEvent<bool>>((evt) =>
        {
            if (evt.newValue)
            {
                DifficultyDefinitionScriptableObject diff = GameManager.Instance.Difficulties.Where(x => x.DifficultyName == "Easy").FirstOrDefault();
                if (diff != null)
                {
                    GameManager.Instance.DifficultyManager.SelectDifficulty(diff);
                }
            }
        });
        standardButton= mainMenuDoc.rootVisualElement.Q("StandardButton") as RadioButton;
        standardButton.RegisterCallback<ChangeEvent<bool>>((evt) =>
        {
            if (evt.newValue)
            {
                DifficultyDefinitionScriptableObject diff = GameManager.Instance.Difficulties.Where(x => x.DifficultyName == "Standard").FirstOrDefault();
                if (diff != null)
                {
                    GameManager.Instance.DifficultyManager.SelectDifficulty(diff);
                }
            }
        });
        standardButton.value = true;
        hardButton = mainMenuDoc.rootVisualElement.Q("HardButton") as RadioButton;
        hardButton.RegisterCallback<ChangeEvent<bool>>((evt) =>
        {
            if (evt.newValue)
            {
                DifficultyDefinitionScriptableObject diff = GameManager.Instance.Difficulties.Where(x => x.DifficultyName == "Hard").FirstOrDefault();
                if (diff != null)
                {
                    GameManager.Instance.DifficultyManager.SelectDifficulty(diff);
                }
            }
        });
        //Registering VisualElements

        classSelectMenu = mainMenuDoc.rootVisualElement.Q("ClassSelect");
        backgroundDim = mainMenuDoc.rootVisualElement.Q("BackgroundDim");
        gameTitle = mainMenuDoc.rootVisualElement.Q("GameTitle");

        //Initializing Animations
        AddAnimations();

    }
    //https://www.youtube.com/watch?v=uT6xzj6CWIc
    //https://discussions.unity.com/t/unity-6-collision-improvements-in-vfx-graph/1557951 LOG IN DOWNLAOD THNGS
    private void AddAnimations()
    {
        //Play button animations
        initialState.Add(playButton, "playButtonOnScreen");
        animatedState.Add(playButton, "playButtonOffScreen");
        visualElements.Add(playButton);

        //Options button animations
        initialState.Add(optionsButton, "optionsButtonOnScreen");
        animatedState.Add(optionsButton, "optionsButtonOffScreen");
        visualElements.Add(optionsButton);

        //Quit button animations
        initialState.Add(quitButton, "quitButtonOnScreen");
        animatedState.Add(quitButton, "quitButtonOffScreen");
        visualElements.Add(quitButton);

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
        AudioManager.AudioInstance.StopMusic(true);
        ToggleOnScreenAnimation();
    }
    private void CloseClassSelector(ClickEvent evt)
    {
        ToggleOnScreenAnimation();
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

    private void Class1Select(ClickEvent evt) // Scene transition
    {
        GameManager.Instance.currentPlayerClass = DashPreset;
        SceneTransition();
    }
    private void Class2Select(ClickEvent evt) // Scene transition
    {
        GameManager.Instance.currentPlayerClass = ShieldPreset;
        SceneTransition();
    }
    private void Class3Select(ClickEvent evt) // Scene transition
    {
        GameManager.Instance.currentPlayerClass = StealthPreset;
        SceneTransition();
    }
    private void Class4Select(ClickEvent evt) // Scene transition
    {
        GameManager.Instance.currentPlayerClass = ParryPreset;
        SceneTransition();
    }
    private void ShowOptionsPanel(ClickEvent evt)
    {
        OptionsMenuController.SetActive(true);
    }
    private void SceneTransition()
    {
        //SceneManager.LoadScene("PrototypeScene", LoadSceneMode.Single);
        OverworldMapHandler map = GameObject.FindFirstObjectByType<OverworldMapHandler>();
        if (map != null)
        {
            Destroy(map);
        }
        GameManager.Instance.LoadScene(HonkScenes.Game,true);
    }

    private void QuitGame(ClickEvent evt) //quit button
    {
        Application.Quit();
    }

}

//Referenced videos/files
//https://www.youtube.com/watch?v=bRH73cF38c8
//https://drive.google.com/file/d/1x5nP_OkjZJMyXlCJ8es7J4ITx_L6j9YJ/view
//https://www.youtube.com/watch?v=FhIvEETXr78
