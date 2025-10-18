using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static UnityEngine.GraphicsBuffer;

// File Created: 12/09/2025
// Author: Daniel Azevedo
// This file will create and hold information about the player and game that will be passed from scene to scene.
// It will not be delted at any time until the game is closed.
//
// Ver. 0.01: 12/09/2025: Daniel Azevedo
// +Created file testing DontDestroyOnLoad()
//
// Ver. 0.02: 18/09/2025: Michael Vogl
// +Removed default Unity comments
// +Added playerInstance list of player instances and the playerPrefab
// +Wrote EGameState, LoadScene, SetGameState, RespawnCheck and RespawnPlayer
// +Wrote code to start the game and control the state
//
// Ver. 0.03: 22/09/2025: Michael Vogl
// +Wrote a custom editor to display the Scene variables in the inspector
// +Rewrote the custom editor to display the scene variables in the inspector
// +Wrote the SceneEntry class
// +Rewrote LoadScene()
//
//Ver. 0.04 22/09/2025: F�lix Turgeon
// +Changed player spawn location to level generator start tile.
// +Addded reference to UI controller to allow ui to bind to player once spawned.
//
//Ver. 0.05 26/09/2025: Michael Vogl
// +Wrote the RuntimeGameSettings struct to store game settings at runtime
// +Added constructor for RuntimeGameSettings, getters and setters which constrain settings within limits
// +Wrote "ReloadSettings()" function to apply the settings, most of which don't exist yet
// +Added argument to ReloadSettings to only set the camera FOV
// +Added coroutine to check if settings need to be modified so that there's nothing running every frame
//
//Ver. 0.05 29/09/2025: Michael Vogl
// +Changed the respawn position code to a fixed 0.5f Y offset

//Ver. 0.06 29/09/2025: Daniel Azevedo
// +Moved PlayerInput to this gameObject
// +Added a PlayerController to this
// +Added Options UI to this class

//Ver. 0.07 30/09/2025: Daniel Azevedo
// -Removed playerController references
// +Added player and player getter

//Ver. 0.08 06/10/2025: Filipe Botelho
// + null check in player respawn
// + temp fix for RespawnCheck() had to add delay before spawn check

//Ver. 0.09 07/10/2025: Daniel Azevedo
// -Moved GameManager script to a manager folder

//Ver. 0.10 07/10/2025: Filipe Botelho
// + added a default param for LoadScene to initialize a new map
// + InitializeNewOverworldMap to create or load a new game map
// + PickBiomeFromAvailableBiomes to pick from a list of biomes to load
// + moved spawing player logic from SetGameState into InitializeNewLevel to trigger when scene is done loading
// + add LoadSceneAsync for future use
// + overworldMapPrefab for the overworld map
// + availableBiomeList to keep track of available biomes to pick from when generating a new map
// + currentBiome keep track of the current biome

//Ver. 0.11 13/10/2025: Michael Vogl
// + Added call to update the size of the skybox after the level has been generated

//Ver. 0.12 17/10/2025: Felix Turgeon
// + Added loading screen between scene transitions
// + Updated scene loading logic to support new loading screen
// + Full transparency, there's two 1 second waits, just so the loading screen can actually render

//Enum which tracks the game state
public enum EGameState
{
    None,
    Other,
    MainMenu,
    GameInactive,
    GameActive
}

public class GameManager : MonoBehaviour
{
    [SerializeField] public PlayerInstance? playerInstance = null;
    [SerializeField] public GameObject playerPrefab;

    public RuntimeGameSettings gameSettings = new RuntimeGameSettings();

    //Temporary Stuff
    public Vector3 playerRespawnLocation = new Vector3(0, 1, 0); //Replace this with the start location when a level is generated
    public bool temp_alwaysLoadPlayer = false;

    [SerializeField] private EGameState gameState;
    public EGameState GameState { get { return gameState; } set { gameState = value; } }

    //For debugging when the game starts from the game scene
    public bool DEBUG_START_ON_PLAY;
    public bool DEBUG_DONT_DESTROY_GAME_MANAGER;

    [SerializeField] public SceneEntry sceneMainMenu;
    [SerializeField] public SceneEntry sceneGame;

    //UI
    public GameUIController UI;
    public Options_Ui optionsUI;

