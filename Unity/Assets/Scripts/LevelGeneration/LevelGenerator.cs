using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI.Table;
// File created: 12/09/2025
// Author: Samuel Hogan
// This script is responsible for creating the level by algorythmically generating the blocks
// of which the level will consist
// 
// Ver. 0.01: 12/09/2025: Samuel Hogan
// + barebones level generation architecture
//
// Ver. 0.02: 18/09/2025: Samuel Hogan
// + Straight block prefab is in place and can now generate a straight line level of any length (within reason)
//
// Ver. 0.03: 19/09/2025: Samuel Hogan
// + added numberOfBlocks public int to test different level lengths more quickly
// + added block scale options
//
// Ver. 0.04: 20/09/2025: Samuel Hogan
// - removed StraightBlockPrefab
// + reworked prefab to use a LevelBlockSelector component, the intent was to make the prefab less clunky
//
// Ver. 0.05: 21/09/2025: Samuel Hogan
// + added "snake" level generation
//
// Ver. 0.06: 22/09/2025: Samuel Hogan
// + fixed straight line generation due to changes to functionality while making snake level generator
//
// Ver. 0.07: 22/09/2025: Samuel Hogan
// + fixed rotation on Exit block
//
// Ver. 0.08: 23/09/2025: Samuel Hogan
// + added level as member variable
// + added comments for clarity
// + fixed exit rotation
//
// Ver. 0.09: 26/09/2025: Samuel Hogan
// + Modified level bahaviour to instantiate a gameobject as opposed to a member variable
// + Added NavMesh baking functionality
// + Added error catch for LevelBlockSelector in case it's empty
//
// Ver. 0.10: 29/09/2025: Samuel Hogan
// + Added FavourNorth member variable to make the level generally generate in the northern direction (positive z)
//
// Ver. 0.11: 02/10/2025: Samuel Hogan
// + added null check to isGenerated test, how isGenerated got here still unclear
// + replaced all instances of "block" with "tile"
//
// Ver. 0.12: 05/10/2025: Samuel Hogan
// + restructured member variables
// + renamed GenerateSnakeLevel to GenerateLevel and removed arguments
// + replaced all use of "length" in GenerateLevel with "m_numberOfTiles"
// + level length and number of turns are now randomized
// + changed GenerateLevel from bool to int and created error codes
// - removed straight level generation
//
// Ver. 0.13: 06/10/2025: Samuel Hogan
// + Implemented scriptable object checking
//
// Ver. 0.14: 07/10/2025: Samuel Hogan
// - Removed LevelParameters struct
//
// Ver. 0.15: 07/10/2025: Samuel Hogan
// + began new repo branch
// + added error notification for if level randomization iteration occurs 50 or more times along with displaying parameters that caused it
// + changed check for if tile being checked is the last in the list to detect correctly that it is the last tile, moved check to an
// else if statement after checking if it is the first in the series
//
// Ver. 0.16: 08/10/2025: Filipe Botelho
// + Init function that takes in the node type and uses SelectLevelDataScriptableObject to pull the matching SO
// + moved spawn Enemies logic into it's own function
//
// Ver. 0.17: 08/10/2025: Filipe Botelho
// + added currentBiome var to keep track of currently used biome
// + added EBiome param to TileSelector.ChooseLevelTilePrefab(path[i], currentBiome, orientation).GetComponent<LevelTile>();
//
// Ver. 0.18: 08/10/2025: Filipe Botelho
// + force the entrance tile to open to the north
//
// Ver. 0.19: 12/10/2025: Samuel Hogan
// + Added basic branch generation *NOTE: IT WAS NOT COMPLETED*
//
// Ver. 0.20: 15/10/2025: Filipe Botelho
// + GenerateBossLevel, SelectBossRoomDataScriptableObject,spawnBoss,CalculatePrefabSize all added to generate the boss level
//
// Ver. 0.21: 15/10/2025: Samuel Hogan
// + Fixed and restructured Level Generation, now uses multiple funcitons
// + Implemented straight line branches generating from critical path
// - removed vast swathes of commented out code
//
// Ver. 0.22: 16/10/2025: Samuel Hogan
// + minor bug fixes
// + corrected logic for arguments send to levelTile.GetOpenJoint function when choosing branch locations
//
// Ver. 0.23: 16/10/2025: Filipe Botelho
// + removed public from memeber variables to ensure we are using the SO data
// + added m_minBranchLength = levelData.minBranchLength m_maxBranchLength = levelData.maxBranchLength
// + added init to on start for temp_generateSnakeLevelOnStart
// + added current biome to tile
// + moved IncrementTile after the tile is added to the list to fix the position of the exit tile
// + added && success to add the exit tile
// + fixed the create boss room to just pass the tile to ChooseLevelTilePrefab
//
// Ver 0.24: 17/10/2025: Samuel Hogan
// + Added safety catches in case of infinite loop
// + Changed CacheCriticalPath() function from a void to a bool
//
// Ver. 0.25: 18/10/2025: Filipe Botelho
// + GenerateRestLevel will generate the restroom
// + Instantiate terrain depending on the level
//
// Ver. 0.26: 20/10/2025: Samuel Hogan
// + Fixed bug where corners did not cache themselves properly
//
// Ver. 0.27: 27/10/2025: Samuel Hogan
// + Implemented turning branches
//
// Ver. 0.28: 29/10/2025: Samuel Hogan
// + Changed "Branch" struct name to "SBranch"
// + Changed "LevelTypes" struct name to "SLevelTypes"
//
// Ver. 0.29: 21/10/2025: Filipe Botelho
// + CreateWindStreamTrailForCriticalPath will create splines that run along the critical path and create a wind stream pointing to the exit
// + CreateCriticalPathRoad will create a path along the critical path the create a road leading to the exit
// + moved most of the structs into the class because they are not doing used in anyother class
// + OnTriggerEnter OnTriggerStay used to turn off the trail on the wind streams ones it reaches the exit tile
// + created a struct for all the prefabs needed for level gen to make the inspector easier to use
// + added a terrain prefab to the levelData SO
//
// Ver. 0.3: 27/10/2025: Filipe Botelho
// + m_tileScale change to vector3, will be set by the SO
// + call to m_terrainGenerator
//

// Ver. 0.31: 02/11/2025: Samuel Hogan
// + Added GenerateMidLevelRoom function, began adding mid level room generation logic
//
// Ver 0.32: 03/11/2025: Samuel Hogan
// + Filled in GenerateMidLevelRoom, yet to test
// + added null check for levelData, only gets new data if it does not have a levelData set already
// + added UnityEngine. before each instance of Random.Range as they suddenly became ambiguous
//
// Ver. 0.33: 04/11/2025: Samuel Hogan
// + fixed MidLevelRoomGeneration so that TileJointTypes are being set appropriately for boundary creation
// + changed ShuffleBoolDeck(...) function to ShuffleBranchBoolDeck(...)
//
// Ver. 0.34: 06/11/2025: Samuel Hogan
// + Fixed room generation location so rooms can no longer generate adjacent to paths exclusively on one side,
//      now rooms can only generate from tiles that already exist, not next to them
// + Fixed a bug that caused path to have boundaries where there shouldn't be
//
// Ver. 0.35: 06/11/25: Felix Turgeon
// + Added new ApplyDifficultyModifiers function that modifies the weights of level generation parameters based on the current difficulty
//
// Ver. 0.36: 06/11/25: Felix Turgeon
// + Updated ApplyDifficultyModifiers to properly apply modifiers
//
// Ver. 0.37: 07/11/2025: Samuel Hogan
// - Removed some commented code that was no longer needed
//
// Ver. 0.38: 08/11/2025: Filipe Botelho
// + added SpawnEnemies(); to GenerateBossLevel
// + added m_terrainGenerator.yTerrainPOS to adjust the terrain based on the biome
// + added some logic in GenerateBossLevel to generate the room for the tundra boss level
// + Updated the debug functionality of level gen to make it easier to pick which level and biome to test
//
// Ver. 0.39: 10/11/2025: Samuel Hogan
// - removed some unneeded comments
//
// Ver. 0.40: 11/11/2025: Filipe Botelho
// +  call to m_terrainGenerator.CreateInitalTerrain to initialize terrain hightMap for elevated tiles
//
// Ver. 0.39: 11/11/2025: Samuel Hogan
// + fixed arguments passed into CreateInitalTerrain() and size of 2D float array
//
// Ver. 0.40: 16/11/2025: Filipe Botelho
// + fixed the order of Tile generation terrain generations and positioning 
// + fixed windstream y position
// 
// Ver. 0.41: 28/11/2025: Thomas Rozon
// + Removed redundant SpawnEnemy() calls
//
// Ver. 0.42: 29/11/2025: Filipe Botelho
// + Added setter for player spawn point for boss level
// + Added STileGeneratorOptions for more customisation of level tiles
// + Added SRestRoomPrefabs to place assets needed for rest room levels
//
// Ver. 0.43: 30/11/2025: Samuel Hogan
// + Fixed a bug where an East side was being set when a West side should have been set

// Ver. 0.44: 16/01/2026: Samuel Hogan
// + Increased the area in which an Entrance or Exit Tile can be present that will prevent a room from generating
//
// Ver. 1.0.1: 23/01/2026: Samuel Hogan
// + Implemented simple safety check for if m_minBranchCount is less than or equal to 0, sets it to 1 if so
// + Implemented simple safety check for if m_maxBranchCound is less than m_minBranchCount, sets max to be equal to min if so
//
// Ver. 1.0.2: 23/01/2026: Samuel Hogan
// + Added CheckParameters() method to streamline variable safety checking
//
// Ver. 1.1.1: 23/01/2026: Samuel Hogan
// + Levels should now always generate with at least one branch as long as allowBranchlessLevels is set to false
//
// Ver. 1.1.2: 24/02/2026: Felix Turgeon
// + WIP: began working on Elite node generation.
//
// Ver. 1.1.3: 25/02/2026: Felix Turgeon
// + Bugfixes with elite level generation, and added reward at end of elite level
//
// Ver 1.1.4: 11/03/2026: Felix Turgeon
// + Added final boss level type and fixed bugs
//
// Ver. 1.1.5: 22/03/2026: Samuel Hogan
// + Added option to set the randomaization seed, only used for debugging, only code side, search for "DEBUGSEED"
//
// Ver. 1.1.6: 23/03/2026: Samuel Hogan
// + Added debugSeed public int, if -1, will use random seed, otherwise will use the set seed, only in unity editor.
//
//
// Ver 0.1.7: 23/03/2026: Felix Turgeon
// + set elite node rooms to a fixed size
//
// Ver 0.1.5: 25/03/2026: Filipe Botelho
// + fix for generating the correct biome entrance tile for rest, boss and elite levels
//
// Ver 0.1.6: 02/04/2026: Filipe Botelho
// + fix rotation of exit billboard in restrooms

public struct SBranch
{
    public bool isCriticalPath;
    public List<bool> turns;
    public List<bool> branchPositions;
    public List<LevelTile> tiles;
}
public class LevelGenerator : MonoBehaviour
{
    //data for the node type and the SO LevelData
    [System.Serializable]
    struct SLevelTypes
    {
        public ENodeType nodeType;
        public LevelData levelData;
    }
    [System.Serializable]
    struct SWindStreamData
    {
        public GameObject windStreamPrefab;
        public float speed;
        public SplineAnimate splineAnimate;
    }
    [System.Serializable]
    struct SRestRoomPrefabs
    {
        public EBiome biome;
        public GameObject RestRoomSign;
        public GameObject RestRoomBridge;
        public GameObject ExitLevelPrefab;
    }

    [SerializeField] bool enableWindStream = true;
    [SerializeField] GameObject windStreamPrefab;

    public int debugSeed = -1;

    public LevelData levelData;

    [SerializeField] List<SRestRoomPrefabs> restRoomPrefabList = new List<SRestRoomPrefabs>();
    [SerializeField] List<SLevelTypes> levelTypesList = new List<SLevelTypes>();
    [SerializeField] TerrainGenerator m_terrainGenerator;

    uint m_minTileCount;
    uint m_maxTileCount;

    uint m_minTurnCount;
    uint m_maxTurnCount;

