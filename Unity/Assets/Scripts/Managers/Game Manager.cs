#nullable enable
using HonkSettings;
using InstanceTools;
using SavingInterfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using static HonkSceneTools.HonkScenes;


// File Created: 12/09/2025
// Author: Daniel Azevedo
// This file will create and hold information about the player and game that will be passed from scene to scene.
// It will not be deleted at any time until the game is closed.

// Ver. 0.01: 12/09/2025: Daniel Azevedo
// +Created file testing DontDestroyOnLoad()

// Ver. 0.02: 18/09/2025: Michael Vogl
// +Removed default Unity comments
// +Added playerInstance list of player instances and the playerPrefab
// +Wrote EGameState, LoadScene, SetGameState, RespawnCheck and RespawnPlayer
// +Wrote code to start the game and control the state

// Ver. 0.03: 22/09/2025: Michael Vogl
// +Wrote a custom editor to display the Scene variables in the inspector
// +Rewrote the custom editor to display the scene variables in the inspector
// +Wrote the SceneEntry class
// +Rewrote LoadScene()
//
//Ver. 0.04 22/09/2025: F�lix Turgeon
// +Changed player spawn location to level generator start tile.
// +Addded reference to UI controller to allow ui to bind to player once spawned.

//Ver. 0.05 26/09/2025: Michael Vogl
// +Wrote the RuntimeGameSettings struct to store game settings at runtime
// +Added constructor for RuntimeGameSettings, getters and setters which constrain settings within limits
// +Wrote "ReloadSettings()" function to apply the settings, most of which don't exist yet
// +Added argument to ReloadSettings to only set the camera FOV
// +Added coroutine to check if settings need to be modified so that there's nothing running every frame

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

//Ver. 0.13 22/10/2025: Michael Vogl
// + Removed PlayerPrefab and replaced it with HonkInstance.myDefinition.prefab

//Ver. 0.14 23/10/2025: Michael Vogl
// + Replaced "new PlayerInstance()" with SharedTools.CreatePlayerInstance(playerdDefinition)
// + Enabled #nullable for this script

//Ver. 0.15 24/10/2025: Michael Vogl
// + Rewrote the scene loader
// + Removed custom inspector with borked scene loader

//Ver. 0.16 26/10/2025: Michael Vogl
// + Removed debug code for the Game scene, which no longer exists
// + Removed variables and code with no references
// + Removed "player" variable as it was redundant
// + GetPlayer() now returns playerInstance?.honkObject
// + Removed Awake() code, including DontDestroyOnLoad() because this GameObject uses the DontDestroyOnLoad component
// + Added null check to playerInstance respawning code to silence warnings
// + Added second switch statement to SetState for actions we need to perform when leaving the current state, removing the extra if statement afterwards
// + Moved coroutine calls from InitializeLevel into SetState to keep the former function focused to level generation
// + Removed getter for CurrentPlayerClass since there were no references
// + Made currentPlayerClass public so that it's set in the inspector until we hook up the UI
// + Migrated all settings related stuff to SharedMisc.cs in HonkSettings namespace
// + Made playerRespawnLocation private becuase nobody was referencing it from the outside
// + Changed protection level of playerInstance and added a readonly PlayerInstance getter so people don't mess with it
// + GameState was not being set to Main Menu when the scene loaded
// + Moved InitializeNewOverworldMap call to SetState so that it's called when needed
// + Changed GameManager Start() function to run on OnEnable() so that it can run in any scene

//Ver. 0.17 02/11/2025: Filipe Botelho
// + moved availableBiomeList generation from Enabled into ResetBiomeList()

//Ver 0.18 04/11/2025: Patrick McLaren
// + Added Audio Manager

//Ver. 0.19 05/11/2025: Felix Turgeon
// + Added Difficulty Manager

//Ver. 0.20 08/11/2025: Felix Turgeon
// + Added ability to pause and unpause

//Ver 0.21 09/11/2025: Filipe Botelho
// + Updated the debug functionality to make it easier to pick which level and biome to test