    //PlayerController
    private PlayerScript player;
    public PlayerScript GetPlayer { get { return player; } }

    //Temp CurrentPlayerClass
    public PlayerClass PlayerClass { get { return currentPlayerClass; } set { currentPlayerClass = value; } }
    private PlayerClass currentPlayerClass;
    
    //for the Overworld Map and the biome to load
    [SerializeField] public OverworldMapHandler overworldMapPrefab;
    List<EBiome> availableBiomeList = new List<EBiome>();
    EBiome currentBiome;

    public GameObject LoadingScreenPrefab;
    private GameObject LoadingScreen;
    private void Start()
    {
        //creating the loading screen if it doesn't exist
        if(LoadingScreen == null)
        {
            LoadingScreen = GameObject.Instantiate(LoadingScreenPrefab);
            DontDestroyOnLoad(LoadingScreen);
        }
        if (!DEBUG_DONT_DESTROY_GAME_MANAGER)
        {

            //This is to remove the second game manager when going into a new scene
            if (DEBUG_START_ON_PLAY && (SceneManager.GetActiveScene().buildIndex == 2))
            {
                Destroy(this.gameObject);
            }
        }

        //If this is checked, it means that we're starting in the Game Scene and we need to set the state as active
        if (DEBUG_START_ON_PLAY && (SceneManager.GetActiveScene().buildIndex == 2 || temp_alwaysLoadPlayer))
        {
            SetGameState(EGameState.GameActive);
        }

        //initialize list with biomes
        if(availableBiomeList.Count<=0)
        {
            foreach (EBiome biome in System.Enum.GetValues(typeof(EBiome)))
            {
                if (biome == EBiome.MAX)
                {
                    break;
                }
                availableBiomeList.Add(biome);
            }
        }
        
    }

    public void Awake()
    {
        if (!DEBUG_DONT_DESTROY_GAME_MANAGER)
        {
            //This is to remove the second game manager when going into a new scene
            if (DEBUG_START_ON_PLAY && (SceneManager.GetActiveScene().buildIndex == 2))
            {
                Destroy(this.gameObject);
                return;
            }
        }
        DontDestroyOnLoad(this.gameObject);
    }
    
    //Loads the given scene
    public void LoadScene(SceneEntry sceneToLoad, bool loadNewMap=false)
    {
        Debug.Log("LoadScene Called");
        LoadingScreen.SetActive(true);
        Coroutine loadingRoutine =  StartCoroutine(LoadSceneAsync(sceneToLoad,loadNewMap));
    }
    private IEnumerator LoadSceneAsync(SceneEntry sceneToLoad, bool loadNewMap = false)
    {
        Debug.Log("LoadSceneAsync Called");
        yield return new WaitForSeconds(1);
        //settin up state things and sceneLoaded events 
        if (sceneToLoad == sceneMainMenu)
        {
            SetGameState(EGameState.MainMenu);
        }
        else if (sceneToLoad == sceneGame && loadNewMap)
        {
            //Initialize new map and level when scene is ready
            SceneManager.sceneLoaded += InitializeNewOverworldMap;
            SetGameState(EGameState.GameInactive);
        }
        else if (sceneToLoad == sceneGame)
        {
            SetGameState(EGameState.GameInactive);
        }
        else
        {

        }

        //setting up async load operation
        AsyncOperation loadingOperation = SceneManager.LoadSceneAsync(sceneToLoad.sceneName);
        LoadingScreenController loadingScreen;
        //assigning async operation to the loading screen progress bar
        if (LoadingScreen.TryGetComponent<LoadingScreenController>(out loadingScreen))
        {
            loadingScreen.SetLoadingOperation(loadingOperation);
        }
        //preventing the scene from starting yet
        loadingOperation.allowSceneActivation = false;

        //with allowSceneActivation off, the progress won't go past 90%, but everything is p much loaded at that point
        while (!loadingOperation.isDone)
        {
            if (loadingOperation.progress >= 0.9f)
            {
        Debug.Log("loadingOperation past 90%");
                //past 90%, can show scene now
                loadingOperation.allowSceneActivation = true;
            }
            yield return null;
        }
        yield return new WaitForSeconds(1);

        OnSceneLoaded();
    }