    uint m_minBranchCount;
    uint m_maxBranchCount;

    uint m_minBranchLength;
    uint m_maxBranchLength;

    uint m_minBranchTurnCount;
    uint m_maxBranchTurnCount;

    uint m_minBranchDepth;
    uint m_maxBranchDepth;

    uint m_minMidLevelRoomCount;
    uint m_maxMidLevelRoomCount;

    uint m_minRoomWidth;
    uint m_maxRoomWidth;

    uint m_minRoomLength;
    uint m_maxRoomLength;

    uint m_difficulty;
    Vector3 m_tileScale;
    EBiome currentBiome;
    ENodeType currentLevelType;

    public int m_numberOfTiles;
    public int m_numberOfTurns;
    public int m_numberOfBranches;
    public int m_numberOfRooms;
    public GameObject levelPrefab;
    public GameObject eliteRoomePrefab;
    public float favourNorth = 0.5f; // value from 0 to 1, represents the percent chance of a corner turning to the north

    [Header("DEBUG TESTING"), Tooltip("Checkmark will force load biome and level")]
    [SerializeField] bool DEBUG_loadTestLevel = false;
    [SerializeField] EBiome DEBUG_biomeForTesting = EBiome.Forest;// will eventually be removed
    [SerializeField] ENodeType DEBUG_LevelTypeForTesting = ENodeType.NormalCombat;// will eventually be removed
    //public bool temp_generateSnakeLevelOnStart = false; // will eventually be removed
    //[SerializeField] bool temp_generateRestRoomOnStart = false; // will eventually be removed
    //[SerializeField] bool temp_generateBossRoomOnStart = false; // will eventually be removed
    [SerializeField] bool DEBUG_loadInitialTerrain = false;
    public bool DebugLogPath = false; // used for displaying path info
    public bool DebugLogCacheAttempts = false;
    public bool DebugLogRoomGen = false;

    public bool allowBranchlessLevels = false;

    bool isGenerated = false;
    [SerializeField] ItemDefinition EliteNodeRewardScroll;
    public void Init(ENodeType nodeType, EBiome biome)
    {
#if UNITY_EDITOR
        if(debugSeed != -1)
        {
            // DEBUGSEED (23 is good)
            UnityEngine.Random.InitState(debugSeed);
        }
#endif

        if (levelData == null) // only if levelData has not already been set, this needs to be here for the time being
        {
            levelData = SelectLevelDataScriptableObject(nodeType);
        }
        currentLevelType = nodeType;
        currentBiome = biome;
        if (levelData != null)
        {
            m_tileScale = levelData.tileScale;

            m_minTileCount = levelData.minTileCount;
            m_maxTileCount = levelData.maxTileCount;

            m_minTurnCount = levelData.minTurnCount;
            m_maxTurnCount = levelData.maxTurnCount;

            m_minBranchCount = levelData.minBranchCount;
            m_maxBranchCount = levelData.maxBranchCount;

            m_minBranchTurnCount = levelData.minBranchTurnCount;
            m_maxBranchTurnCount = levelData.maxBranchTurnCount;

            m_minBranchDepth = levelData.minBranchDepth;
            m_maxBranchDepth = levelData.maxBranchDepth;

            m_minBranchLength = levelData.minBranchLength;
            m_maxBranchLength = levelData.maxBranchLength;

            m_minMidLevelRoomCount = levelData.minMidLevelRoomCount;
            m_maxMidLevelRoomCount = levelData.maxMidLevelRoomCount;

            m_minRoomWidth = levelData.minRoomWidth;
            m_maxRoomWidth = levelData.maxRoomWidth;

            m_minRoomLength = levelData.minRoomLength;
            m_maxRoomLength = levelData.maxRoomLength;

            ApplyDifficultyModifiers();
        }
    }

    LevelData SelectLevelDataScriptableObject(ENodeType nodeType)
    {
        foreach (var data in levelTypesList)
        {
            if (data.nodeType == nodeType)
            {
                return data.levelData;
            }
        }
        return null;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (DEBUG_loadTestLevel)
        {
            Init(DEBUG_LevelTypeForTesting, DEBUG_biomeForTesting);
            GenerateLevel();
        }
    }
    public void SpawnEnemies()
    {
        ////TODO spawn enemies bassed on node type and difficulty
        EnemyManager enemyManager = GameObject.FindFirstObjectByType<EnemyManager>();
        if (enemyManager != null)
        {
            enemyManager.SpawnEnemies(currentLevelType, currentBiome);
        }
    }

    public void GenerateTasks()
    {
        // TODO taskList.GenerateTasks(currentLevelType, currentBiome);
    }

    public void AdjustParametersByDifficulty()
    {
        ////Debug.Log("Level Parameters would be adjusted based on dynamic difficulty level");
    }

    public int GenerateLevel()
    {
        switch (currentLevelType)
        {
            case ENodeType.NormalCombat:
                return GenerateNormalCombatLevel();
            case ENodeType.EliteCombat:
                return GenerateEliteLevel();
            case ENodeType.Rest:
                return GenerateRestLevel();
            case ENodeType.TimeTrial:
                return GenerateNormalCombatLevel();//TODO switch to TimeTrial
            case ENodeType.Puzzle:
                return GenerateNormalCombatLevel();//TODO switch to Puzzle
            case ENodeType.Boss:
                return GenerateBossLevel();
            case ENodeType.Goosed:
                return GenerateNormalCombatLevel();//TODO switch to Goosed
            case ENodeType.Closed:
                return GenerateNormalCombatLevel();//TODO switch to Closed
            case ENodeType.Ranger:
                break;
            case ENodeType.FinalBoss:
                return GenerateFinalBossLevel();
            case ENodeType.MAX:
                break;
            default:
                break;
        }

        return 0;
    }

    public int GenerateNormalCombatLevel(/*int length, int turnCount*/)
    {


        bool paramsAreSafe = CheckParameters(true);
        if (paramsAreSafe == false)
        {
            return 1;
        }

        // create a new level
        GameObject levelGO = Instantiate(levelPrefab, Vector3.zero, Quaternion.identity);
        Level level = levelGO.GetComponent<Level>();
        if (level == null)
        {
            return 2;
        }


        bool safe = true;

        int temp_randomizationIterations = 0;

        List<SBranch> branches = new List<SBranch>();

        SBranch criticalPath = new SBranch();
        criticalPath.isCriticalPath = true;
        criticalPath.turns = new List<bool>();
        criticalPath.branchPositions = new List<bool>();
        criticalPath.tiles = new List<LevelTile>();

        do
        {
            m_numberOfTiles = UnityEngine.Random.Range((int)m_minTileCount, (int)m_maxTileCount + 1);


            if (m_maxTurnCount > m_numberOfTiles)
            {
                m_numberOfTurns = UnityEngine.Random.Range((int)m_minTurnCount, (int)m_numberOfTiles + 1);
            }
            else
            {
                m_numberOfTurns = UnityEngine.Random.Range((int)m_minTurnCount, (int)m_maxTurnCount + 1);
            }


            if (m_maxBranchCount > m_numberOfTiles * 2)
            {
                m_numberOfBranches = UnityEngine.Random.Range((int)m_minBranchCount, (int)(m_numberOfTiles + 1) * 2);
            }
            else
            {
                m_numberOfBranches = UnityEngine.Random.Range((int)m_minBranchCount, (int)m_maxBranchCount + 1);
            }


            if (m_maxMidLevelRoomCount > m_numberOfTiles)
            {
                m_numberOfRooms = UnityEngine.Random.Range((int)m_minMidLevelRoomCount, (int)(m_numberOfTiles + 1));
            }
            else
            {
                m_numberOfRooms = UnityEngine.Random.Range((int)m_minMidLevelRoomCount, (int)(m_maxMidLevelRoomCount + 1));
            }




            if (m_numberOfTurns > m_numberOfTiles || m_numberOfBranches > m_numberOfTiles * 2)
            {
                safe = false;
            }
            else
            {
                safe = true;
            }

            temp_randomizationIterations++;

            if (temp_randomizationIterations >= 50)
            {
                //Debug.Log("Level randomization has taken at least 50 iterations, please screenshot the parameters in LevelData and send them to Hogan along with this message");


                //Debug.Log("min tile count: " + m_minTileCount);
                //Debug.Log("max tile count: " + m_maxTileCount);
                //Debug.Log("min turn count: " + m_minTurnCount);
                //Debug.Log("max turn count: " + m_maxTurnCount);
                //Debug.Log("min branch count: " + m_minBranchCount);
                //Debug.Log("max branch count: " + m_maxBranchCount);
                //Debug.Log("min branch depth: " + m_minBranchDepth);
                //Debug.Log("max branch depth: " + m_maxBranchDepth);
                //Debug.Log("difficulty: " + m_difficulty);
                //Debug.Log("======================================================================================================================================================");
                //Debug.Log("");
                return 4;
            }

        } while (safe == false);

        ////Debug.Log("Number of times needed to attempt to randomize: " + temp_randomizationIterations);

        int corners = m_numberOfTurns; // set turn number
        int straights = m_numberOfTiles - m_numberOfTurns; // set straight number

        ShuffleBranchBoolDeck(ref criticalPath, corners, straights);




        if (CacheCriticalPath(ref level, ref criticalPath, ETileJointDirection.North) == false)
        {
            return 5;
        }

        branches.Add(criticalPath);

        // generate branches

        ShuffleBranchBoolDeck(ref criticalPath, m_numberOfBranches, m_numberOfTiles * 2 - m_numberOfBranches, false);

        for (int i = 0; i < criticalPath.branchPositions.Count; i++)
        {
            if (criticalPath.branchPositions[i])
            {
                SBranch newBranch = new SBranch();
                newBranch.isCriticalPath = false;
                newBranch.turns = new List<bool>();
                newBranch.branchPositions = new List<bool>();
                newBranch.tiles = new List<LevelTile>();
                ETileJointDirection branchDirection;
                int tileIndex = i;
                if (i < criticalPath.branchPositions.Count / 2)
                {
                    branchDirection = criticalPath.tiles[tileIndex + 1].GetOpenJoint(1);
                }
                else
                {
                    // second side generation
                    tileIndex -= (criticalPath.branchPositions.Count / 2);
                    if (criticalPath.branchPositions[tileIndex] == true) // checks if the other side has already generated a branch
                    {
                        // if the other side has already been used, get the first open joint, it will be the last one available
                        branchDirection = criticalPath.tiles[tileIndex + 1].GetOpenJoint(1);
                    }
                    else
                    {
                        branchDirection = criticalPath.tiles[tileIndex + 1].GetOpenJoint(2);
                    }

                }
                if (CacheBranchOffOf(ref level, ref newBranch, branchDirection, ref criticalPath, tileIndex + 1))
                {
                    branches.Add(newBranch);
                    //atLeastOneBranch = true;
                }
                else
                {
                    // set the branch that was being looked at to false
                    criticalPath.branchPositions[i] = false;
                }
            }
        }

        int branchCount = branches.Count;


        if (branchCount <= 1 && allowBranchlessLevels == false) // if there are no branches generated and at least one must generate, force one to be generated
        {
            ForceGenerateBranch(ref level, ref criticalPath, ref branches);
        }

        List<bool> midLevelRooms = new List<bool>();

        int nonRoomTiles = m_numberOfTiles - m_numberOfRooms;

        ShuffleBoolList(ref midLevelRooms, m_numberOfRooms, nonRoomTiles);

        for (int i = 0; i < midLevelRooms.Count; i++)
        {
            if (midLevelRooms[i] == true)
            {

                int width = UnityEngine.Random.Range((int)m_minRoomWidth, (int)(m_maxRoomWidth + 1));
                int length = UnityEngine.Random.Range((int)m_minRoomLength, (int)(m_maxRoomLength + 1));

                int errorCode = GenerateMidLevelRoom(ref branches, ref level, ref criticalPath, i + 1, width, length);

                if (DebugLogRoomGen == true)
                {
                    Debug.Log("Room generation at index " + i + " returned with error " + errorCode);
                    Debug.Log("Room parameters: width: " + width + ", length: " + length + "");
                }
            }
        }

        LevelTileSelector TileSelector = GetComponent<LevelTileSelector>();

        Vector2Int pos = new Vector2Int((m_numberOfTiles + 1) / 2, (m_numberOfTiles + 1) / 2); // start position on map

        if (TileSelector == null)
        {
            return 3;
        }

        TileSelector.SetLevel(level);

        for (int outer = 0; outer < branches.Count; outer++)
        {
            int bp = 1;
            bp++;
            for (int inner = 0; inner < branches[outer].tiles.Count; inner++)
            {
                level.AddTile(branches[outer].tiles[inner].GetMapXPos(), branches[outer].tiles[inner].GetMapZPos(), branches[outer].tiles[inner]);
            }
        }

        // catches illegal scales
        if (m_tileScale == new Vector3())
        {
            m_tileScale = new Vector3(1, 1, 1);
        }
        //setup tile data and tile prefab
        for (int i = 0; i < level.Tiles.Count; i++)
        {
            level.Tiles[i] = TileSelector.ChooseLevelTilePrefab(level.Tiles[i]).GetComponent<LevelTile>();
            level.Tiles[i].CorrectTileType();
            level.Tiles[i].biome = currentBiome;
            level.Tiles[i].TileScale = m_tileScale;
        }
        //generate initial Terrain
        m_terrainGenerator.yTerrainPOS = -1.42f;//TODO get y from terrain prefab
        level.terrain = m_terrainGenerator.CreateInitalTerrain();
        // ensure Tiles are in the correct world positions
        level.PositionTiles(this, m_tileScale.x);
        //call Tile Generator to place boundaries and assets on tiles
        foreach (var tile in level.Tiles)
        {
            TileSelector.CallTileGenerator(tile.gameObject);
        }
        //Generate outer terrain
        level.terrain = m_terrainGenerator.Init(currentBiome, currentLevelType, level, criticalPath);
        //create wind stream trail leading to the exit tile
        if (enableWindStream)
            CreateWindStreamTrailForCriticalPath(level, criticalPath);

        level.BakeNavMesh();

        //if (DebugLogPath)
        //{
        //    ////Debug.Log("Level length: " + m_numberOfTiles);
        //    ////Debug.Log("Number of turns on critical path: " + m_numberOfTurns);
        //    ////Debug.Log("yeah");
        //    ////Debug.Log("yup");
        //    for (int i = 0; i < level.Tiles.Count; i++)
        //    {
        //        ////Debug.Log("Tile at position " + (i + 1) + ": ----------------------------------------------------------------------------------------------------");

        //        switch (level.Tiles[i].GetTileType())
        //        {
        //            case ETileType.Straight:
        //                {
        //                    ////Debug.Log("Type: Straight");
        //                    break;
        //                }
        //            case ETileType.Corner:
        //                {
        //                    ////Debug.Log("Type: Corner");
        //                    break;
        //                }
        //            case ETileType.TJunction:
        //                {
        //                    ////Debug.Log("Type: TJunction");
        //                    break;
        //                }
        //            case ETileType.Cross:
        //                {
        //                    ////Debug.Log("Type: Cross");
        //                    break;
        //                }
        //            case ETileType.DeadEnd:
        //                {
        //                    ////Debug.Log("Type: DeadEnd");
        //                    break;
        //                }
        //            case ETileType.Entrance:
        //                {
        //                    ////Debug.Log("Type: Entrance (Straight)");
        //                    break;
        //                }
        //            case ETileType.Exit:
        //                {
        //                    ////Debug.Log("Type: Exit (Straight)");
        //                    break;
        //                }
        //            default:
        //                {
        //                    ////Debug.Log("Other type or error");
        //                    break;
        //                }
        //        }

        //    }
        //}


        return 0;
    }