//Ver 0.22 16/11/2025: Filipe Botelho
// + changed the way the player get's it's spawn location from Level 

//Ver 0.23 24/11/2025: Felix Turgeon
// + Added call to destroy Overworld map when returning to the main menu

//Ver. 0.24 25/11/2025: Felix Turgeon
// + Added Difficulties to be populated in prefab


//Ver. 0.25 26/11/2025: Felix Turgeon
// + Updated DifficultyManager initialization 

//Ver. 0.25 28/11/2025: Felix Turgeon
// + Initialized gameSettings in Init()

//Ver. 0.26 03/12/2025: Daniel Azevedo
// + setting Brightness settings At the Beginning of Onenabled

// Ver 0.27: 03/12/2025: Felix Turgeon
// + added call to setBrightness in reload game settings

// Ver 0.28: 16/01/2026: Daniel Azevedo
// + Added a zoom level to GM so zoom is persistent between levels
// + Added a tutorial check to stop rerendering tutorials

//Ver. 0.29: 19/01/2026: Patrick McLaren
// + Added functionality to handle the comic panels in loading screens

//Ver. 1.0.0: 23/01/2026: Patrick McLaren
// + Fixed bug where the player could move during the loading screen transition

// Ver 1.0.1: 27/01/2026: Felix Turgeon
// + Updated scene loading logic to accomodate new loading screen

// Ver 1.0.2: 19/01/2026: Felix Turgeon
// +Expanded class to work with ISavable interface

// Ver 1.0.2: 20/01/2026: Felix Turgeon
// +Game now saves when loading new level, and added support to load save file before loading level

// Ver 1.0.3: 23/01/2026: Felix Turgeon
// +Setup to get level data to save

// Ver 1.0.4: 24/01/2026: Felix Turgeon
// +Updated to save level data and Runtime settings

//Enum which tracks the game state

// Ver 1.0.5: 25/01/2026: Felix Turgeon
// +Added proper error handling when loading data

// Ver 1.0.6: 27/01/2026: Felix Turgeon
// +Added support to save the game after switching biomes

// Ver 1.0.7: 27/01/2026: Felix Turgeon
// +Fixed bug where available biomes resets after loading save

// Ver 1.0.8: 31/01/2026: Felix Turgeon
// +Removed references to ComicCutsceneManager as it has been absorbed into LoadingScreenControllerV2

// Ver 1.0.9: 01/02/2026: Daniel Azevedo
// +Added bool for camera animation
// +Added shadow swapping settings

// Ver 0.1.10: 03/02/2026: Felix Turgeon
// +made available biome list public

// Ver 0.1.11: 05/02/2026: Felix Turgeon
// +added call to OnSceneLoaded when game manager is injected
// Ver 0.1.12: 05/02/2026: Aimee Shields
// +Added event manager as member of game manager

// Ver 0.1.13: 08/02/2026: Felix Turgeon
// +Added calls to reset biome list when player gets to main menu

// Ver 0.1.14: 12/02/2026: Daniel Azevedo
// -Removed mentions of different classes

// Ver 0.1.15: 13/02/2026: Felix Turgeon
// -removed calls to load player class

// Ver 0.1.16: 22/02/2026: Felix Turgeon
// +Added references to scoreboard manager + death effect

// Ver 0.1.17: 26/02/2026: Felix Turgeon
// +Added call to destroy player instance if one already exists when creating the player instance
public enum EGameState
{
    None,
    Other,
    MainMenu,
    GameMapGeneration,
    GameInactive,
    GameActive,
    Tutorial
}

public class GameManager : MonoBehaviour, ISavable
{
    [Serializable]
    public struct DebugForceBiome
    {
        [SerializeField] public bool isEnabled;
        [SerializeField] public EBiome biome;
    }

    [SerializeField] public DebugForceBiome bingus;

    public static GameManager Instance { get; private set; }
    public AudioManager audioManager { get; private set; }