    public void OnSceneLoaded()
    {
        Debug.Log("OnSceneLoadedCalled");
        //perform actions here to clean up loading screen
        LoadingScreen.SetActive(false);
        
    }
    //Function which sets the game state 
    public void SetGameState(EGameState newState)
    {
        switch (newState)
        {
            case (EGameState.MainMenu):
                if (playerInstance == null)
                {

                }
                break;
            case (EGameState.GameInactive):
                ReloadSettings(true);
                SetGameState(EGameState.GameActive);
                break;
            case (EGameState.GameActive):
                SceneManager.sceneLoaded += InitializeNewLevel;
                break;
        }

        if (gameState == EGameState.GameActive && newState != EGameState.GameActive)
        {
            StopCoroutine(RespawnCheck());
        }

        gameState = newState;
    }

    //////////////////////////////////////////////////////////
    ///                    Player Spawning                 ///
    //////////////////////////////////////////////////////////

    //Respawns the player and assigns it a player instance
    public void RespawnPlayer(PlayerInstance playerToRespawn)
    {
        if (playerPrefab == null)//Ver. 0.08
        {
            return;
        }

        PlayerScript newPlayer = Instantiate(playerPrefab, playerRespawnLocation, quaternion.identity).GetComponent<PlayerScript>();
        newPlayer.Init(playerToRespawn);
        player = newPlayer;

        //UI.OnPlayerSpawned();
        //TODO Make this call init and move OnEnabled Stuff to init
        if (optionsUI != null)
            optionsUI.enabled = true;

        //DEBUG SEE IF THIS CUASES PROBELSM
        playerToRespawn.ShouldRespawn = true;
    }

    //Coroutine to check if there are players to respawn. Using this instead of an Update() so that it doesn't check every frame
    IEnumerator RespawnCheck()
    {
        yield return new WaitForSeconds(1);
        if (playerInstance.ShouldRespawn)
        {
            RespawnPlayer(playerInstance);
        }
    }