    void ShuffleBranchBoolDeck(ref SBranch branch, int numTrues, int numFalses, bool isTurns = true)
    {
        //ref List<bool> targetList = ref ((isTurns) ? branch.turns : branch.branches);

        if (isTurns && branch.turns == null)
        {
            branch.turns = new List<bool>();
        }
        else if (isTurns == false && branch.branchPositions == null)
        {
            branch.branchPositions = new List<bool>();
        }

        int total = numTrues + numFalses;
        if (isTurns == false)
        {
            //total *= 2;
        }
        //branch.turns.Add(false); // represents the entrance tile
        for (int i = 0; i < total; i++) // determine order of straight and corner Tiles
        {
            //if (temp_fixedExitTile && i == length - 1) // if the exit Tile is fixed, set it as exit Tile at end of loop
            //{
            //    path[i] = ETileType.Exit;
            //    continue;
            //}
            if (numTrues == 0)
            {
                if (isTurns)
                {
                    branch.turns.Add(false);
                }
                else
                {
                    branch.branchPositions.Add(false);
                }
                numFalses--;
                continue;
            }
            if (numFalses == 0)
            {
                if (isTurns)
                {
                    branch.turns.Add(true);
                }
                else
                {
                    branch.branchPositions.Add(true);
                }
                numTrues--;
                continue;
            }
            float turnOdds = numTrues * 100.0f / (numTrues + numFalses);

            float turnRand = UnityEngine.Random.Range(1.0f, 100.0f);

            if (turnRand <= turnOdds)
            {
                if (isTurns)
                {
                    branch.turns.Add(true);
                }
                else
                {
                    branch.branchPositions.Add(true);
                }
                numTrues--;
            }
            else
            {
                if (isTurns)
                {
                    branch.turns.Add(false);
                }
                else
                {
                    branch.branchPositions.Add(false);
                }
                numFalses--;
            }
        }
        //branch.turns.Add(false); // represents the exit tile
    }

