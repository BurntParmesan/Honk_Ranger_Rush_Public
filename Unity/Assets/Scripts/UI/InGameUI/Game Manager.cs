using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

// File Created: 12/09/2025
// Author: Daniel Azevedo
// This file will create and hold information about the player and game that will be passed from scene to scene.
// It will not be delted at any time until the game is closed.
// 
//
// Ver. 0.01: 12/09/2025: Daniel Azevedo
// +Created file testing DontDestroyOnLoad()
//
//
// Ver. 0.02: 18/09/2025: Michael Vogl
// +Removed default Unity comments
// +Added allPlayers list of player instances and the playerPrefab
// +Wrote EGameState, LoadScene, SetGameState, RespawnCheck and RespawnPlayer
// +Wrote code to start the game and control the state
//
// Ver. 0.03: 22/09/2025: Michael Vogl
// +Wrote a custom editor to display the Scene variables in the inspector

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
    [SerializeField] public List<PlayerInstance> allPlayers = new List<PlayerInstance>();
    [SerializeField] public GameObject playerPrefab;

    //Temporary Stuff
    public Vector3 playerRespawnLocation = new Vector3(0, 1, 0); //Replace this with the start location when a level is generated

    [SerializeField] private EGameState gameState;
    public EGameState GameState { get { return gameState; } set { gameState = value; } }

    public List<PlayerInstance> PlayerList { get { return allPlayers; } }

    //For debugging when the game starts from the game scene
    public bool DEBUG_START_ON_PLAY;

    [SerializeField][HideInInspector] public Object sceneMainMenu;
    [SerializeField][HideInInspector] public Object sceneGame;

    public void Start()
    {
        DontDestroyOnLoad(this.gameObject);

        //If this is checked, it means that we're starting in the Game Scene and we need to set the state as active
        if (DEBUG_START_ON_PLAY && SceneManager.GetActiveScene().buildIndex == 3)
        {
            SetGameState(EGameState.GameActive);
        }

        allPlayers.Add(new PlayerInstance());
    }

    //Loads the given scene
    public void LoadScene(Scene sceneToLoad)
    {
        SceneManager.LoadScene(sceneToLoad.buildIndex);

        /* Scene List Build Index
         * 0: Intro
         * 1: Title
         * 2: Main Menu
         * 3: Game
         *                       */

        switch (sceneToLoad.buildIndex)
        {
            case 0:
                break;
            case 1:
                break;
            case 2:
                SetGameState(EGameState.MainMenu);
                break;
            case 3:
                SetGameState(EGameState.GameActive);
                break;
        }
    }

    //Function which sets the game state 
    public void SetGameState(EGameState newState)
    {
        switch (newState)
        {
            case (EGameState.MainMenu):
                break;
            case (EGameState.GameInactive):
                break;
            case (EGameState.GameActive):
                StartCoroutine(RespawnCheck());
                break;
        }

        if (gameState == EGameState.GameActive && newState != EGameState.GameActive)
        {
            StopCoroutine(RespawnCheck());
        }

        gameState = newState;
    }

    //Respawns the player and assigns it a player instance
    public void RespawnPlayer(PlayerInstance playerToRespawn)
    {
        PlayerScript newPlayer = Instantiate(playerPrefab, playerRespawnLocation, quaternion.identity).GetComponent<PlayerScript>();
        newPlayer.Init(playerToRespawn);
        playerToRespawn.ShouldRespawn = false;
    }

    //Coroutine to check if there are players to respawn. Using this instead of an Update() so that it doesn't check every frame
    IEnumerator RespawnCheck()
    {
        while (true)
        {
            foreach (PlayerInstance player in PlayerList)
            {
                if (player.ShouldRespawn)
                {
                    RespawnPlayer(player);
                }
            }
            yield return new WaitForSeconds(1);
        }
    }
}

[CustomEditor(typeof(GameManager))]
public class GameManagerInspector : Editor
{
    private SerializedProperty serializedGameScene;
    private SerializedProperty serializedMenuScene;
    
    public void OnEnable()
    {
        serializedGameScene = serializedObject.FindProperty("sceneGame");
        serializedMenuScene = serializedObject.FindProperty("sceneMainMenu");
    }

    public override void OnInspectorGUI()
    {
        GameManager myGameManager = target as GameManager;
        DrawDefaultInspector();

        //Header
        EditorGUILayout.LabelField("Scene Setup", EditorStyles.editorStyles.headerOne);
        EditorGUILayout.Space();

        //Set the game scene in the inspector
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.PrefixLabel("Game Scene");
        myGameManager.sceneGame = EditorGUILayout.ObjectField(myGameManager.sceneGame, typeof(Object), true);
        EditorGUILayout.EndHorizontal();

        //Safety checks
        if (myGameManager.sceneGame == null)
        {
            EditorGUILayout.HelpBox("No scene has been set for gameScene!", MessageType.Warning);
        }
        else if (myGameManager.sceneGame !is Scene)
        {
            EditorGUILayout.HelpBox("This thing isn't a scene!", MessageType.Error);
        }

        //Set the main menu scene in the inspector
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.PrefixLabel("Main Menu Scene");
        myGameManager.sceneMainMenu = EditorGUILayout.ObjectField(myGameManager.sceneMainMenu, typeof(Object), true);
        EditorGUILayout.EndHorizontal();

        //Safety checks
        if (myGameManager.sceneMainMenu == null)
        {
            EditorGUILayout.HelpBox("No scene has been set for sceneMainMenu!", MessageType.Warning);
        }
        else if (myGameManager.sceneMainMenu !is Scene)
        {
            EditorGUILayout.HelpBox("This thing isn't a scene!", MessageType.Error);
        }
    }
}