    //////////////////////////////////////////////////////////
    ///                   Settings Loading                 ///
    //////////////////////////////////////////////////////////
    //Applies the settings from the current RuntimeGameSettings data stored in gameSettings
    public void ReloadSettings(bool setCameraFOVonly = false)
    {
        //Set the CameraFOV if we're in the game
        if (gameState == EGameState.GameActive || gameState == EGameState.GameInactive)
        {
            Camera.main.fieldOfView = gameSettings.CameraFOV;
        }

        if (setCameraFOVonly)
            return;

        //Set the resolution
        Display.main.SetRenderingResolution(((int)gameSettings.DisplayResolution.x), ((int)gameSettings.DisplayResolution.y));
        Screen.SetResolution(((int)gameSettings.DisplayResolution.x), ((int)gameSettings.DisplayResolution.y), gameSettings.DisplayModeBool());

        //Set the volume for things
        //audioMixerThing = gameSettings.VolumeMusic;
        //audioMixerThing = gameSettings.VolumeGameplay;
        //audioMixerThing = gameSettings.VolumeMusic;

        //Set accessibility stuff
        //gameSettings.ColourBlindnessMode;
        //gameSettings.HighContrastMode;

        gameSettings.settingsChanged = false;
    }
    //Ver. 0.1
    IEnumerator LoadSceneAsync(SceneEntry sceneToLoad)
    {
        AsyncOperation loadSceneAsync = SceneManager.LoadSceneAsync(sceneToLoad.sceneName);
        while (!loadSceneAsync.isDone)
        {
            //TODO loading screen
            yield return null;//TODO maybe add a yield return new WaitForSeconds(1); so the loading screen doesn't just flash
        }
        Debug.Log(sceneToLoad.sceneName + " Loaded");

    }
    //Ver. 0.1
    //Initialize or load a New OverworldMap with a biome
    void InitializeNewOverworldMap(Scene arg0, LoadSceneMode arg1)
    {
        SceneManager.sceneLoaded -= InitializeNewOverworldMap;
        OverworldMapHandler map = GameObject.FindFirstObjectByType<OverworldMapHandler>();
        currentBiome = PickBiomeFromAvailableBiomes();
        
        if (map != null)
        {
            map.LoadNewMap(currentBiome);
        }
        else
        {
            map = Instantiate(overworldMapPrefab);
            map.Init(currentBiome);
        }  
    }
    //Ver. 0.1
    //used to pick from available biomes for map selection
    EBiome PickBiomeFromAvailableBiomes()
    {
        EBiome returnBiome = new EBiome();
        //If we want to randomize the first couple of map biomes
        {
            ////TODO this assums that the last level is StJohn
            //if (availableBiomeList.Count == 1)
            //{
            //    return EBiome.StJohn;
            //}
            ////randomize overworld map excluding last level
            //returnBiome = (EBiome)UnityEngine.Random.Range(0, availableBiomeList.Count);
        }
        if (availableBiomeList.Count > 0)
        {
            returnBiome = availableBiomeList[0];
            availableBiomeList.Remove(returnBiome);
        }
        //return EBiome.StJohn;//TODO FOR TESTING BOSS MAP **REMOVE**
        return returnBiome;
    }
    //Ver. 0.1
    //Initialize or load a New OverworldMap with a biome
    void InitializeNewLevel(Scene arg0, LoadSceneMode arg1)
    {
        SceneManager.sceneLoaded -= InitializeNewLevel;
        OverworldMapHandler map = GameObject.FindFirstObjectByType<OverworldMapHandler>();
        if (map != null)
            map.StartNewLevel();

        if (playerInstance == null)
            playerInstance = new PlayerInstance();

        playerInstance.Init();

        StartCoroutine(SettingsUpdateCheck());

        //get level generator
        GameObject levelGenerator = GameObject.FindGameObjectWithTag("LevelGenerator");
        if (levelGenerator != null)
        {
            playerRespawnLocation = levelGenerator.transform.position;
            playerRespawnLocation.y += 0.5f;//playerPrefab.<BoxCollider>().size.y / 2.0f; 
        }
        //set player spawn
        StartCoroutine(RespawnCheck());

        //Update the skybox
        FindAnyObjectByType<SkyboxManager>().Initialize();
        
    }
    //Coroutine to check if settings need to be reloaded. Using this instead of an Update() so that it doesn't check every frame
    IEnumerator SettingsUpdateCheck()
    {
        while (true)
        {
            if (gameSettings.settingsChanged)
            {
                ReloadSettings();
            }
            yield return new WaitForSeconds(1);
        }
    }
}
#if UNITY_EDITOR
//Custom editor to set up the game manager
[CustomEditor(typeof(GameManager))]
public class GameManagerInspector : Editor
{
    private SerializedProperty serializedGameScene;
    private SerializedProperty serializedMenuScene;

    private void OnEnable()
    {
        //serializedGameScene = serializedObject.FindProperty("sceneGame");
        //serializedMenuScene = serializedObject.FindProperty("sceneMainMenu");
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        //Scene setup
        EditorGUILayout.LabelField("Scene Setup", EditorStyles.editorStyles.headerOne);
        EditorGUILayout.Space();
        /*

        //Serialized object property fields
        serializedObject.Update();
        EditorGUILayout.PropertyField(serializedGameScene.FindPropertyRelative("scene"), new GUIContent("Game Scene"), true);
        EditorGUILayout.PropertyField(serializedMenuScene.FindPropertyRelative("scene"), new GUIContent("Menu Scene"), true);

        serializedObject.ApplyModifiedProperties();

        GameManager myGameManager = (GameManager)target;
        myGameManager.sceneGame.UpdateSceneName();
        myGameManager.sceneMainMenu.UpdateSceneName();

        //Safety checks
        if (myGameManager.sceneGame.Scene() == null)
        {
            EditorGUILayout.HelpBox("No scene has been set for sceneGame!", MessageType.Warning);
        }

        if (myGameManager.sceneMainMenu.Scene() == null)
        {
            EditorGUILayout.HelpBox("No scene has been set for sceneMainMenu!", MessageType.Warning);
        }
        */
    }
}

#endif
//A class to display Scene assets in the inspector because Unity doesn't like that
[System.Serializable]
public class SceneEntry
{
    //[SerializeField] public SceneAsset scene;
    [SerializeField] public string sceneName;

    public Scene Scene()
    {
        return SceneManager.GetSceneByName(sceneName);
    }
}

//A struct to store game settings at runtime
[System.Serializable]
public struct RuntimeGameSettings
{
    //Bool for unapplied changes. When this is checked, the game will apply the settings
    public bool settingsChanged;