    public bool CacheCriticalPath(ref Level level, ref SBranch branch, ETileJointDirection initialDirection = ETileJointDirection.North/*, bool isCriticalPath = false*/)
    {
        // int branchOffPosition, Branch parentBranch
        bool success = false;
        int numOfAttempts = 0;

        bool emergencyStraightNorth = false; // if too many iteration attempts occur, make path always go north when possible

        do // create a level layout that does not overlap with itself
        {
            level.Tiles.Clear();
            branch.tiles.Clear();

            ETileJointDirection direction = initialDirection;
            success = true; // bool must be reset each attempt

            level.InitializeLevel(m_numberOfTiles);
            Vector2Int nextTile = /*new*/ Vector2Int.zero;// ((m_numberOfTiles + 1) / 2, (m_numberOfTiles + 1) / 2);
            level.CachePosition(nextTile.x, nextTile.y); // first position is fixed as center of map
            //IncrementTile(ref nextTile, direction);

            ETileJointDirection lastDirection = direction;

            LevelTile entranceTile = new LevelTile();
            entranceTile.SetMapXPos(nextTile.x);
            entranceTile.SetMapZPos(nextTile.y);
            entranceTile.SetSide(direction, ETileJointType.TileToTile);
            entranceTile.SetSide(GetReverseDirection(lastDirection), ETileJointType.Entrance);
            branch.tiles.Add(entranceTile);

            for (int i = 0; i < m_numberOfTiles; i++) // attempt to generate a level
            {
                IncrementTile(ref nextTile, direction);

                //int orientationValue = 5;
                bool posIsFree = true;

                lastDirection = direction;


                LevelTile newTile = new LevelTile();
                newTile.SetMapXPos(nextTile.x);
                newTile.SetMapZPos(nextTile.y);
                newTile.SetSide(GetReverseDirection(lastDirection), ETileJointType.TileToTile);
                if (level.CachePosition(nextTile.x, nextTile.y) == false)
                {
                    break;
                }

                branch.tiles.Add(newTile);

                if (branch.turns[i] == false) // is a straight tile
                {
                    //orientationValue = (int)direction;
                    if (level.CheckPosition(nextTile.x, nextTile.y, direction))
                    {
                        //IncrementTile(ref nextTile, direction);
                        //level.CachePosition(nextTile.x, nextTile.y);
                        //IncrementTile(ref nextTile, direction);
                    }
                    else
                    {
                        posIsFree = false;
                    }
                }
                else // is a turning tile
                {
                    ETileJointDirection dirToCheck = ETileJointDirection.North; // initialize direction to check

                    bool checkLeftFirst = true;
                    if (direction == ETileJointDirection.East || direction == ETileJointDirection.West)
                    {
                        switch (direction)
                        {
                            case ETileJointDirection.East:
                                {
                                    float randValue = UnityEngine.Random.Range(0.0f, 1.0f);
                                    checkLeftFirst = randValue <= ((emergencyStraightNorth) ? 100 : favourNorth); // if too many iterations have been attempted, favourNorth is replaced with 100 so that the path will always go north if it can
                                    break;
                                }
                            case ETileJointDirection.West:
                                {
                                    checkLeftFirst = UnityEngine.Random.Range(0.0f, 1.0f) > ((emergencyStraightNorth) ? 100 : favourNorth); // if too many iterations have been attempted, favourNorth is replaced with 100 so that the path will always go north if it can
                                    break;
                                }
                        }

                    }
                    else
                    {
                        checkLeftFirst = UnityEngine.Random.Range(0, 100) % 2 == 0;
                    }

                    for (int dir = 0; dir < 2; dir++) // check two directions, randomize which is checked first
                    {

                        if (
                                    (direction == ETileJointDirection.East && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1)))
                            || (direction == ETileJointDirection.West && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1))))
                        {
                            // check the north direction
                            dirToCheck = ETileJointDirection.North;
                        }
                        else if (
                                    (direction == ETileJointDirection.North && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1)))
                                || (direction == ETileJointDirection.South && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1))))
                        {
                            // check east direction
                            dirToCheck = ETileJointDirection.East;
                        }
                        else if (
                                    (direction == ETileJointDirection.East && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1)))
                                || (direction == ETileJointDirection.West && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1))))
                        {
                            // check south direction
                            dirToCheck = ETileJointDirection.South;
                        }
                        else if (
                                    (direction == ETileJointDirection.North && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1)))
                                || (direction == ETileJointDirection.South && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1))))
                        {
                            // check west direction
                            dirToCheck = ETileJointDirection.West;
                        }
                        else
                        {
                            // this should never be run
                            ////Debug.Log("ERROR in checking directions, contact Hogan, something went wrong");

                        }
                        if (level.CheckPosition(nextTile.x, nextTile.y, dirToCheck)) // check the Tile in the designated direction
                        {
                            posIsFree = true;
                            direction = dirToCheck;
                            //IncrementTile(ref nextTile, direction);
                            //level.CachePosition(nextTile.x, nextTile.y);
                            break;
                            //IncrementTile(ref nextTile, dirToCheck);
                        }
                        else
                        {
                            posIsFree = false;
                        }
                    }
                }
                if (posIsFree) // ensure that Tile in front of Tile is safe
                {
                    //direction = dirToCheck;
                }
                else // straight line leads to collision, generate path again
                {
                    success = false;
                    break;
                }

                //newTile.SetMapXPos(nextTile.x);
                //newTile.SetMapZPos(nextTile.y);

                newTile.SetSide(direction, ETileJointType.TileToTile);
            }

            IncrementTile(ref nextTile, direction);

            // create the exit tile
            if (level.CheckPosition(nextTile.x, nextTile.y) && success)
            {
                //branch.tiles[branch.tiles.Count - 1].SetSide(lastDirection, ETileJointType.TileToTile);


                level.CachePosition(nextTile.x, nextTile.y);
                LevelTile exitTile = new LevelTile();

                exitTile.SetMapXPos(nextTile.x);
                exitTile.SetMapZPos(nextTile.y);
                exitTile.SetSide(direction, ETileJointType.Exit);
                exitTile.SetSide(GetReverseDirection(direction), ETileJointType.TileToTile);
                branch.tiles.Add(exitTile);
            }
            else
            {
                success = false;
            }
            numOfAttempts++;
            if (numOfAttempts == 49)
            {
                emergencyStraightNorth = true;
                int bp = 0;
                bp++;
            }
            if (numOfAttempts >= 55)
            {
                //Debug.Log("Critical path failed to cache, attempt number: " + numOfAttempts);
                return false;
            }
        } while (success == false);
        if (DebugLogCacheAttempts)
        {
            //Debug.Log("Number of times critical path attempted to cache: " + numOfAttempts);
        }
        return true;
    }


    public void IncrementTile(ref Vector2Int startTile, ETileJointDirection direction)
    {
        switch (direction)
        {
            case ETileJointDirection.North:
                {
                    startTile.y += 1;
                    break;
                }
            case ETileJointDirection.East:
                {
                    startTile.x += 1;
                    break;
                }
            case ETileJointDirection.South:
                {
                    startTile.y -= 1;
                    break;
                }
            case ETileJointDirection.West:
                {
                    startTile.x -= 1;
                    break;
                }
        }
    }

    public ETileJointDirection GetReverseDirection(ETileJointDirection initialDirection)
    {
        //switch (initialDirection)
        //{
        //    case ETileJointDirection.North:
        //        {
        //            return ETileJointDirection.South;
        //        }
        //    case ETileJointDirection.East:
        //        {
        //            return ETileJointDirection.West;
        //        }
        //    case ETileJointDirection.South:
        //        {
        //            return ETileJointDirection.North;
        //        }
        //    case ETileJointDirection.West:
        //        {
        //            return ETileJointDirection.East;
        //        }
        //}


        int directionValue = (int)initialDirection;

        directionValue += 2;
        if (directionValue >= 4)
        {
            directionValue -= 4;
        }
        return (ETileJointDirection)directionValue;
    }


    public bool CacheBranchOffOf(ref Level level, ref SBranch newBranch, ETileJointDirection direction, ref SBranch parentBranch, int originTileIndex)
    {

        int numberOfTiles = UnityEngine.Random.Range((int)m_minBranchLength, (int)m_maxBranchLength + 1);


        // randomize number of turns
        int branchStraights;
        int branchCorners;

        branchCorners = UnityEngine.Random.Range((int)m_minBranchTurnCount, Mathf.Min((int)m_maxBranchTurnCount, numberOfTiles) + 1);

        branchStraights = numberOfTiles - branchCorners;

        ShuffleBranchBoolDeck(ref newBranch, branchCorners, branchStraights);

        ETileJointDirection lastDirection;

        Vector2Int nextTile = new Vector2Int(parentBranch.tiles[originTileIndex].GetMapXPos(), parentBranch.tiles[originTileIndex].GetMapZPos());

        IncrementTile(ref nextTile, direction);

        if (level.CheckPosition(nextTile.x, nextTile.y))
        {
            level.CachePosition(nextTile.x, nextTile.y);

            parentBranch.tiles[originTileIndex].SetSide(direction, ETileJointType.TileToTile);

            LevelTile initialTile = new LevelTile();

            initialTile.SetMapXPos(nextTile.x);
            initialTile.SetMapZPos(nextTile.y);
            initialTile.SetSide(GetReverseDirection(direction), ETileJointType.TileToTile);

            newBranch.tiles.Add(initialTile);



            for (int i = 1; i < numberOfTiles; i++)
            {
                lastDirection = direction;
                if (newBranch.turns[i - 1] == true)
                {
                    ETileJointDirection dirToCheck = ETileJointDirection.North; // initialize direction to check

                    bool checkLeftFirst = true;
                    if (direction == ETileJointDirection.East || direction == ETileJointDirection.West)
                    {
                        switch (direction)
                        {
                            case ETileJointDirection.East:
                                {
                                    float randValue = UnityEngine.Random.Range(0.0f, 1.0f);
                                    checkLeftFirst = randValue <= favourNorth; // if too many iterations have been attempted, favourNorth is replaced with 100 so that the path will always go north if it can
                                    break;
                                }
                            case ETileJointDirection.West:
                                {
                                    checkLeftFirst = UnityEngine.Random.Range(0.0f, 1.0f) > favourNorth; // if too many iterations have been attempted, favourNorth is replaced with 100 so that the path will always go north if it can
                                    break;
                                }
                        }
                    }
                    else
                    {
                        checkLeftFirst = UnityEngine.Random.Range(0, 100) % 2 == 0;
                    }

                    for (int dir = 0; dir < 2; dir++) // check two directions, randomize which is checked first
                    {

                        if (
                                    (direction == ETileJointDirection.East && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1)))
                            || (direction == ETileJointDirection.West && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1))))
                        {
                            // check the north direction
                            dirToCheck = ETileJointDirection.North;
                        }
                        else if (
                                    (direction == ETileJointDirection.North && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1)))
                                || (direction == ETileJointDirection.South && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1))))
                        {
                            // check east direction
                            dirToCheck = ETileJointDirection.East;
                        }
                        else if (
                                    (direction == ETileJointDirection.East && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1)))
                                || (direction == ETileJointDirection.West && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1))))
                        {
                            // check south direction
                            dirToCheck = ETileJointDirection.South;
                        }
                        else if (
                                    (direction == ETileJointDirection.North && ((checkLeftFirst && dir == 0) || (!checkLeftFirst && dir == 1)))
                                || (direction == ETileJointDirection.South && ((!checkLeftFirst && dir == 0) || (checkLeftFirst && dir == 1))))
                        {
                            // check west direction
                            dirToCheck = ETileJointDirection.West;
                        }
                        else
                        {
                            // this should never be run
                            Debug.Log("ERROR in checking directions, contact Hogan, something went wrong");

                        }
                        if (level.CheckPosition(nextTile.x, nextTile.y, dirToCheck)) // check the Tile in the designated direction
                        {
                            direction = dirToCheck;
                            break;
                        }

                    }
                }

                IncrementTile(ref nextTile, direction);

                if (level.CheckPosition(nextTile.x, nextTile.y))
                {
                    level.CachePosition(nextTile.x, nextTile.y);

                    newBranch.tiles[i - 1].SetSide(direction, ETileJointType.TileToTile);

                    LevelTile newTile = new LevelTile();

                    newTile.SetMapXPos(nextTile.x);
                    newTile.SetMapZPos(nextTile.y);
                    newTile.SetSide(GetReverseDirection(direction), ETileJointType.TileToTile);

                    newBranch.tiles.Add(newTile);
                }
                else
                {
                    return true;
                }
            }
            return true;

        }
        else
        {
            // set this branch location on parent branch to be false, as it failed to generate

            int bp = 0;
            bp++;
        }
        return false;
    }
    public int GenerateBossLevel()
    {
        //Level init
        LevelTileSelector TileSelector = GetComponent<LevelTileSelector>();
        GameObject levelGO = Instantiate(levelPrefab, this.transform.position, Quaternion.identity);
        Level level = levelGO.GetComponent<Level>();
        m_maxRoomWidth = (currentBiome == EBiome.StJohn) ? 3 : m_maxRoomWidth;
        level.InitializeLevel(1 + (int)m_maxRoomWidth * (int)m_maxRoomLength);
        TileSelector.SetLevel(level);

        if (currentBiome == EBiome.Tundra)
            m_terrainGenerator.yTerrainPOS = -5f;//TODO find a better way in the future
        else
            m_terrainGenerator.yTerrainPOS = -1.42f;

        level.terrain = m_terrainGenerator.Init(currentBiome, currentLevelType);
        Vector2 roomDimensions = new Vector2(m_maxRoomWidth, m_maxRoomLength);
        //Entrance Tile
        LevelTile entranceTile = new LevelTile();

        entranceTile = TileSelector.ChooseLevelTilePrefab(entranceTile).GetComponent<LevelTile>();
        entranceTile.biome = currentBiome;
        entranceTile.SetTileType(ETileType.Entrance);
        entranceTile.TileScale = m_tileScale;
        Vector3 playerSpawnPoint = entranceTile.transform.position;
        if (currentBiome == EBiome.Tundra)//TODO maybe add a spawn point to SO
        {
            playerSpawnPoint.z -= 10;
            playerSpawnPoint.y += 3;
        }
        else
        {
            TileSelector.CallTileGenerator(entranceTile.gameObject);
        }
        level.SetPlayerSpawnPoint(playerSpawnPoint);
        //calculate tile size and starting position
        Vector3 tileSize = CalculatePrefabSize(entranceTile.gameObject);
        float x = entranceTile.transform.position.x - (tileSize.x * (int)(roomDimensions.x / 2));
        float z = entranceTile.transform.position.z + ((currentBiome == EBiome.Tundra) ? -20f : tileSize.z);

        //list used to tell CreateRoom where the room should have an opening
        Dictionary<Vector2, List<ETileBoundaryCardinal>> openingsList = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
        Vector2 onening = (currentBiome == EBiome.StJohn) ? new Vector2(1, 0) : new Vector2(2, 0);
        TileSelector.UpdateOpeningList(ref openingsList, onening, ETileBoundaryCardinal.South);
        //create room
        STileGeneratorOptions generatorOptions = new STileGeneratorOptions();
        generatorOptions.SpawnBoundary = (currentBiome != EBiome.Tundra);
        generatorOptions.SpawnDecorativeAssets = (currentBiome != EBiome.Tundra);
        generatorOptions.SpawnEnviromentAssets = (currentBiome != EBiome.Tundra);
        generatorOptions.SpawnUniqueEnviromentAssets = (currentBiome != EBiome.Tundra);

        List<LevelTile> tileList = TileSelector.CreateRoom(currentBiome, roomDimensions, new Vector3(x, 0, z), openingsList, m_tileScale, generatorOptions);
        level.Tiles.AddRange(tileList);
        level.BakeNavMesh();
        return 0;
    }
    int GenerateRestLevel()
    {

        SRestRoomPrefabs restRoomPrefabsToUse = new SRestRoomPrefabs();
        foreach (var data in restRoomPrefabList)
        {
            if (data.biome == currentBiome)
            {
                restRoomPrefabsToUse = data;
                break;
            }
        }
        //Level init
        LevelTileSelector TileSelector = GetComponent<LevelTileSelector>();
        GameObject levelGO = Instantiate(levelPrefab, this.transform.position, Quaternion.identity);
        Level level = levelGO.GetComponent<Level>();
        level.InitializeLevel(1);
        TileSelector.SetLevel(level);
        m_terrainGenerator.yTerrainPOS = -1.42f;
        level.terrain = m_terrainGenerator.Init(currentBiome, currentLevelType);

        //TODO create a bridge prefab for each biome
        Vector2 entranceRoomDimensions = new Vector2(3, 2);
        Vector2 pathDimensions = new Vector2(3, 1);
        Vector2 rewardRoomDimentions = new Vector2(2, 3);

        //used to create the entrance tile
        LevelTile entranceTile = new LevelTile();
        //entranceTile.biome = currentBiome;
        //entranceTile.SetTileType(ETileType.Entrance);
        //entranceTile.TileScale = m_tileScale;
        entranceTile = TileSelector.ChooseLevelTilePrefab(entranceTile).GetComponent<LevelTile>();
        entranceTile.biome = currentBiome;
        entranceTile.SetTileType(ETileType.Entrance);
        entranceTile.TileScale = m_tileScale;
        TileSelector.CallTileGenerator(entranceTile.gameObject);

        //calculate tile size and starting position
        Vector3 tileSize = CalculatePrefabSize(entranceTile.gameObject);
        float x = entranceTile.transform.position.x - (tileSize.x * (int)(entranceRoomDimensions.x / 2));
        float z = entranceTile.transform.position.z + tileSize.z;

        //list used to tell CreateRoom where the room should have an opening
        Dictionary<Vector2, List<ETileBoundaryCardinal>> entranceOpeningsList = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
        TileSelector.UpdateOpeningList(ref entranceOpeningsList, new Vector2(1, 0), ETileBoundaryCardinal.South);
        TileSelector.UpdateOpeningList(ref entranceOpeningsList, new Vector2(0, 1), ETileBoundaryCardinal.West);
        TileSelector.UpdateOpeningList(ref entranceOpeningsList, new Vector2(2, 1), ETileBoundaryCardinal.East);

        //create room
        List<LevelTile> entranceRoomTileList = TileSelector.CreateRoom(currentBiome, entranceRoomDimensions, new Vector3(x, 0, z), entranceOpeningsList, m_tileScale);
        Vector3 signPOS = entranceRoomTileList[1].transform.position;
        GameObject signObj = Instantiate(restRoomPrefabsToUse.RestRoomSign, signPOS, Quaternion.identity);

        //items
        {
            //list used to tell CreateRoom where the room should have an opening
            Dictionary<Vector2, List<ETileBoundaryCardinal>> itemPathOpeningsList = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
            TileSelector.UpdateOpeningList(ref itemPathOpeningsList, new Vector2(2, 0), ETileBoundaryCardinal.East);
            TileSelector.UpdateOpeningList(ref itemPathOpeningsList, new Vector2(2, 0), ETileBoundaryCardinal.North);
            TileSelector.UpdateOpeningList(ref itemPathOpeningsList, new Vector2(2, 0), ETileBoundaryCardinal.South);
            TileSelector.UpdateOpeningList(ref itemPathOpeningsList, new Vector2(0, 0), ETileBoundaryCardinal.West);

            float xItemPath = entranceRoomTileList[(int)entranceRoomDimensions.x].transform.position.x - (tileSize.x * pathDimensions.x);
            float zItemPath = entranceRoomTileList[(int)entranceRoomDimensions.x].transform.position.z;

            List<LevelTile> itemPathTileList = TileSelector.CreateRoom(currentBiome, pathDimensions, new Vector3(xItemPath, 0, zItemPath), itemPathOpeningsList, m_tileScale);

            //bridge
            Vector3 bridgePOS = itemPathTileList[^1].transform.position;
            GameObject bridgeObj = Instantiate(restRoomPrefabsToUse.RestRoomBridge, bridgePOS, Quaternion.AngleAxis(-90, Vector3.up));
            bridgeObj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            OneWayBoxCollider owbc;
            owbc = bridgeObj.GetComponentInChildren<OneWayBoxCollider>();
            owbc.entryDirection.x = -1;

            //create item room
            Dictionary<Vector2, List<ETileBoundaryCardinal>> itemRoomOpeningsList = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
            itemRoomOpeningsList.Add(new Vector2(1, 1), new List<ETileBoundaryCardinal>() { ETileBoundaryCardinal.East });

            float xItemRoom = itemPathTileList[0].transform.position.x - (tileSize.x * rewardRoomDimentions.x);
            float zItemRoom = itemPathTileList[0].transform.position.z - tileSize.x;
            List<LevelTile> itemRoomTileList = TileSelector.CreateRoom(currentBiome, rewardRoomDimentions, new Vector3(xItemRoom, 0, zItemRoom), itemRoomOpeningsList, m_tileScale);

            //healing room exit
            Vector3 pos = new Vector3(itemRoomTileList[2].transform.position.x, 0, itemRoomTileList[2].transform.position.z);
            GameObject itemExit = Instantiate(restRoomPrefabsToUse.ExitLevelPrefab, pos, Quaternion.AngleAxis(90, Vector3.up));
        }

        //healing
        {
            //list used to tell CreateRoom where the room should have an opening
            Dictionary<Vector2, List<ETileBoundaryCardinal>> healingPathOpeningsList = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
            TileSelector.UpdateOpeningList(ref healingPathOpeningsList, new Vector2(2, 0), ETileBoundaryCardinal.East);
            TileSelector.UpdateOpeningList(ref healingPathOpeningsList, new Vector2(0, 0), ETileBoundaryCardinal.West);
            TileSelector.UpdateOpeningList(ref healingPathOpeningsList, new Vector2(0, 0), ETileBoundaryCardinal.North);
            TileSelector.UpdateOpeningList(ref healingPathOpeningsList, new Vector2(0, 0), ETileBoundaryCardinal.South);

            float xHealingPath = entranceRoomTileList[(int)entranceRoomDimensions.x].transform.position.x + (tileSize.x * pathDimensions.x);
            float zHealingPath = entranceRoomTileList[(int)entranceRoomDimensions.x].transform.position.z;

            List<LevelTile> healingTileList = TileSelector.CreateRoom(currentBiome, pathDimensions, new Vector3(xHealingPath, 0, zHealingPath), healingPathOpeningsList, m_tileScale);

            //Bridge
            Vector3 bridgePOS = healingTileList[0].transform.position;

            GameObject bridgeObj = Instantiate(restRoomPrefabsToUse.RestRoomBridge, bridgePOS, Quaternion.AngleAxis(90, Vector3.up));
            bridgeObj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f); ;
            OneWayBoxCollider owbc;
            owbc = bridgeObj.GetComponentInChildren<OneWayBoxCollider>();
            owbc.entryDirection.x = 1;

            //create Healing room
            Dictionary<Vector2, List<ETileBoundaryCardinal>> healingRoomOpeningsList = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
            TileSelector.UpdateOpeningList(ref healingRoomOpeningsList, new Vector2(0, 1), ETileBoundaryCardinal.West);

            float xHealingRoom = healingTileList[^1].transform.position.x + tileSize.x;
            float zHealingRoom = healingTileList[^1].transform.position.z - tileSize.x;

            List<LevelTile> healingRoomTileList = TileSelector.CreateRoom(currentBiome, rewardRoomDimentions, new Vector3(xHealingRoom, 0, zHealingRoom), healingRoomOpeningsList, m_tileScale);

            //healing room exit
            Vector3 pos = new Vector3(healingRoomTileList[3].transform.position.x, 0, healingRoomTileList[3].transform.position.z);
            GameObject healingExit = Instantiate(restRoomPrefabsToUse.ExitLevelPrefab, pos, Quaternion.AngleAxis(-90, Vector3.up));
        }
        return 0;
    }

    int GenerateEliteLevel()
    {
        //Level init
        SRestRoomPrefabs restRoomPrefabsToUse = new SRestRoomPrefabs();
        foreach (var data in restRoomPrefabList)
        {
            if (data.biome == currentBiome)
            {
                restRoomPrefabsToUse = data;
                break;
            }
        }
        LevelTileSelector TileSelector = GetComponent<LevelTileSelector>();
        GameObject levelGO = Instantiate(levelPrefab, this.transform.position, Quaternion.identity);
        Level level = levelGO.GetComponent<Level>();
        level.InitializeLevel(1);
        TileSelector.SetLevel(level);
            m_terrainGenerator.yTerrainPOS = -1.2f;
        level.terrain = m_terrainGenerator.Init(currentBiome, currentLevelType,null,default,false);
        //base room sizes
        Vector2 entranceRoomDimensions = new Vector2(1, 1);
        Vector2 pathDimensions = new Vector2(1, 1);
        Vector2 CombatRoomDimentions = new Vector2(3, 3);

        //used to create the entrance tile
        LevelTile entranceTile = new LevelTile();
        
        entranceTile = TileSelector.ChooseLevelTilePrefab(entranceTile).GetComponent<LevelTile>();
        entranceTile.biome = currentBiome;
        entranceTile.SetTileType(ETileType.Entrance);
        entranceTile.TileScale = m_tileScale;
        TileSelector.CallTileGenerator(entranceTile.gameObject,false);
        level.Tiles.Add(entranceTile);

        Vector3 tileSize = CalculatePrefabSize(entranceTile.gameObject);
        float x = entranceTile.transform.position.x - (tileSize.x * (int)(entranceRoomDimensions.x / 2));
        float z = entranceTile.transform.position.z + tileSize.z;

        //from here, need to create a series of connected rooms
        Dictionary<Vector2, List<ETileBoundaryCardinal>> pathBoundaries = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
        TileSelector.UpdateOpeningList(ref pathBoundaries, new Vector2(0, 0), ETileBoundaryCardinal.North);
        TileSelector.UpdateOpeningList(ref pathBoundaries, new Vector2(0, 0), ETileBoundaryCardinal.South);
        //the opening of the created room that we need to connect to
        Vector2 connectPoint = new Vector2(x,z);

        int roomsToMake = UnityEngine.Random.Range(2, 4);
        for (int i  = 0; i< roomsToMake; i++)
        {
            //making the small path that connects the previous room to this one
            var path = TileSelector.CreateRoom(currentBiome, pathDimensions, new Vector3(connectPoint.x, 0, connectPoint.y), pathBoundaries, m_tileScale,default,false);
            //need to make the room now
            connectPoint.x = path[0].transform.position.x - (tileSize.x * (int)(pathDimensions.x / 2));
            connectPoint.y = path[0].transform.position.z + tileSize.z;

            var roomControllerObject = GameObject.Instantiate(eliteRoomePrefab);

            //generate at least a 2x2 room
            Vector2 roomSize = new Vector2(2, 2);
            //creating combat room
            int entrancePos = UnityEngine.Random.Range(0, (int)roomSize.x);
            int exitPos = UnityEngine.Random.Range(0, (int)roomSize.x);
            Dictionary<Vector2, List<ETileBoundaryCardinal>> combatRoomBoundaries = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
            TileSelector.UpdateOpeningList(ref combatRoomBoundaries, new Vector2(entrancePos, 0), ETileBoundaryCardinal.South);
            TileSelector.UpdateOpeningList(ref combatRoomBoundaries, new Vector2(exitPos, roomSize.y -1), ETileBoundaryCardinal.North);
            connectPoint.x -= tileSize.x * entrancePos;
            var room = TileSelector.CreateRoom(currentBiome, roomSize, new Vector3(connectPoint.x, 0, connectPoint.y), combatRoomBoundaries, m_tileScale,default, false);
            //int index = (exitPos * (int)roomSize.x-1) + (int)roomSize.y-1;
            int index = (int)roomSize.y-1 * (int)roomSize.y + exitPos;
            connectPoint.x = room[index].transform.position.x - (tileSize.x * (int)(pathDimensions.x / 2));
            connectPoint.y = room.Last().transform.position.z + tileSize.z;

            roomControllerObject.transform.position = room[0].transform.position;
            var roomController = roomControllerObject.GetComponent<EliteCombatRoomController>();
            var tileGen =  entranceTile.GetComponent<TileGenerator>();
            
            roomController.SetRoomTiles(room, tileGen.SelectTileScriptableObject(currentBiome));
            var startTriggerPos = path[0].transform.position;
            startTriggerPos.z +=tileSize.z /2;
            startTriggerPos.y += m_terrainGenerator.yTerrainPOS;
            var triggerSize = tileSize;
            triggerSize.z = 5;
            triggerSize.y = triggerSize.x;
            roomController.SetEntranceTrigger(startTriggerPos, triggerSize);

            var exitTriggerPos = new Vector3(connectPoint.x, room[index].transform.position.y, connectPoint.y -(tileSize.z /2));
            exitTriggerPos.y += m_terrainGenerator.yTerrainPOS;
            roomController.SetExitTrigger(exitTriggerPos, triggerSize);

            level.Tiles.AddRange(path);
            level.Tiles.AddRange(room);

        }

        //add end room here
        var lastPath = TileSelector.CreateRoom(currentBiome, pathDimensions, new Vector3(connectPoint.x, 0, connectPoint.y), pathBoundaries, m_tileScale, default, false);
        //need to make the room now
        connectPoint.x = lastPath[0].transform.position.x - (tileSize.x * (int)(pathDimensions.x / 2));
        connectPoint.y = lastPath[0].transform.position.z + tileSize.z;
        level.Tiles.AddRange(lastPath);

        Dictionary<Vector2, List<ETileBoundaryCardinal>> exitRoomBoundaries = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
        TileSelector.UpdateOpeningList(ref exitRoomBoundaries, new Vector2(0, 0), ETileBoundaryCardinal.South);
        var exitRoom = TileSelector.CreateRoom(currentBiome, entranceRoomDimensions, new Vector3(connectPoint.x, 0, connectPoint.y), exitRoomBoundaries, m_tileScale, default, false);
        level.Tiles.AddRange(exitRoom);
        level.terrain = m_terrainGenerator.Init(currentBiome, currentLevelType,level);
        Vector3 pos = new Vector3(exitRoom[0].transform.position.x, exitRoom[0].transform.position.y + m_terrainGenerator.yTerrainPOS, exitRoom[0].transform.position.z);
        GameObject levelExit = Instantiate(restRoomPrefabsToUse.ExitLevelPrefab, pos, Quaternion.AngleAxis(0, Vector3.up));

        Vector3 rewardPos = pos - new Vector3(0, 0, 10);
        ProgressionManager.Instance.ItemSpawner.Spawn(EliteNodeRewardScroll, 1, rewardPos);

        level.BakeNavMesh();
        Vector3 playerSpawnPoint = entranceTile.transform.position;
        playerSpawnPoint.y += m_terrainGenerator.yTerrainPOS;
        level.SetPlayerSpawnPoint(playerSpawnPoint);
        return 0;
    }

    int GenerateFinalBossLevel()
    {
        //Level init
        SRestRoomPrefabs restRoomPrefabsToUse = new SRestRoomPrefabs();
        foreach (var data in restRoomPrefabList)
        {
            if (data.biome == currentBiome)
            {
                restRoomPrefabsToUse = data;
                break;
            }
        }
        LevelTileSelector TileSelector = GetComponent<LevelTileSelector>();
        GameObject levelGO = Instantiate(levelPrefab, this.transform.position, Quaternion.identity);
        Level level = levelGO.GetComponent<Level>();
        level.InitializeLevel(1);
        TileSelector.SetLevel(level);
        m_terrainGenerator.yTerrainPOS = -1.2f;
        level.terrain = m_terrainGenerator.Init(currentBiome, currentLevelType);
        //base room sizes
        Vector2 entranceRoomDimensions = new Vector2(1, 1);
        Vector2 pathDimensions = new Vector2(1, 1);
        Vector2 CombatRoomDimentions = new Vector2(3, 3);

        //used to create the entrance tile
        LevelTile entranceTile = new LevelTile();
        
        entranceTile = TileSelector.ChooseLevelTilePrefab(entranceTile).GetComponent<LevelTile>();
        entranceTile.biome = currentBiome;
        entranceTile.SetTileType(ETileType.Entrance);
        entranceTile.TileScale = m_tileScale;
        TileSelector.CallTileGenerator(entranceTile.gameObject, false);
        level.Tiles.Add(entranceTile);

        Vector3 tileSize = CalculatePrefabSize(entranceTile.gameObject);
        float x = entranceTile.transform.position.x - (tileSize.x * (int)(entranceRoomDimensions.x / 2));
        float z = entranceTile.transform.position.z + tileSize.z;

        //from here, need to create a series of connected rooms
        Dictionary<Vector2, List<ETileBoundaryCardinal>> pathBoundaries = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
        TileSelector.UpdateOpeningList(ref pathBoundaries, new Vector2(0, 0), ETileBoundaryCardinal.North);
        TileSelector.UpdateOpeningList(ref pathBoundaries, new Vector2(0, 0), ETileBoundaryCardinal.South);
        //the opening of the created room that we need to connect to
        Vector2 connectPoint = new Vector2(x, z);

        int roomsToMake = UnityEngine.Random.Range(2, 4);
        for (int i = 0; i < roomsToMake; i++)
        {
            //making the small path that connects the previous room to this one
            var path = TileSelector.CreateRoom(currentBiome, pathDimensions, new Vector3(connectPoint.x, 0, connectPoint.y), pathBoundaries, m_tileScale, default, false);
            //need to make the room now
            connectPoint.x = path[0].transform.position.x - (tileSize.x * (int)(pathDimensions.x / 2));
            connectPoint.y = path[0].transform.position.z + tileSize.z;

            var roomControllerObject = GameObject.Instantiate(eliteRoomePrefab);

            //generate at least a 2x2 room
            Vector2 roomSize = new Vector2(2, 2);
            //creating combat room
            int entrancePos = UnityEngine.Random.Range(0, (int)roomSize.x);
            int exitPos = UnityEngine.Random.Range(0, (int)roomSize.x);
            Dictionary<Vector2, List<ETileBoundaryCardinal>> combatRoomBoundaries = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
            TileSelector.UpdateOpeningList(ref combatRoomBoundaries, new Vector2(entrancePos, 0), ETileBoundaryCardinal.South);
            TileSelector.UpdateOpeningList(ref combatRoomBoundaries, new Vector2(exitPos, roomSize.y - 1), ETileBoundaryCardinal.North);
            connectPoint.x -= tileSize.x * entrancePos;
            var room = TileSelector.CreateRoom(currentBiome, roomSize, new Vector3(connectPoint.x, 0, connectPoint.y), combatRoomBoundaries, m_tileScale, default, false);
            //int index = (exitPos * (int)roomSize.x-1) + (int)roomSize.y-1;
            int index = (int)roomSize.y - 1 * (int)roomSize.y + exitPos;
            connectPoint.x = room[index].transform.position.x - (tileSize.x * (int)(pathDimensions.x / 2));
            connectPoint.y = room.Last().transform.position.z + tileSize.z;

            roomControllerObject.transform.position = room[0].transform.position;
            var roomController = roomControllerObject.GetComponent<EliteCombatRoomController>();
            var tileGen = entranceTile.GetComponent<TileGenerator>();

            roomController.SetRoomTiles(room, tileGen.SelectTileScriptableObject(currentBiome));
            var startTriggerPos = path[0].transform.position;
            startTriggerPos.z += tileSize.z / 2;
            startTriggerPos.y += m_terrainGenerator.yTerrainPOS;
            var triggerSize = tileSize;
            triggerSize.z = 5;
            triggerSize.y = triggerSize.x;
            roomController.SetEntranceTrigger(startTriggerPos, triggerSize);

            var exitTriggerPos = new Vector3(connectPoint.x, room[index].transform.position.y, connectPoint.y - (tileSize.z / 2));
            exitTriggerPos.y += m_terrainGenerator.yTerrainPOS;
            roomController.SetExitTrigger(exitTriggerPos, triggerSize);

            level.Tiles.AddRange(path);
            level.Tiles.AddRange(room);
        }

        //add end room here
        var lastPath = TileSelector.CreateRoom(currentBiome, pathDimensions, new Vector3(connectPoint.x, 0, connectPoint.y), pathBoundaries, m_tileScale, default, false);
        connectPoint.x = lastPath[0].transform.position.x - (tileSize.x * (int)(pathDimensions.x / 2));
        connectPoint.y = lastPath[0].transform.position.z + tileSize.z;
        level.Tiles.AddRange(lastPath);
        //Creating the boss room 
        {
            var roomControllerObject = GameObject.Instantiate(eliteRoomePrefab);
            Vector2 roomSize = new Vector2(3,3);
            int entrancePos = UnityEngine.Random.Range(0, (int)roomSize.x);
            Dictionary<Vector2, List<ETileBoundaryCardinal>> combatRoomBoundaries = new Dictionary<Vector2, List<ETileBoundaryCardinal>>();
            TileSelector.UpdateOpeningList(ref combatRoomBoundaries, new Vector2(entrancePos, 0), ETileBoundaryCardinal.South);
            connectPoint.x -= tileSize.x * entrancePos;
            var room = TileSelector.CreateRoom(currentBiome, roomSize, new Vector3(connectPoint.x, 0, connectPoint.y), combatRoomBoundaries, m_tileScale, default, false);
            connectPoint.x = lastPath[0].transform.position.x - (tileSize.x * (int)(pathDimensions.x / 2));
            connectPoint.y = lastPath[0].transform.position.z + tileSize.z;
            roomControllerObject.transform.position = room[0].transform.position;
            var roomController = roomControllerObject.GetComponent<EliteCombatRoomController>();
            var tileGen = entranceTile.GetComponent<TileGenerator>();

            roomController.SetRoomTiles(room, tileGen.SelectTileScriptableObject(currentBiome));
            var startTriggerPos = lastPath[0].transform.position;
            startTriggerPos.z += tileSize.z / 2;
            startTriggerPos.y += m_terrainGenerator.yTerrainPOS;
            var triggerSize = tileSize;
            triggerSize.z = 5;
            triggerSize.y = triggerSize.x;
            roomController.SetEntranceTrigger(startTriggerPos, triggerSize);
            roomController.MarkAsFinalBossRoom();
            level.Tiles.AddRange(room);
        }

        level.BakeNavMesh();
        Vector3 playerSpawnPoint = entranceTile.transform.position;
        playerSpawnPoint.y += m_terrainGenerator.yTerrainPOS;
        level.SetPlayerSpawnPoint(playerSpawnPoint);
        return 0;
    }

    void CreateWindStreamTrailForCriticalPath(Level level, SBranch criticalPath)
    {
        //get critical path tiles
        List<LevelTile> criticalPathTiles = new List<LevelTile>();
        criticalPathTiles.AddRange(level.Tiles.Take(criticalPath.tiles.Count));

        GameObject windStreamContainer = new GameObject("WindStreamContainer");
        windStreamContainer.transform.SetParent(level.transform);
        //windStreamContainer = Instantiate(windStreamContainer);
        List<SWindStreamData> windStreamList = new List<SWindStreamData>();
        for (int iWind = 0; iWind < criticalPathTiles.Count; iWind++)
        {
            SWindStreamData windStreamData = new SWindStreamData();
            windStreamData.windStreamPrefab = windStreamPrefab;
            windStreamData.speed = UnityEngine.Random.Range(2f, 4f); ;
            windStreamList.Add(windStreamData);
        }
        //create spline and knots along the cirtical path
        //create a spline containers for each tile with 1 spline each
        List<SplineContainer> splineContainerList = new List<SplineContainer>();
        List<Spline> windSpline = new List<Spline>();
        for (int sc = 0; sc < criticalPathTiles.Count; sc++)
        {
            splineContainerList.Add(windStreamContainer.AddComponent<SplineContainer>());
        }
        //randomize knot position and stagger each spline to start on the next one
        int tileCount = 0;
        int counter = 0;
        foreach (var tile in criticalPathTiles)
        {

            //skips every other tile to have a more spread spline along the path
            foreach (var splineContainer in splineContainerList)
            {
                foreach (var spline in splineContainer.Splines)
                {
                    Vector3 windPos = new Vector3();
                    windPos.x = UnityEngine.Random.Range(tile.transform.position.x - 2, tile.transform.position.x + 2); //tile.transform.position.x;
                    windPos.z = UnityEngine.Random.Range(tile.transform.position.z - 2, tile.transform.position.z + 2); //tile.transform.position.z;
                    windPos.y = UnityEngine.Random.Range(tile.transform.position.y + 3, tile.transform.position.y + 6);
                    spline.Add(new BezierKnot(windPos));
                }

                if (tileCount == counter)
                {
                    counter = 0;
                    break;
                }
                counter++;
            }
            tileCount++;
        }
        //smooth the curve of the spline
        foreach (SplineContainer splineCont in splineContainerList)
        {
            foreach (Spline spline in splineCont.Splines)
            {
                spline.SetTangentMode(new SplineRange(0, spline.Count), TangentMode.AutoSmooth);
            }
        }

        //create wind objects and add it to a splineContainer
        int i = 0;
        for (int w = 0; w < windStreamList.Count; w++)
        {
            SplineContainer splineContianerToUse = splineContainerList[i];
            Vector3 knotPOS = splineContianerToUse.EvaluatePosition(0, 0);
            SWindStreamData sw = windStreamList[w];
            GameObject windObj = Instantiate(windStreamList[w].windStreamPrefab, knotPOS, Quaternion.identity);
            windObj.transform.SetParent(windStreamContainer.transform);

            sw.splineAnimate = windObj.GetComponent<SplineAnimate>();
            sw.splineAnimate.Container = splineContianerToUse;
            sw.splineAnimate.MaxSpeed = sw.speed;
            sw.splineAnimate.Play();
            windStreamList[w] = sw;
            if (i < splineContainerList.Count - 1)
            {
                i++;
            }
            else
            {
                i = 0;
            }
        }

        //create box colider at the exit to remove the trail. needed because it will leave a trail from the exit to the start point
        BoxCollider ForceFadeBoxCollider = GetComponent<BoxCollider>();
        ForceFadeBoxCollider.isTrigger = true;
        Vector3 tileSize = CalculatePrefabSize(criticalPathTiles[^1].gameObject);
        ForceFadeBoxCollider.size = new Vector3(tileSize.x, tileSize.x, tileSize.z);
        ForceFadeBoxCollider.center = criticalPathTiles[^1].transform.position;


    }
    void OnTriggerEnter(Collider other)
    {
        //turn off windstream trail
        TrailRenderer trailRenderer;
        if (other.gameObject.TryGetComponent<TrailRenderer>(out trailRenderer))
        {
            trailRenderer.emitting = false;
        }
    }
    void OnTriggerStay(Collider other)
    {
        //turn off windstream trail
        TrailRenderer trailRenderer;
        if (other.gameObject.TryGetComponent<TrailRenderer>(out trailRenderer))
        {
            trailRenderer.emitting = false;
        }
    }

    Vector3 CalculatePrefabSize(GameObject objectToCalc)
    {
        Vector3 size = new Vector3();
        GameObject tempGO = Instantiate(objectToCalc, transform.position, objectToCalc.transform.rotation, transform);
        Vector3 newScale = new Vector3
            (
                (1 / transform.localScale.x) * tempGO.transform.localScale.x,
                (1 / transform.localScale.y) * tempGO.transform.localScale.y,
                (1 / transform.localScale.z) * tempGO.transform.localScale.z
            );

        tempGO.transform.localScale = newScale;
        Renderer prefabRenderer = tempGO.GetComponentInChildren<Renderer>();
        size = prefabRenderer.bounds.size;
        Destroy(tempGO);
        return size;
    }

    void ApplyDifficultyModifiers()
    {
        m_minTileCount = (uint)(((float)m_minTileCount) * GameManager.Instance.DifficultyManager.GetValue<float>("LevelGenerationDifficultySettings", "LevelLength"));
        m_maxTileCount = (uint)(((float)m_maxTileCount) * GameManager.Instance.DifficultyManager.GetValue<float>("LevelGenerationDifficultySettings", "LevelLength"));

        m_minBranchCount = (uint)(((float)m_minBranchCount) * GameManager.Instance.DifficultyManager.GetValue<float>("LevelGenerationDifficultySettings", "BranchFrequency"));
        m_maxBranchCount = (uint)(((float)m_maxBranchCount) * GameManager.Instance.DifficultyManager.GetValue<float>("LevelGenerationDifficultySettings", "BranchFrequency"));

        m_minBranchLength = (uint)(((float)m_minBranchLength) * GameManager.Instance.DifficultyManager.GetValue<float>("LevelGenerationDifficultySettings", "BranchLength"));
        m_maxBranchLength = (uint)(((float)m_maxBranchLength) * GameManager.Instance.DifficultyManager.GetValue<float>("LevelGenerationDifficultySettings", "BranchLength"));
        //TODO: CONSUMABLE SPAWNS, AND STAGE HAZARDS
    }
    int GenerateMidLevelRoom(ref List<SBranch> branches, ref Level level, ref SBranch branchOfRoom, int tileIndex, int width, int length, int startTileXPosInRoom = -1, int startTileZPosInRoom = -1)
    {
        // check for errors
        if (width <= 0 || length <= 0)// if either value is 0 or less, room cannot be generated
        {
            return 1;
        }
        if (startTileXPosInRoom >= width || startTileZPosInRoom >= length || startTileXPosInRoom < -1 || startTileZPosInRoom < -1)// if start tile position would be outside of the room, if either value is exacly -1, their position will be randomized
        {
            return 2;
        }

        if (startTileXPosInRoom == -1)
        {
            startTileXPosInRoom = UnityEngine.Random.Range(0, width);
        }
        if (startTileZPosInRoom == -1)
        {
            startTileZPosInRoom = UnityEngine.Random.Range(0, length);
        }

        // initialize values that will be used
        Vector2Int entranceTilePos = new Vector2Int(int.MaxValue, int.MaxValue);

        Vector2Int exitTilePos = new Vector2Int(int.MaxValue, int.MaxValue);

        Vector2Int startTilePos = new Vector2Int(branchOfRoom.tiles[tileIndex - 1].GetMapXPos(), branchOfRoom.tiles[tileIndex - 1].GetMapZPos());

        int criticalPathIndex = -1;

        for (int i = 0; i < branches.Count; i++)
        {
            if (branches[i].isCriticalPath)
            {
                criticalPathIndex = i;
                break;
            }
        }

        // set to the position of the first tile on the critical path
        entranceTilePos = new Vector2Int(branches[criticalPathIndex].tiles[0].GetMapXPos(), branches[criticalPathIndex].tiles[0].GetMapZPos());

        // set to the position of the alst tile on the critical path
        exitTilePos = new Vector2Int(branches[criticalPathIndex].tiles[branches[criticalPathIndex].tiles.Count - 1].GetMapXPos(), branches[criticalPathIndex].tiles[branches[criticalPathIndex].tiles.Count - 1].GetMapZPos());

        // ensure tile positions were found correctly
        if (entranceTilePos.x == int.MaxValue || exitTilePos.x == int.MaxValue) // entrance and exit tiles were not found
        {
            int errorOccured = 8;
            errorOccured++;
            return 3;
        }


        // visualization tools
        int left = startTileXPosInRoom;
        int right = (width - startTileXPosInRoom) - 1;

        int down = startTileZPosInRoom;
        int up = (length - startTileZPosInRoom) - 1;


        Vector2Int roomBottomLeft = new Vector2Int(startTilePos.x - left, startTilePos.y - down);

        Vector2Int roomTopRight = new Vector2Int(startTilePos.x + right, startTilePos.y + up);


        if (entranceTilePos.x >= roomBottomLeft.x - 1 && entranceTilePos.x <= roomTopRight.x + 1 && entranceTilePos.y >= roomBottomLeft.y - 1 && entranceTilePos.y <= roomTopRight.y + 1)
        {
            // entrance tile is within or adjacent to the bounds of the room
            return 4; // return error 4 for now
        }
        if (exitTilePos.x >= roomBottomLeft.x - 1 && exitTilePos.x <= roomTopRight.x + 1 && exitTilePos.y >= roomBottomLeft.y - 1 && exitTilePos.y <= roomTopRight.y + 1)
        {
            // exit tile is within or adjacent to the bounds of the room
            return 5; // return error 5 for now
        }

        SBranch newBranch = new SBranch();

        newBranch.isCriticalPath = false;
        newBranch.turns = new List<bool>();
        newBranch.branchPositions = new List<bool>();
        newBranch.tiles = new List<LevelTile>();


        for (int x = roomBottomLeft.x; x <= roomTopRight.x; x++)
        {
            for (int y = roomBottomLeft.y; y <= roomTopRight.y; y++)
            {
                LevelTile newTile = new LevelTile();
                int specificBranch = -1;
                int overlappedIndex = -1;
                if (level.CheckPosition(x, y) == false)
                {
                    specificBranch = -1;
                    for (int b = 0; b < branches.Count; b++)
                    {
                        int tempIndex = GetIndexOfTileInBranchAtPosition(branches[b], x, y);
                        if (tempIndex != -1)
                        {
                            overlappedIndex = tempIndex;
                            specificBranch = b;
                            break;
                        }
                    }
                    if (overlappedIndex == -1)
                    {
                        return 6; // something very strange occured, likely an error in GetTileIndexAtPosition()
                    }
                    else
                    {
                        // override the existing tile
                        newTile.SetTile(branches[specificBranch].tiles[overlappedIndex]);
                    }
                }
                else
                {
                    // place a new tile
                    //newTile = new LevelTile();
                }

                newTile.SetTileType(ETileType.Room);

                // set joint types as needed
                if (newTile.GetNorthSide() == ETileJointType.None/* || newTile.GetNorthSide() == ETileJointType.Undefined*/)
                {
                    if (y == roomTopRight.y)
                    {
                        // tile is on top of room
                        newTile.SetNorthSide(ETileJointType.None);
                    }
                    else
                    {
                        newTile.SetNorthSide(ETileJointType.RoomToRoom);
                    }
                }
                if (newTile.GetEastSide() == ETileJointType.None /*|| newTile.GetEastSide() == ETileJointType.Undefined*/)
                {
                    if (x == roomTopRight.x)
                    {
                        // tile is on far right of room
                        newTile.SetEastSide(ETileJointType.None);
                    }
                    else
                    {
                        newTile.SetEastSide(ETileJointType.RoomToRoom);
                    }
                }
                if (newTile.GetSouthSide() == ETileJointType.None/* || newTile.GetSouthSide() == ETileJointType.Undefined*/)
                {
                    if (y == roomBottomLeft.y)
                    {
                        // tile is on bottom of room
                        newTile.SetSouthSide(ETileJointType.None);
                    }
                    else
                    {
                        newTile.SetSouthSide(ETileJointType.RoomToRoom);
                    }
                }
                if (newTile.GetWestSide() == ETileJointType.None /*|| newTile.GetWestSide() == ETileJointType.Undefined*/)
                {
                    if (x == roomBottomLeft.x)
                    {
                        // tile is on far left of room
                        newTile.SetWestSide(ETileJointType.None);
                    }
                    else
                    {
                        newTile.SetWestSide(ETileJointType.RoomToRoom);
                    }
                }

                newTile.SetMapXPos(x);
                newTile.SetMapZPos(y);

                // only add to the new branch if the tile was created new and not overwritten
                if (overlappedIndex == -1)
                {
                    newBranch.tiles.Add(newTile);
                }
                else
                {
                    branches[specificBranch].tiles[overlappedIndex].SetTile(newTile);
                }
            }
        }

        branches.Add(newBranch); // add the new branch here because it will be checked

        // scan rows of room from left to right
        for (int x = roomBottomLeft.x; x <= roomTopRight.x; x++)
        {
            // scan bottom row of room
            if (level.CheckPosition(x, roomBottomLeft.y - 1) == false)
            {
                // a tile exists below the room at x
                Vector2Int indexes = GetIndexOfTile(ref branches, x, roomBottomLeft.y - 1);
                ETileType otherTileType = ETileType.Straight;
                if (indexes.x != -1)
                {
                    otherTileType = branches[indexes.x].tiles[indexes.y].GetTileType();
                    if (otherTileType == ETileType.Room)
                    {
                        // ensures room tiles aren't treated as non room tiles
                        branches[indexes.x].tiles[indexes.y].SetNorthSide(ETileJointType.RoomToRoom);
                    }
                    else
                    {
                        // set the tile below to have its north side be TileToRoom
                        branches[indexes.x].tiles[indexes.y].SetNorthSide(ETileJointType.TileToRoom);
                    }
                }
                else
                {
                    return 7; // something strange occured
                }
                indexes = GetIndexOfTile(ref branches, x, roomBottomLeft.y);
                if (indexes.x != -1)
                {
                    //otherTileType = branches[indexes.x].tiles[indexes.y].GetTileType();
                    if (otherTileType == ETileType.Room)
                    {
                        // ensures room tiles aren't treated as non room tiles
                        branches[indexes.x].tiles[indexes.y].SetSouthSide(ETileJointType.RoomToRoom);
                    }
                    else
                    {
                        // set the tile at the bottom of room to have its south side be RoomToTile
                        branches[indexes.x].tiles[indexes.y].SetSouthSide(ETileJointType.RoomToTile);
                    }
                }
                else
                {
                    return 7;
                }
            }
            // scan top row of room
            if (level.CheckPosition(x, roomTopRight.y + 1) == false)
            {
                // a tile exists above the room at x
                Vector2Int indexes = GetIndexOfTile(ref branches, x, roomTopRight.y + 1);
                ETileType otherTileType = ETileType.Straight;
                if (indexes.x != -1)
                {
                    otherTileType = branches[indexes.x].tiles[indexes.y].GetTileType();
                    if (otherTileType == ETileType.Room)
                    {
                        // ensures room tiles aren't treated as non room tiles
                        branches[indexes.x].tiles[indexes.y].SetSouthSide(ETileJointType.RoomToRoom);
                    }
                    else
                    {
                        // set the tile above to have its south side be TileToRoom
                        branches[indexes.x].tiles[indexes.y].SetSouthSide(ETileJointType.TileToRoom);
                    }
                }
                else
                {
                    return 7;
                }
                indexes = GetIndexOfTile(ref branches, x, roomTopRight.y);
                if (indexes.x != -1)
                {
                    //otherTileType = branches[indexes.x].tiles[indexes.y].GetTileType();
                    if (otherTileType == ETileType.Room)
                    {
                        // ensures room tiles aren't treated as non room tiles
                        branches[indexes.x].tiles[indexes.y].SetNorthSide(ETileJointType.RoomToRoom);
                    }
                    else
                    {
                        // set the tile at the top of room to have its north side be RoomToTile
                        branches[indexes.x].tiles[indexes.y].SetNorthSide(ETileJointType.RoomToTile);
                    }
                }
                else
                {
                    return 7;
                }
            }
        }

        // scan columns of room from bottom to top
        for (int y = roomBottomLeft.y; y <= roomTopRight.y; y++)
        {
            // scan left column of room
            if (level.CheckPosition(roomBottomLeft.x - 1, y) == false)
            {
                // a tile exists left of the room at y
                Vector2Int indexes = GetIndexOfTile(ref branches, roomBottomLeft.x - 1, y);
                ETileType otherTileType = ETileType.Straight;
                if (indexes.x != -1)
                {
                    otherTileType = branches[indexes.x].tiles[indexes.y].GetTileType();
                    if (otherTileType == ETileType.Room)
                    {
                        // ensures room tiles aren't treated as non room tiles
                        branches[indexes.x].tiles[indexes.y].SetEastSide(ETileJointType.RoomToRoom);
                    }
                    else
                    {
                        // set the tile to the left to have its east side be TileToRoom
                        branches[indexes.x].tiles[indexes.y].SetEastSide(ETileJointType.TileToRoom);
                    }
                }
                else
                {
                    return 7;
                }
                indexes = GetIndexOfTile(ref branches, roomBottomLeft.x, y);
                if (indexes.x != -1)
                {
                    //otherTileType = branches[indexes.x].tiles[indexes.y].GetTileType();
                    if (otherTileType == ETileType.Room)
                    {
                        // ensures room tiles aren't treated as non room tiles
                        branches[indexes.x].tiles[indexes.y].SetWestSide(ETileJointType.RoomToRoom);
                    }
                    else
                    {
                        // set the tile on the left of room to have its west side be RoomToTile
                        branches[indexes.x].tiles[indexes.y].SetWestSide(ETileJointType.RoomToTile);
                    }
                }
            }
            // scan right column of room
            if (level.CheckPosition(roomTopRight.x + 1, y) == false)
            {
                // a tile exists right of the room at y
                Vector2Int indexes = GetIndexOfTile(ref branches, roomTopRight.x + 1, y);
                ETileType otherTileType = ETileType.Straight;
                if (indexes.x != -1)
                {
                    otherTileType = branches[indexes.x].tiles[indexes.y].GetTileType();
                    if (otherTileType == ETileType.Room)
                    {
                        // ensures room tiles aren't treated as non room tiles
                        branches[indexes.x].tiles[indexes.y].SetWestSide(ETileJointType.RoomToRoom);
                    }
                    else
                    {
                        // set the tile to the right to have its west side be TileToRoom
                        branches[indexes.x].tiles[indexes.y].SetWestSide(ETileJointType.TileToRoom);
                    }
                }
                else
                {
                    return 7;
                }
                indexes = GetIndexOfTile(ref branches, roomTopRight.x, y);
                if (indexes.x != -1)
                {
                    //otherTileType = branches[indexes.x].tiles[indexes.y].GetTileType();
                    if (otherTileType == ETileType.Room)
                    {
                        // ensures room tiles aren't treated as non room tiles
                        branches[indexes.x].tiles[indexes.y].SetEastSide(ETileJointType.RoomToRoom);
                    }
                    else
                    {
                        // set the tile on the right of room to have its east side be RoomToTile
                        branches[indexes.x].tiles[indexes.y].SetEastSide(ETileJointType.RoomToTile);
                    }
                }
            }
        }



        // cache the positions of the new "branch" (room)

        for (int i = 0; i < newBranch.tiles.Count; i++)
        {
            level.CachePosition(newBranch.tiles[i].GetMapXPos(), newBranch.tiles[i].GetMapZPos());
        }

        return 0;
    }

    int GetIndexOfTileInBranchAtPosition(SBranch branch, int x, int y)
    {
        for (int i = 0; i < branch.tiles.Count; i++)
        {
            if (branch.tiles[i].GetMapXPos() == x && branch.tiles[i].GetMapZPos() == y)
            {
                return i;
            }
        }
        return -1;
    }

    Vector2Int GetIndexOfTile(ref List<SBranch> branches, int x, int y)
    {
        for (int b = 0; b < branches.Count; b++)
        {
            for (int i = 0; i < branches[b].tiles.Count; i++)
            {
                if (branches[b].tiles[i].GetMapXPos() == x && branches[b].tiles[i].GetMapZPos() == y)
                {
                    return new Vector2Int(b, i); // bisexuality is cool
                }
            }
        }
        return new Vector2Int(-1, -1);
    }


    void ShuffleBoolList(ref List<bool> list, int numTrues, int numFalses)
    {
        if (list == null)
        {
            list = new List<bool>();
        }
        else
        {
            list.Clear();
        }

        int total = numTrues + numFalses;

        for (int i = 0; i < total; i++)
        {
            if (numTrues == 0)
            {
                list.Add(false);
                numFalses--;
                continue;
            }
            if (numFalses == 0)
            {
                list.Add(true);
                numTrues--;
                continue;
            }

            float isTrueOdds = numTrues * 100.0f / (numTrues + numFalses);

            float isTrueRand = UnityEngine.Random.Range(1.0f, 100.0f);

            if (isTrueRand <= isTrueOdds)
            {
                list.Add(true);
                numTrues--;
            }
            else
            {
                list.Add(false);
                numFalses--;
            }
        }
    }

    bool CheckParameters(bool fix = false)
    {
        // check that parameters are safe

        //if (m_minTileCount > m_maxTileCount ||          
        //    m_minTileCount <= 1 ||                      
        //    m_minTurnCount > m_maxTurnCount ||          
        //    m_maxTurnCount > m_maxTileCount ||      
        //    m_minBranchCount > m_maxBranchCount ||      
        //    m_maxBranchCount > m_minTileCount * 2 ||    
        //    m_maxBranchDepth > m_minTileCount / 2 ||      // would result in a level being too wide compared to length
        //    m_minBranchLength > m_maxBranchLength)      
        //{
        //    return false;
        //}

        // if min and max are ordered incorrectly, it is assumed that the minimum is correct and the maximum is incorrect, thus the maximum is set to be equal to the minimum

        // make sure minimum length is at least 2
        if (m_minTileCount <= 1)
        {
            if (fix)
            {
                m_minTileCount = 2;
            }
            else
            {
                return false;
            }
        }

        // make sure tile count min and max are in the right order
        if (m_maxTileCount < m_minTileCount)
        {
            if (fix)
            {
                m_maxTileCount = m_minTileCount;
            }
            else
            {
                return false;
            }
        }

        // make sure turn count min and max are in the right order
        if (m_maxTurnCount < m_minTurnCount)
        {
            if (fix)
            {
                m_maxTurnCount = m_minTurnCount;
            }
            else
            {
                return false;
            }
        }

        // make sure there cannot be more turns than there are tiles
        if (m_maxTileCount < m_minTurnCount)
        {
            if (fix)
            {
                m_minTurnCount = m_maxTileCount;
            }
            else
            {
                return false;
            }
        }
        if (m_maxTileCount < m_maxTurnCount)
        {
            if (fix)
            {
                m_maxTurnCount = m_maxTileCount;
            }
            else
            {
                return false;
            }
        }

        if (allowBranchlessLevels == false)
        {
            // make sure that at least one branch will attempt to generate
            if (m_minBranchCount <= 0)
            {
                if (fix)
                {
                    m_minBranchCount = 1;
                }
                else
                {
                    return false;
                }
            }
        }

        // make sure there are not more branches than there are tiles
        if (m_maxTileCount * 2 < m_minBranchCount)
        {
            if (fix)
            {
                m_minBranchCount = m_maxTileCount * 2;
            }
            else
            {
                return false;
            }
        }

        // make sure branch count min and max are in the right order
        if (m_maxBranchCount < m_minBranchCount)
        {
            if (fix)
            {
                m_maxBranchCount = m_minBranchCount;
            }
            else
            {
                return false;
            }
        }

        // make sure that branch length min and max are in the correct order
        if (m_maxBranchLength < m_minBranchLength)
        {
            if (fix)
            {
                m_maxBranchLength = m_minBranchLength;
            }
            else
            {
                return false;
            }
        }

        return true;
    }

    bool ForceGenerateBranch(ref Level level, ref SBranch criticalPath, ref List<SBranch> levelBranches)
    {
        bool aBranchWasGenerated = false;

        //List<int> attemptedPositions; // 0 = no branch, 1 = branch, 2 = invalid location (couldn't generate branch)

        List<bool> triedPositions = new List<bool>();

        CheckParameters(); // extra check for safety

        bool firstRun = true;

        int DEBUG_NUM_ATTEMPTS_TO_FORCE_GENERATE_BRANCH = 0;

        do
        {
            int numBranches = m_numberOfBranches;
            int numBlanks = m_numberOfTiles * 2 - m_numberOfBranches;
            int total = numBranches + numBlanks;
            List<bool> tempList = new List<bool>();

            for (int i = 0; i < total; i++)
            {
                if (firstRun == false && triedPositions[i])
                {
                    tempList.Add(false);
                    numBlanks--;
                    continue;
                }

                if (numBranches == 0)
                {
                    tempList.Add(false);
                    numBlanks--;
                    if (firstRun)
                    {
                        triedPositions.Add(false);
                    }
                    // only set to be false to fill out space if needed
                    continue;
                }
                if (numBlanks == 0)
                {
                    tempList.Add(true);
                    numBranches--;
                    if (firstRun)
                    {
                        triedPositions.Add(true);
                    }
                    else
                    {
                        triedPositions[i] = true;
                        // switch to true to mark that the index has already been tried
                    }
                    continue;
                }

                float isBranchOdds = numBranches * 100.0f / (numBranches + numBlanks);

                float isBranchRand = UnityEngine.Random.Range(1.0f, 100.0f);

                if (isBranchRand <= isBranchOdds)
                {
                    tempList.Add(true);
                    numBranches--;
                    if (firstRun)
                    {
                        triedPositions.Add(true);
                    }
                    else
                    {
                        triedPositions[i] = true;
                    }
                }
                else
                {
                    tempList.Add(false);
                    numBlanks--;
                    if (firstRun)
                    {
                        triedPositions.Add(false);
                    }
                }


            }

            // attempt to generate the branch(es)
            for (int i = 0; i < tempList.Count; i++)
            {
                if(tempList[i])
                {

                SBranch newBranch = new SBranch();
                newBranch.isCriticalPath = false;
                newBranch.turns = new List<bool>();
                newBranch.branchPositions = new List<bool>();
                newBranch.tiles = new List<LevelTile>();
                ETileJointDirection branchDirection;
                int tileIndex = i;
                    if (i < criticalPath.branchPositions.Count / 2)
                    {
                        branchDirection = criticalPath.tiles[tileIndex + 1].GetOpenJoint(1);
                    }
                    else
                    {
                        // second side generation
                        tileIndex -= (criticalPath.branchPositions.Count / 2);
                        if (criticalPath.branchPositions[tileIndex] == true) // checks if the other side has already generated a branch
                        {
                            // if the other side has already been used, get the first open joint, it will be the last one available
                            branchDirection = criticalPath.tiles[tileIndex + 1].GetOpenJoint(1);
                        }
                        else
                        {
                            branchDirection = criticalPath.tiles[tileIndex + 1].GetOpenJoint(2);
                        }

                    }

                    if(aBranchWasGenerated == false)
                    {
                        aBranchWasGenerated = CacheBranchOffOf(ref level, ref newBranch, branchDirection, ref criticalPath, tileIndex + 1);
                        if(aBranchWasGenerated)
                        {
                            levelBranches.Add(newBranch);
                        }
                    }
                    else if(CacheBranchOffOf(ref level, ref newBranch, branchDirection, ref criticalPath, tileIndex + 1))
                    {
                        levelBranches.Add(newBranch);
                    }

                }
            }
            DEBUG_NUM_ATTEMPTS_TO_FORCE_GENERATE_BRANCH++;

        } while (aBranchWasGenerated == false);

        //Debug.Log("Attempts taken to force generate a branch: " + DEBUG_NUM_ATTEMPTS_TO_FORCE_GENERATE_BRANCH);

        return true;
    }

}