    public GraphicsManager graphicsManager { get; private set; }

    public PlayerDefinition playerDefinition;

    private PlayerInstance? playerInstance = null;
    public PlayerInstance? PlayerInstance => playerInstance;

    public RuntimeGameSettings gameSettings = new RuntimeGameSettings();

    public HonkScene? previousScene;
    //Temporary Stuff
    Vector3 playerRespawnLocation = new Vector3(0, 1, 0); //Replace this with the start location when a level is generated

    private EGameState gameState;
    public EGameState GameState { get { return gameState; } set { gameState = value; } }

    //UI
    public GameUIController UI;
    public Options_Ui optionsUI;

    //Tutorials
    public bool inTutorial = false;

    //PlayerController
    public PlayerObject? GetPlayer { get { return playerInstance?.honkObject; } }

    public GameObject LoadingScreenPrefab;
    GameObject LoadingScreen;

    //Camera
    public float ZoomLevel { get { return zoomLevel; } set { zoomLevel = value; } }
    private float zoomLevel = 0.0f;

    [NonSerialized] public bool sceneLoaded = false;
    [NonSerialized] public bool playCameraAnimation;

    //for the Overworld Map and the biome to load

    [SerializeField] public OverworldMapManager overworldMapPrefab;
    public List<EBiome> availableBiomeList = new List<EBiome>();
    public EBiome currentBiome;

    //Difficulty manager
    public DifficultyManager DifficultyManager { get; private set; }
    public List<DifficultyDefinitionScriptableObject> Difficulties;

    //HonkEvent Manager
    public HonkEventManager HonkEventManager { get; private set; }

    //Visual Effects
    public UniversalRenderPipelineAsset universalRenderPipelineAsset;

    //Pausing and unpausing
    //anything should be allowed to access this, but only the manager should modify it
    public bool isPaused { get; private set; }

    //used to signal level generation functions to load or save
    public bool shouldLoadSavedData { get; private set; }
    public bool shouldSaveSavedData { get; private set; }

    protected bool loadLevelOnSceneLoaded = false;
    protected bool loadOverworldOnSceneLoaded = false;
    private Coroutine DeathEffectCoroutine;
    [Header("DEBUG TESTING"), Tooltip("Checkmark will force load biome and level")]
    [SerializeField] bool DEBUG_loadTestLevel = false;// will eventually be removed
    [SerializeField] EBiome DEBUG_biomeForTesting = EBiome.Forest;// will eventually be removed
    [SerializeField] ENodeType DEBUG_LevelTypeForTesting = ENodeType.NormalCombat;// will eventually be removed
    [SerializeField] bool DEBUG_PlayCameraAnimations = false;
    private void OnEnable()
    {
        //Set this instance of the GameManager as the primary
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        gameSettings = new RuntimeGameSettings(false);
        DifficultyManager = GetComponent<DifficultyManager>();
        if (DifficultyManager != null)
        {
            if (Difficulties.Any())
            {
                DifficultyManager.SelectDifficulty(Difficulties.Any(x => x.DifficultyName == "Standard") ? Difficulties.Where(x => x.DifficultyName == "Standard").First() : Difficulties.First());
            }
        }
        //Get Managers
        audioManager = GetComponent<AudioManager>();
        graphicsManager = GetComponent<GraphicsManager>();
        //Event Manager init
        HonkEventManager = GetComponent<HonkEventManager>();

        //Set Settings
        gameSettings.SetBrightness(gameSettings.Brightness);
        gameSettings.SetShadowsSettings(gameSettings.LightShadows);
        //shouldn't be paused, but you never know
        UnpauseGame();

        //Reset Tutorials

        audioManager = GetComponent<AudioManager>();

        //Create the loading screen if it doesn't exist
        if (LoadingScreen == null)
        {
            LoadingScreen = GameObject.Instantiate(LoadingScreenPrefab);
            DontDestroyOnLoad(LoadingScreen);
        }

        //Figure out where the GameManager is starting
        HonkScene currentScene = WhereAreWe(SceneManager.GetActiveScene().buildIndex);
        switch (currentScene._honkScene)
        {
            case (HonkScene.EHonkScene.Intro):
                Debug.Log("Starting GameManager in the Intro Scene...");
                SetGameState(EGameState.Other);
                break;
            case (HonkScene.EHonkScene.Menu):
                Debug.Log("Starting GameManager in the Menu Scene...");
                playCameraAnimation = true;
                ResetBiomeList();
                SetGameState(EGameState.MainMenu);
                break;
            case (HonkScene.EHonkScene.Game):
                Debug.LogWarning("Starting GameManager in the Game Scene instead of the Menu Scene...");

                SetGameState(EGameState.MainMenu);
                inTutorial = false;
                loadOverworldOnSceneLoaded = true;
                playCameraAnimation = false;

                SetGameState(EGameState.GameInactive);
                OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
                break;
            case (HonkScene.EHonkScene.Tutorial):
                SetGameState(EGameState.MainMenu);
                loadLevelOnSceneLoaded = false;
                playCameraAnimation = false;
                inTutorial = true;
                SetGameState(EGameState.GameInactive);
                graphicsManager.InitializeShadows();
                OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);

                EnemyManager enemyManager = GameObject.FindFirstObjectByType<EnemyManager>();
                
                break;
            case (HonkScene.EHonkScene.Nowhere):
                break;
        }
        if (SaveManager.Instance)
        {
            if (SaveManager.Instance.TryLoadData("SettingsData", "GameSettings", out RuntimeGameSettings l_gameSettings))
            {
                gameSettings = l_gameSettings;
                ReloadSettings();
            }
        }