    //Constants set before runtime
    [SerializeField] private const float fovMax = 120.0f;
    [SerializeField] private const float fovMin = 50.0f;

    //Enum for application display mode
    [System.Serializable]
    public enum EDisplayMode
    {
        Windowed = 0,
        Borderless = 1,
        Fullscreen = 2
    }

    //Enum for colour blindness filters
    [System.Serializable]
    public enum EColourBlindnessMode
    {
        None,
        Deuteranopia,
        Protanopia,
        Tritanopia,
        Monochromacy
    }

    [SerializeField] private Vector2 displayResolution;
    [SerializeField] private EDisplayMode displayMode;
    [SerializeField] private EColourBlindnessMode colourBlindnessMode;
    [SerializeField] private float cameraFOV;
    [SerializeField] private float volumeMusic;
    [SerializeField] private float volumeSFX;
    [SerializeField] private float volumeGameplay;
    [SerializeField] private bool highContrastMode;

    //Public getters and setters
    public Vector2 DisplayResolution { get { return displayResolution; } set { displayResolution = value; settingsChanged = true; } }
    public EDisplayMode DisplayMode { get { return displayMode; } set { displayMode = value; settingsChanged = true; } }
    public EColourBlindnessMode ColourBlindnessMode { get { return colourBlindnessMode; } set { colourBlindnessMode = value; settingsChanged = true; } }
    public float CameraFOV { get { return cameraFOV; } set { cameraFOV = Mathf.Clamp(value, fovMin, fovMax); settingsChanged = true; } }
    public float VolumeMusic { get { return volumeMusic; } set { volumeMusic = Mathf.Clamp(value, 0.0f, 1.0f); settingsChanged = true; } }
    public float VolumeSFX { get { return volumeSFX; } set { volumeSFX = Mathf.Clamp(value, 0.0f, 1.0f); settingsChanged = true; } }
    public float VolumeGameplay { get { return volumeGameplay; } set { volumeGameplay = Mathf.Clamp(value, 0.0f, 1.0f); settingsChanged = true; } }
    public bool HighContrastMode { get { return highContrastMode; } set { highContrastMode = value; settingsChanged = true; } }

    //Returns DisplayMode as a bool compatible with Screen.SetResolution
    public bool DisplayModeBool()
    {
        switch (displayMode)
        {
            case EDisplayMode.Windowed:
                return false;
            case EDisplayMode.Fullscreen:
                return true;
            case EDisplayMode.Borderless:
                return false;
        }

        return false;
    }

    //Store a public controller mapping, starting with the default
    //public ControllerMappingThing controlMap;

    //Constructor for this
    public RuntimeGameSettings(bool whyCantIHaveAParameterlessStructConstructor = false)
    {
        settingsChanged = false;
        this.displayResolution = new Vector2(Display.main.systemWidth, Display.main.systemHeight);
        this.displayMode = EDisplayMode.Fullscreen;
        this.colourBlindnessMode = EColourBlindnessMode.None;
        this.cameraFOV = 60.0f;
        this.volumeMusic = 0.75f;
        this.volumeSFX = 0.85f;
        this.volumeGameplay = 1.0f;
        this.highContrastMode = false;
    }

    //Another constructor with arguments
    public RuntimeGameSettings(Vector2 defaultResolution = default(Vector2),
        EDisplayMode defaultDisplayMode = EDisplayMode.Windowed,
        float defaultFOV = 60.0f,
        EColourBlindnessMode defaultColourBlindnessMode = EColourBlindnessMode.None,
        float defaultVolumeMusic = 0.75f,
        float defaultVolumeSFX = 0.85f,
        float defaultVolumeGameplay = 1.0f,
        bool defaultHighContrastMode = false)
    {
        settingsChanged = false;
        this.displayResolution = defaultResolution;
        this.displayMode = defaultDisplayMode;
        this.colourBlindnessMode = defaultColourBlindnessMode;
        this.cameraFOV = defaultFOV;
        this.volumeMusic = defaultVolumeMusic;
        this.volumeSFX = defaultVolumeSFX;
        this.volumeGameplay = defaultVolumeGameplay;
        this.highContrastMode = defaultHighContrastMode;
    }
}