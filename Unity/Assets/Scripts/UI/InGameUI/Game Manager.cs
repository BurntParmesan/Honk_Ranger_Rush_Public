using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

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
// +Added allPlayers list of player instances and the playerPrefab
// +Wrote EGameState, LoadScene, SetGameState, RespawnCheck and RespawnPlayer
// +Wrote code to start the game and control the state
//
// Ver. 0.03: 22/09/2025: Michael Vogl
// +Wrote a custom editor to display the Scene variables in the inspector
// +Rewrote the custom editor to display the scene variables in the inspector
// +Wrote the SceneEntry class
// +Rewrote LoadScene()
//
//Ver. 0.04 22/09/2025: Félix Turgeon
// +Changed player spawn location to level generator start tile.
// +Addded reference to UI controller to allow ui to bind to player once spawned.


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
    public bool temp_alwaysLoadPlayer = false;

    [SerializeField] private EGameState gameState;
    public EGameState GameState { get { return gameState; } set { gameState = value; } }

    public List<PlayerInstance> PlayerList { get { return allPlayers; } }

    //For debugging when the game starts from the game scene
    public bool DEBUG_START_ON_PLAY;

    [SerializeField] public SceneEntry sceneMainMenu;
    [SerializeField] public SceneEntry sceneGame;

    public GameUIController UI;

    public void Start()
    {
        DontDestroyOnLoad(this.gameObject);

        //If this is checked, it means that we're starting in the Game Scene and we need to set the state as active
        if (DEBUG_START_ON_PLAY && (SceneManager.GetActiveScene().buildIndex == 4 || temp_alwaysLoadPlayer))
        {
            SetGameState(EGameState.GameActive);
        }

        allPlayers.Add(new PlayerInstance());
    }

    //Loads the given scene
    public void LoadScene(SceneEntry sceneToLoad)
    {
        if (sceneToLoad == sceneMainMenu)
        {
            SetGameState(EGameState.MainMenu);
        }
        else if (sceneToLoad == sceneGame)
        {
            SetGameState(EGameState.GameActive);
        }
        else
        {

        }

        SceneManager.LoadScene(sceneToLoad.Scene().buildIndex);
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
                //get level generator
                GameObject levelGenerator = GameObject.FindGameObjectWithTag("LevelGenerator");
                if (levelGenerator != null)
                {
                    playerRespawnLocation = levelGenerator.transform.position;
                    playerRespawnLocation.y += playerPrefab.GetComponent<BoxCollider>().size.y / 2.0f;
                }
                //set player spawn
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
        UI.OnPlayerSpawned();
        playerToRespawn.ShouldRespawn = false;

        //Temporary camera targeting 
        CameraController camera = FindFirstObjectByType<CameraController>();
        camera.target = newPlayer.gameObject;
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
    [SerializeField] public string SceneName;
    [SerializeField] private string sceneName;

    public Scene Scene()
    {
        return SceneManager.GetSceneByName(sceneName);
    }

    public void UpdateSceneName()
    {
        if (SceneName != "")
        {
            sceneName = SceneName;
        }
    }
}