        if (!playCameraAnimation)
            playCameraAnimation = DEBUG_PlayCameraAnimations;
    }

    //Loads the given scene
    public void LoadScene(HonkScene sceneToLoad, bool loadNewMap = false, bool loadSavedData = false, bool SaveBeforeLoad = false, bool SaveAfterLoad = false)
    {
        Debug.Log("LoadScene Called");
        sceneLoaded = false;
        StopDeathEffect();
        Coroutine loadingRoutine = StartCoroutine(LoadSceneAsync(sceneToLoad, loadNewMap, loadSavedData, SaveBeforeLoad, SaveAfterLoad));
    }

    private IEnumerator LoadSceneAsync(HonkScene sceneToLoad, bool loadNewMap = false, bool loadSavedData = false, bool SaveBeforeLoad = false, bool SaveAfterLoad = false)
    {
        Application.backgroundLoadingPriority = ThreadPriority.Low;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Debug.Log("LoadSceneAsync Called");
        if (bingus.isEnabled)
        {
            currentBiome = bingus.biome;
            availableBiomeList.Clear();
            availableBiomeList.Add(bingus.biome);
        }
        LoadingScreen.SetActive(true);

        shouldLoadSavedData = loadSavedData;
        shouldSaveSavedData = SaveAfterLoad;
        if (loadSavedData)
        {
            SaveManager.Instance.TriggerLoadData();
        }
        yield return new WaitForSeconds(.5f);
        if (LoadingScreen.TryGetComponent(out LoadingScreenControllerV2 LSController))
        {
            LSController.EnableLoadingScreen(sceneToLoad == HonkScene.EHonkScene.Menu, (loadNewMap == true && loadSavedData != true));
        }
        yield return new WaitForSeconds(1.0f);

        if (SaveBeforeLoad)
        {
            SaveManager.Instance?.TriggerSaveData(true);
        }

        //settin' up state things and sceneLoaded events 
        if (sceneToLoad == HonkScene.EHonkScene.Menu)
        {
            SetGameState(EGameState.MainMenu);
            GameResourceManager.Instance.ClearObjectPool();
        }
        else if (sceneToLoad == HonkScene.EHonkScene.Game && loadNewMap)
        {
            loadOverworldOnSceneLoaded = true;
            SetGameState(EGameState.GameInactive, loadSavedData);
        }
        else if (sceneToLoad == HonkScene.EHonkScene.Game)
        {
            SetGameState(EGameState.GameInactive, loadSavedData);
        }
        else if (sceneToLoad == HonkScene.EHonkScene.Tutorial)
        {
            inTutorial = true;
            playCameraAnimation = false;
            SetGameState(EGameState.GameInactive);
        }
        AsyncOperation loadingOperation = SceneManager.LoadSceneAsync(sceneToLoad.Index);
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

        //OnSceneLoaded();
    }

    public void OnSceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (bingus.isEnabled)
        {
            currentBiome = bingus.biome;
            availableBiomeList.Clear();
            availableBiomeList.Add(bingus.biome);
        }
        if (loadOverworldOnSceneLoaded)
        {
            InitializeNewOverworldMap();
            loadOverworldOnSceneLoaded = false;
        }
        if (loadLevelOnSceneLoaded)
        {
            InitializeNewLevel();
            loadLevelOnSceneLoaded = false;
        }
        //perform actions here to clean up loading screen
        if (LoadingScreen.TryGetComponent(out LoadingScreenControllerV2 LSController) && LoadingScreen.activeInHierarchy)
        {
            LSController.LoadingComplete();
        }

        if (inTutorial)
        {
            if (EnemyManager.Instance != null)
                EnemyManager.Instance.SpawnTutorialEnemies();
            else
                GameObject.Find("EnemyManager").GetComponent<EnemyManager>().SpawnTutorialEnemies(); 
        }

        graphicsManager.InitializeShadows();
        gameSettings.SetShadowsSettings(gameSettings.LightShadows);
        previousScene = WhereAreWe(SceneManager.GetActiveScene().buildIndex);
    }
    //Function which sets the game state 
    public void SetGameState(EGameState newState, bool ignoreReset = false)
    {
        //Actions performed before leaving previous state
        switch (gameState)
        {
            case (EGameState.MainMenu):
                if (!ignoreReset)
                {
                    ResetPlayerInstance();
                }
                break;
            case (EGameState.GameInactive):
                break;
            case (EGameState.GameActive):
                StopCoroutine(RespawnCheck());
                StopCoroutine(SettingsUpdateCheck());
                break;
        }

        //Actions performed when switching to new state
        switch (newState)
        {
            case (EGameState.MainMenu):
                GameObject map = GameObject.FindFirstObjectByType< OverworldMapManager> ()?.gameObject;
                if (map != null)
                {
                    Destroy(map);
                }
                ResetBiomeList();
                ScorekeeperManager.Instance?.ResetRunData();
                break;
            case (EGameState.GameInactive):
                ReloadSettings();
                if (!inTutorial)
                    loadLevelOnSceneLoaded = true;
                SetGameState(EGameState.GameActive, ignoreReset);
                break;
            case (EGameState.GameActive):
                StartCoroutine(RespawnCheck());
                StartCoroutine(SettingsUpdateCheck());
                break;
        }

        //Finally set the state
        gameState = newState;
    }

    //////////////////////////////////////////////////////////
    ///                    Player Spawning                 ///
    //////////////////////////////////////////////////////////

    //Respawns the player and assigns it a player instance
    public void RespawnPlayer(PlayerInstance playerToRespawn)
    {
        if (playerToRespawn.myDefinition.prefab == null)
        {
            Debug.LogError("PlayerInstance's prefab is null!");
            return;
        }

        PlayerObject newPlayer = Instantiate(playerToRespawn.myDefinition.prefab, playerRespawnLocation, quaternion.identity).GetComponent<PlayerObject>();
        newPlayer.Init(playerToRespawn);

        //Event Timer
        HonkEventManager.TimerActive = true;
        HonkEventManager.ResetLevelTime();

        //UI.OnPlayerSpawned();
        //TODO Make this call init and move OnEnabled Stuff to init
        if (optionsUI)
            optionsUI.enabled = true;
    }

    //Coroutine to check if there are players to respawn. Using this instead of an Update() so that it doesn't check every frame
    IEnumerator RespawnCheck()
    {
        // player now isn't loaded until the loading screen is deactivated
        yield return new WaitUntil(() => LoadingScreen.activeSelf == false);
        if (playerInstance != null && playerInstance.shouldRespawn)
        {
            RespawnPlayer(playerInstance);
        }
    }

    //Creates a new PlayerInstance, overwriting the old one
    public void ResetPlayerInstance()
    {
        if (!playerDefinition)
        {
            Debug.LogError("Failed to Reset Player Instance! playerDefinition was null");
            return;
        }
        if(PlayerInstance != null)
        {
            playerInstance = null;
        }
        playerInstance = SharedTools.CreatePlayerInstance(playerDefinition);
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
        Screen.SetResolution((int)gameSettings.DisplayResolution.x, (int)gameSettings.DisplayResolution.y, gameSettings.DisplayModeBool());
        gameSettings.SetBrightness(gameSettings.Brightness);
        gameSettings.SetShadowsSettings(gameSettings.LightShadows);

        //Set the volume for things
        audioManager.volumeMaster = gameSettings.VolumeMaster;
        audioManager.volumeMusic = gameSettings.VolumeMusic;
        audioManager.volumeSFX = gameSettings.VolumeSFX;
        audioManager.volumeUI = gameSettings.VolumeGameplay;

        //Set accessibility stuff
        //gameSettings.ColourBlindnessMode;
        //gameSettings.HighContrastMode;

        gameSettings.settingsChanged = false;
    }
    //Ver. 0.1
    IEnumerator LoadSceneAsync(HonkScene sceneToLoad)
    {
        AsyncOperation loadSceneAsync = SceneManager.LoadSceneAsync(sceneToLoad.Index);
        while (!loadSceneAsync.isDone)
        {
            //TODO loading screen
            yield return null;//TODO maybe add a yield return new WaitForSeconds(1); so the loading screen doesn't just flash
        }
        Debug.Log(sceneToLoad.Name + " Loaded");

    }
    //Ver. 0.1
    //Initialize or load a New OverworldMap with a biome
    void InitializeNewOverworldMap()
    {
        OverworldMapManager map = GameObject.FindFirstObjectByType<OverworldMapManager>();
        if (map != null)
        {
            if (shouldLoadSavedData) map.LoadAllData();

            currentBiome = (DEBUG_loadTestLevel) ? DEBUG_biomeForTesting : PickBiomeFromAvailableBiomes();
            map.ResetMapToDefault();
            map.SetupMap();
        }
        else
        {
            map = Instantiate(overworldMapPrefab);

            if (!shouldLoadSavedData) ResetBiomeList();
            currentBiome = (DEBUG_loadTestLevel) ? DEBUG_biomeForTesting : PickBiomeFromAvailableBiomes();
            if (!shouldLoadSavedData) map.Init();
            if (shouldLoadSavedData) map.LoadAllData();

        }
        if (shouldSaveSavedData)
        {
            SaveManager.Instance.TriggerSaveData(true);
            shouldSaveSavedData = false;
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

        if(bingus.isEnabled)
        {
            return bingus.biome;
        }

        if (availableBiomeList.Count > 0)
        {
            returnBiome = availableBiomeList[0];
            availableBiomeList.Remove(returnBiome);
        }
        return returnBiome;
    }
    void ResetBiomeList()
    {
        availableBiomeList.Clear();
        foreach (EBiome biome in System.Enum.GetValues(typeof(EBiome)))
        {
            if (biome == EBiome.MAX)
            {
                break;
            }
            availableBiomeList.Add(biome);
        }
    }
    //Ver. 0.1
    //Initialize or load a New OverworldMap with a biome
    void InitializeNewLevel()
    {
        OverworldMapManager map = GameObject.FindFirstObjectByType<OverworldMapManager>();
        if (map != null)
        {
            map.StartNewLevel((DEBUG_loadTestLevel) ? DEBUG_LevelTypeForTesting : ENodeType.MAX);
        }
        else
        {
            Debug.LogError("Level Generation failed! Map was null!");
            return;
        }

        if (playerInstance == null)
        {
            Debug.LogError("Level Generation failed! PlayerInstance was null!");
            return;
        }

        //Ver 0.21
        Level level = GameObject.FindFirstObjectByType<Level>();
        if (level != null)
        {
            playerRespawnLocation = level.GetPlayerSpawnPoint();
        }
        else
        {
            Debug.LogError("get player Respawn Location failed! Could not find Level");
            return;
        }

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
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0.0f;
        HonkEventManager.TimerActive = false;
    }

    public void UnpauseGame()
    {
        isPaused = false;
        Time.timeScale = 1.0f;
        HonkEventManager.TimerActive = true;    
    }
    public void StartDeathEffect()
    {
        if(DeathEffectCoroutine != null)
        {
            StopCoroutine(DeathEffectCoroutine);
        }
        DeathEffectCoroutine = StartCoroutine(DeathEffect());
    }
    protected IEnumerator DeathEffect()
    {
        Volume volumeProfile = GameManager.Instance.GetComponent<Volume>();
        ColorAdjustments col;
        volumeProfile.profile.TryGet<ColorAdjustments>(out col);
        col.saturation.overrideState = true;
        isPaused = true;
        float effectDuration = 1.0f;
        float effectTime = 0.0f;
        while (effectTime <= effectDuration)
        {
            col.saturation.value = Mathf.Lerp(0, -100, effectTime / effectDuration);
            Time.timeScale = Mathf.Lerp(1, 0, effectTime/ effectDuration);
            effectTime += Time.deltaTime;
            yield return null;
        }
        yield return null;
    }
    public void StopDeathEffect()
    {
        if (DeathEffectCoroutine != null)
        {
            StopCoroutine(DeathEffectCoroutine);
        }
        Volume volumeProfile = GameManager.Instance.GetComponent<Volume>();
        ColorAdjustments col;
        volumeProfile.profile.TryGet<ColorAdjustments>(out col);
        col.saturation.value = 0;
        col.saturation.overrideState = false;
        isPaused = false;
        Time.timeScale = 1.0f;
    }
    public void SaveAllData()
    {
        SaveManager.Instance.TrySaveData("SaveData", "RunInProgress", true);
        SaveManager.Instance.TrySaveData("SettingsData", "GameSettings", gameSettings);
        SaveManager.Instance.TrySaveData("SaveData.LevelData", "AvailableBiomeList", availableBiomeList);
        //PlayerInstance isn't a unity object so it doesn't get the message from the SaveManager, so we're passing it along
        playerInstance?.SaveAllData();
    }

    public void LoadAllData()
    {
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "AvailableBiomeList", out List<EBiome> l_availableBiomeList);
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "Biome", out EBiome l_CurrBiome);
        if (l_availableBiomeList != null && l_availableBiomeList.Count > 0)
        {
            availableBiomeList = l_availableBiomeList;
            availableBiomeList = availableBiomeList.Prepend(l_CurrBiome).ToList();
        }
        else
        {
            ResetBiomeList();
        }
        SaveManager.Instance.TryLoadData("SettingsData", "GameSettings", out gameSettings);
        ReloadSettings();
        if (playerInstance == null)
        {
            playerInstance = SharedTools.CreatePlayerInstance(playerDefinition);
        }
        playerInstance.LoadAllData();
    }

    public bool CanPlayerResumeGame()
    {
        if (SaveManager.Instance.TryLoadData("SaveData", "RunInProgress", out bool inProg))
        {
            return inProg;
        }
        else
        {
            return false;
        }
    }
}
#if UNITY_EDITOR
//Custom editor to set up the game manager
[CustomEditor(typeof(GameManager))]
public class GameManagerInspector : Editor
{
}
#endif