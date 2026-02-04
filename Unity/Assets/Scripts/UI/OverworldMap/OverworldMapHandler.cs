using HonkSceneTools;
using SavingInterfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.AppUI.UI;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using Button = UnityEngine.UIElements.Button;
using Random = UnityEngine.Random;

// File Created: 25/09/13
// Author: Filipe Botelho
// This file will Handle the logic for the overworld map.
// - New runs will generate a random map
// - Random nodes bassed on odds will fill the map
// - Lines will generate between nodes
// - Clicking nodes will generate a map
// - Player can only pick attached nodes
//
// Ver. 0.01
// 25/09/13: Filipe B
// + Overworld map handler
// + line connecter handler
// + Random Map generation
// + Node prefabs for map
// + temp sprites for nodes
//
// 25/09/14: Filipe B
// + OverworldMapHandler Code Cleanup
// + added all floors and nodes into a single Dictionary to make it more dynamic
//
// 25/09/15: Filipe B
// ~ OverworldMapHandler clean up
// + OverworldMapHandler more dynamic, can add and remove nodes and floors on the fly
// + added Accessible bool to nodes
//
// 25/09/16: FB
// + GooseLine start
// + Improved Node positions, added more variety to node position to make it less grid like, also made it scale to the screen size
// + Goose Army Line, Added a line that the goose army can overrun a node
//
// 25/09/17: FB
// + Can Pick any attached nodes
// 
// 25/09/18: FB
// + added a trigger to open the map
//
// 25/10/04: FB
// ~ Refactor code to use UI toolkit
//
// 25/10/09: FB
// + use SO data based on passed in param biome to generate map
// + Hooked up Levelgenerator in GenerateNewLevel to generate a level based on the node type
// ~ fixed line not clearing on new map
//
// 25/10/13: FB
// + Boss icons for the current biome loaded from SO
//
// 26/10/13: Michael Vogl
// + Replaced old scene loading interface with new one after merge
//
// 06/11/13: Felix Turgeon
// + Added new ApplyDifficultyModifiers function that modifies the weights of rest and elite levels based on the current difficulty 
//
// 06/11/13: Felix Turgeon
// + updated  ApplyDifficultyModifiers to properly modify values
//
// 25/11/24: Felix Turgeon
// + added OnDestroy function to ensure instance is properly cleared
//
// 28/11/24: Felix Turgeon
// + Added Goose wall difficulty modifier
//
// 25/12/03: Filipe B
// + connectedNodes.connectingLine.SendToBack(); make lines draw behind the nodes
// + gooseLine.SendToBack(); draw lines on top of goose line
// + RangerHatSetup() change the ranger hat colour based on class
// 
// 26/01/23: Felix Turgeon
// + Added ISavable interface and started saving and loading data
//
// 26/01/24: Felix Turgeon
// + Minor changes to enable saving and loading of map data
//
// 26/01/26: Felix Turgeon
// + swapped order of loading operations to properly set node type when resuming a run
//
// 27/01/26: Felix Turgeon
// + updated enableConnectedNodes() to handle a case where the player isn't on the map yet (eg switching biomes, then reloading the game)
// + Added checks to ensure floorNodesList isn't accessed with a negative goose wall value
//
// 26/02/04: Filipe B
// + ProgressionManager.Instance.IncrementItemProgression in load level
//
// SMapNode
// Used in SFloor to dictate what type of node should spawn and it's probability
[System.Serializable]
public struct SMapNode
{
    [SerializeField] public ENodeType nodeType;
    [Range(0, 100)]
    [SerializeField] public int nodeProbabilityWeight;
}
// SFloor
// Dynamicly create the number of floors, the number of nodes on said floor and the type of nodes that should spawn
[System.Serializable]
public struct SFloor
{
    [SerializeField] string floorName;
    [SerializeField] public int numberOfNodesOnThisFloor;
    [SerializeField] public List<SMapNode> nodeTypesForThisFloor;
}
// SNodeData
// used to match the node type with the node icon 
//TODO switch to ScriptableObject
[System.Serializable]
public struct SNodeData
{
    [SerializeField] public ENodeType nodeType;
    [SerializeField] public Sprite nodeIcon;
}
[System.Serializable]
public struct SMapData
{
    [SerializeField] public EBiome biome;
    [SerializeField] public OverworldMapScriptableObject mapScriptableObject;
}

// ENodeType
// all current types of nodes
public enum ENodeType
{
    NormalCombat,
    EliteCombat,
    Rest,
    TimeTrial,
    Puzzle,
    Boss,
    Goosed,
    Closed,
    Ranger,
    MAX
}
// ConnectedNodes
// class to keep track of all nodes that are connected to eachother and the line it uses
public class ConnectedNodes
{
    public Button connectedNode1 { get; set; }
    public Button connectedNode2 { get; set; }
    public CustomLineElement connectingLine { get; set; }
}
//Current Biomes, list order matters
public enum EBiome
{
    Forest,
    Tundra,
    StJohn,
    MAX
}
public class OverworldMapHandler : MonoBehaviour, ISavable
{
    [Header("Debug Settings")]
    [SerializeField] bool DEBUG_OPEN_MAP = false;
    [SerializeField] EBiome DEBUG_BIOME;
    //used as a singleton
    public static OverworldMapHandler Instance { get; private set; }
    //UXML
    VisualElement mapContainer;     //main Container for the map
    VisualElement paperMap;         //Paper area of the map
    VisualElement mainScreenArea;   //player screen area
    VisualElement nodeArea;         //the area where the nodes and lines will spawn
    VisualElement gooseLine;        //the goose line that moves acros the map
    Button playerLocationNode;      //Track the players current node
    
    [SerializeField] public LevelGenerator levelGeneratorPrefab;
    [Header("Biome Settings")]
    [SerializeField] public List<SMapData> mapData = new List<SMapData>();
    //Setup Data
    [Header("Nodes Settings")]
    [SerializeField] public List<SNodeData> nodeData = new List<SNodeData>();//ref SNodeData
    //Containers
    List<SFloor> floorData = new List<SFloor>();     //ref SFloor
    Dictionary<int, List<Button>> floorNodesList = new Dictionary<int, List<Button>>(); //floor number and the list of nodes on said floor
    List<ConnectedNodes> connectedNodesList = new List<ConnectedNodes>();               //ref class ConnectedNodes
    List<Button> hasPulseEffectRegistered = new List<Button>();                         //list of nodes that has been given ToggleInClassList("PulseEffect")
    List<Button> closedNodes = new List<Button>();                                      //list of nodes that has been closed
    //Var
    [Header("Goose Line Settings")]
    [Range(0, 10)]
    [SerializeField] int gooseLineMovementDelay = 2;//Delay the goose line from moving after picking a node
    EBiome currentBiome;
    Color paperImageTint;
    int gooseArmyCurrentFloor = -1;                 //Track what floor the goose line is currently
    bool rangerActive = false;                      //used if the player is currently in a map node
    StyleLength defaultGooseLineWeight;
    int defaultGooseLineMovementDelay = 2;
    public ENodeType currentNodeType = ENodeType.NormalCombat;
    Sprite currentBossNodeIcon;
    private bool AfterLoadSave = false;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        if (DEBUG_OPEN_MAP)
        {
            Init(DEBUG_BIOME);
            ShowMap();
        }
    }
    void OnDestroy()
    {
        if (Instance != null && Instance == this)
        {
          Instance = null;
        }    
    }
    //initialize overworld map
    public void Init(EBiome biome,bool skipGeneration = false)
    {
        OverworldMapScriptableObject data = SelectOverworldMapScriptableObject(biome);
        if (data == null)
        {
            Debug.Log("OverworldMapHandler did not find OverworldMapScriptableObject");
            return;
        }
        floorData = data.floorData;
        if(!DEBUG_OPEN_MAP)
            ApplyDifficultyModifiers();
        currentBiome = data.biome;
        paperImageTint = data.imageTint;
        currentBossNodeIcon = data.bossNodeIcon;
        var root = GetComponent<UIDocument>().rootVisualElement;
        mapContainer = root.Q<VisualElement>("MapContainer");
        paperMap = root.Q<VisualElement>("PaperArea");
        paperMap.style.unityBackgroundImageTintColor = paperImageTint;
        mainScreenArea = root.Q<VisualElement>("MainScreenArea");
        nodeArea = root.Q<VisualElement>("NodeArea");
        gooseLine = root.Q<VisualElement>("GooseLine");
        defaultGooseLineWeight = gooseLine.style.width;
        if (!DEBUG_OPEN_MAP)
            defaultGooseLineMovementDelay = (int)(GameManager.Instance.DifficultyManager.GetValue<float>("OverworldDifficultySettings", "GooseWallSpeed"));
        //Blackout screen while level loads...TODO move this to game manager for a loading screen.
        mainScreenArea.AddToClassList("FadeOut");
        currentNodeType = ENodeType.NormalCombat;
        //create a VisualElement for each floor
        GenerateFloorAreas();
        //Create the map nodes for each floor
        if (!skipGeneration)
        {
            GenerateMapNodes();

            //Ajust node Positions once the UI elements are in place
            foreach (VisualElement floor in nodeArea.GetChildren<VisualElement>(false))
            {
                floor.RegisterCallback<GeometryChangedEvent, VisualElement>(AjustNodePOS, floor);
            }
            GenerateLineConnecters();
            gooseLine.SendToBack();
        }
    }
    //Reset and load a new map based on Biome param
    public void LoadNewMap(EBiome biome)
    {
        ResetMap();
        OverworldMapScriptableObject data = SelectOverworldMapScriptableObject(biome);
        if (data == null)
        {
            Debug.Log("OverworldMapHandler did not find OverworldMapScriptableObject");
            return;
        }

        floorData = data.floorData;
        currentBiome = data.biome;
        paperImageTint = data.imageTint;
        currentBossNodeIcon = data.bossNodeIcon;
        paperMap.style.unityBackgroundImageTintColor = paperImageTint;
        mainScreenArea.AddToClassList("FadeOut");
        currentNodeType = ENodeType.NormalCombat;
        //create a VisualElement for each floor
        GenerateFloorAreas();
        //Create the map nodes for each floor
        GenerateMapNodes();
        //Ajust node Positions once the UI elements are in place
        foreach (VisualElement floor in nodeArea.GetChildren<VisualElement>(false))
        {
            floor.RegisterCallback<GeometryChangedEvent, VisualElement>(AjustNodePOS, floor);
        }
        GenerateLineConnecters();
    }
    OverworldMapScriptableObject SelectOverworldMapScriptableObject(EBiome biome)
    {
        foreach (var data in mapData)
        {
            if (data.biome == biome)
            {
                return OverworldMapScriptableObject.Instantiate(data.mapScriptableObject);
            }
        }
        return null;
    }
    //called to generate a new level using the current node type set in the OnNodeClickHandler
    public void StartNewLevel(ENodeType forceLoadNodeType= ENodeType.MAX)
    {
        if(forceLoadNodeType!=ENodeType.MAX)
            currentNodeType = forceLoadNodeType;
        GenerateNewLevel(currentNodeType);
        mainScreenArea.RemoveFromClassList("FadeOut");
    }
    //generate a new level based on the node type param
    void GenerateNewLevel(ENodeType nodeType)
    {
        LevelGenerator levelGen = Instantiate(levelGeneratorPrefab, new Vector3(0, 0, 0), quaternion.identity);
        if (levelGen == null)
        {
            return;
        }
        //TODO levelGen.m_difficulty  = (Node type + floor number)
        levelGen.Init(nodeType, currentBiome);
        levelGen.GenerateLevel();
        levelGen.SpawnEnemies();
    }
    public void ToggleMap(ClickEvent clickEvent)
    {
        if (paperMap.ClassListContains("OpenMapAnim"))
        {
            HideMap();
        }
        else
        {
            ShowMap();
        }
    }
    public void ShowMap()
    {
        mainScreenArea.AddToClassList("FadeOut");
        paperMap.AddToClassList("OpenMapAnim");
        StartCoroutine(PopInLineEffect());
        enableConnectedNodes();
        if (rangerActive)
        {
            //when map is loaded from save file, the hat has the wrong position since nothing has a physical space yet. This fixes that
            if (AfterLoadSave)
            {
                playerLocationNode?.Add(RangerHatSetup());
                float gooseLineMovementIncrement = 0;
                if (gooseArmyCurrentFloor >= 0)
                {
                    foreach (var node in floorNodesList[gooseArmyCurrentFloor])
                    {
                        float rightEdgeOfNode = node.worldBound.x + node.worldBound.width;
                        if (gooseLineMovementIncrement < rightEdgeOfNode)
                        {
                            gooseLineMovementIncrement = rightEdgeOfNode;
                        }
                    }
                }
                gooseLine.style.width = (gooseLineMovementIncrement);
                AfterLoadSave = false;
            }
        }
        StartPulseEffect();
    }
    public void HideMap()
    {
        mainScreenArea.RemoveFromClassList("FadeOut");
        paperMap.RemoveFromClassList("OpenMapAnim");
        foreach (var connectedNodes in connectedNodesList)
        {
            connectedNodes.connectingLine.AddToClassList("LineHidden");
            connectedNodes.connectingLine.RemoveFromClassList("LinePopIn");
        }
    }
    //create a VisualElement for each floor
    void GenerateFloorAreas()
    {
        List<VisualElement> floorList = new List<VisualElement>();
        for (int i = 0; i<floorData.Count; i++)
        {
            VisualElement floor = new VisualElement();
            floor.name = "Floor"+i;
            floor.style.flexDirection = FlexDirection.Column;
            floor.style.justifyContent = Justify.SpaceAround;
            nodeArea.Add(floor);
        }
    }
    //Create the map nodes for each floor based on probability
    void GenerateMapNodes()
    {
        bool firstFloor = true;
        int floorNumb = 0;
        foreach (var floor in floorData)
        {
            for (int i = 0; i<floor.numberOfNodesOnThisFloor; i++)
            {
                //Find node type to use based on Probability Weight
                int totalNodeWeights = 0;
                Dictionary<SMapNode, int> nodeWeight = new Dictionary<SMapNode, int>();
                ENodeType nodeTypeToUse = ENodeType.MAX;
                foreach (var n in floor.nodeTypesForThisFloor)
                {
                    totalNodeWeights += n.nodeProbabilityWeight;
                    nodeWeight.Add(n, totalNodeWeights);
                }
                int result = Random.Range(0, totalNodeWeights);
                foreach (var n in nodeWeight)
                {
                    if (result <= n.Value)
                    {
                        nodeTypeToUse = n.Key.nodeType;
                        break;
                    }
                }
                //create and add node to the list
                AddOrUpdateFloorNodeList(floorNodesList, floorNumb, GenerateNodeButton(floorNumb, nodeTypeToUse));

                //enable first floor
                if (firstFloor)
                {
                    floorNodesList[floorNumb][^1].SetEnabled(true);

                    SetupPulseEffect(floorNodesList[floorNumb][^1]);
                    StartPulseEffect();
                }
            }
            firstFloor=false;
            floorNumb++;
        }
    }
    //Create the node button with all the ajusted styles
    Button GenerateNodeButton(int floorNumber, ENodeType nodeType)
    {
        Button button = new Button();
        button.RegisterCallback<ClickEvent>(evt => OnNodeClickHandler(button, nodeType));
        button.SetEnabled(false);
        button.name=nodeType.ToString();
        if (nodeType == ENodeType.Boss)
        {
            button.iconImage = currentBossNodeIcon.texture;
        }
        else
        {
            foreach (var node in nodeData)
            {
                if (node.nodeType == nodeType)
                {
                    button.iconImage = node.nodeIcon.texture;
                    break;
                }
            }
        }

        button.style.backgroundColor = new Color(0 , 0, 0, 0);
        button.style.borderLeftWidth = 0;
        button.style.borderRightWidth = 0;
        button.style.borderTopWidth = 0;
        button.style.borderBottomWidth = 0;
        button.style.flexGrow = 1;
        button.style.position = new StyleEnum<Position>(Position.Relative);
        button.pickingMode = PickingMode.Position;
        
        nodeArea.Q<VisualElement>("Floor"+ floorNumber).Add(button);
        
        return button;
    }
    //move nodes around the map within the floor area to make it less grid like
    void AjustNodePOS(GeometryChangedEvent geoChangeEvent, VisualElement floor)
    {
        floor.UnregisterCallback<GeometryChangedEvent, VisualElement>(AjustNodePOS);
        UQueryBuilder<Button> nodes = floor.Query<Button>();
        float floorWidth = floor.layout.width;
        //don't shift boss node
        if (nodes.ToList().Count > 1)
        {
            nodes.ForEach(n =>
            {
                n.style.left = new Length(Random.Range(-floorWidth, floorWidth), LengthUnit.Pixel);
                n.style.top = new Length(Random.Range(-10, 10), LengthUnit.Percent);
            });
        }
    }
    //Connect and draw a line for each node between floors
    void GenerateLineConnecters()
    {
        for (int i = 0; i < floorNodesList.Count - 1; i++)
        {
            //attach all nodes with a random number of connections
            for (int k = 0; k < floorNodesList[i].Count; k++)
            {
                int numbOfConnectedNodes = Random.Range(1, 3);
                for (int j = 0; j < numbOfConnectedNodes; j++)
                {
                    if (floorNodesList[i + 1].Count > (j + k))
                    {
                        CustomLineElement cle = new CustomLineElement(5, Color.black, floorNodesList[i][k].worldBound.center, floorNodesList[i + 1][k + j].worldBound.center);
                        connectedNodesList.Add(ConnectNodes(floorNodesList[i][k], floorNodesList[i + 1][k + j], cle));
                    }
                }
            }
            //always connect top nodes
            {
                CustomLineElement cle = new CustomLineElement(5, Color.black, floorNodesList[i][0].worldBound.center, floorNodesList[i + 1][0].worldBound.center);
                connectedNodesList.Add(ConnectNodes(floorNodesList[i][0], floorNodesList[i + 1][0], cle));
            }
            //always connect bottom nodes
            {
                CustomLineElement cle = new CustomLineElement(5, Color.black, floorNodesList[i][floorNodesList[i].Count - 1].worldBound.center, floorNodesList[i + 1][floorNodesList[i + 1].Count - 1].worldBound.center);
                connectedNodesList.Add(ConnectNodes(floorNodesList[i][floorNodesList[i].Count - 1], floorNodesList[i + 1][floorNodesList[i + 1].Count - 1], cle));
            }
        }
        //always connect second last floor to last floor (boss)
        if (!(floorNodesList.Count-2<0))
            foreach (var node in floorNodesList[floorNodesList.Count - 2])
            {
                CustomLineElement cle = new CustomLineElement(5, Color.black, node.worldBound.center, floorNodesList[floorNodesList.Count - 1][0].worldBound.center);
                connectedNodesList.Add(ConnectNodes(node, floorNodesList[floorNodesList.Count - 1][0], cle));
            }
        //add lines to UI
        foreach (var connectedNodes in connectedNodesList)
        {
            connectedNodes.connectingLine.AddToClassList("LineHidden");
            paperMap.Add(connectedNodes.connectingLine);
            connectedNodes.connectingLine.SendToBack();
        }
    }
    // if the player is on the map, all connected nodes will become active and start the pulse effect
    void enableConnectedNodes()
    {
        if (rangerActive)
        {
            foreach (var connectedNodes in connectedNodesList)
            {
                if (playerLocationNode == connectedNodes.connectedNode1)
                {
                    if (!connectedNodes.connectedNode2.enabledInHierarchy)
                    {
                        Debug.Log("Enable : " + connectedNodes.connectedNode2.name);
                        connectedNodes.connectedNode2.SetEnabled(true);
                        SetupPulseEffect(connectedNodes.connectedNode2);
                    }
                }
                else if (playerLocationNode == connectedNodes.connectedNode2)
                {
                    if (!connectedNodes.connectedNode1.enabledInHierarchy)
                    {
                        Debug.Log("Enable : " + connectedNodes.connectedNode1.name);
                        connectedNodes.connectedNode1.SetEnabled(true);
                        SetupPulseEffect(connectedNodes.connectedNode1);
                    }
                }
            }
        }
        else
        {
            //player is not yet on map, enabling first row as fallback
            if (floorNodesList.Any())
            {
                foreach (var node in floorNodesList.First().Value)
                {
                    node.SetEnabled(true);
                    SetupPulseEffect(node);
                }
            }
        }
    }
    //Move the goose line between floors, nodes behind the line will be goosed
    void MoveGooseLine(bool reset)
    {
        if (gooseLineMovementDelay <= 0)
        {
            gooseArmyCurrentFloor++;
            if (floorNodesList.Count <= gooseArmyCurrentFloor)
            {
                return;
            }
            //find furthest node on the floor and move the goose line to it
            float gooseLineMovementIncrement = 0;
            if (gooseArmyCurrentFloor >= 0)
            {
                foreach (var node in floorNodesList[gooseArmyCurrentFloor])
                {
                    float rightEdgeOfNode = node.worldBound.x + node.worldBound.width;
                    if (gooseLineMovementIncrement < rightEdgeOfNode)
                    {
                        gooseLineMovementIncrement = rightEdgeOfNode;
                    }
                    //if node is not closed or ranger change node icons to Goose
                    if (!closedNodes.Contains(node) && node != playerLocationNode)
                    {
                        foreach (var nodeD in nodeData)
                        {
                            if (nodeD.nodeType == ENodeType.Goosed)
                            {
                                node.iconImage = nodeD.nodeIcon.texture;
                                break;
                            }
                        }
                    }
                }
            }
            gooseLine.style.width = (gooseLineMovementIncrement);
        }
        else
        {
            gooseLineMovementDelay--;
        }
    }
    //Used to redraw lines with updated positions
    void UpdateLinePositions()
    {
        foreach (var connectedNodes in connectedNodesList)
        {
            Vector2 startPOS = connectedNodes.connectedNode1.worldBound.center;
            Vector2 endPOS = connectedNodes.connectedNode2.worldBound.center;
            connectedNodes.connectingLine.UpdateLine(startPOS, endPOS);
        }
    }
    //Event when node is clicked
    void OnNodeClickHandler(Button node, ENodeType nodeType)
    {
        closedNodes.Add(node);
        currentNodeType = nodeType;
        //close previous location
        if (rangerActive)
        {
            foreach (var noded in nodeData)
            {
                if (noded.nodeType == ENodeType.Closed)
                {

                    if (playerLocationNode.childCount >= 1)
                    {
                        foreach (var vElement in playerLocationNode.Children())
                        {
                            if (vElement.name == "RangerHat")
                            {
                                playerLocationNode.Remove(vElement);
                                break;
                            }
                        }
                    }
                    playerLocationNode.iconImage = noded.nodeIcon.texture;
                    playerLocationNode.name = ENodeType.Closed.ToString();

                    break;
                }
            }
        }
        //switch to Ranger Icon
        foreach (var noded in nodeData)
        {
            if (noded.nodeType == ENodeType.Ranger)
            {


                node.Add(RangerHatSetup());
                node.iconImage = noded.nodeIcon.texture;
                rangerActive= true;
                playerLocationNode = node;
                node.name = ENodeType.Ranger.ToString();
                break;
            }
        }
        //disable all buttons
        foreach (var (floor, nodeList) in floorNodesList)
        {
            foreach (var nodeToDisable in nodeList)
            {
                nodeToDisable.SetEnabled(false);
            }
        }
        //move goosearmy line
        {
            //TODO
            //if the player clicked on a goosed node delay the army
            //if (nodeType == ENodeType.Goosed)
            //{
            //    gooseLineMovementDelay = 1;
            //}
            MoveGooseLine(false);
        }
        if(!DEBUG_OPEN_MAP)
            HideMap();
        //load level
        StartCoroutine(LoadLevel(nodeType));
    }
    void AddOrUpdateFloorNodeList(Dictionary<int, List<Button>> floorDictionary, int key, Button value)
    {
        if (!floorDictionary.ContainsKey(key))
            floorDictionary.Add(key, new List<Button>());

        floorDictionary[key].Add(value);
    }
    //create ConnectedNodes, helps track which nodes are connected and the line it uses
    ConnectedNodes ConnectNodes(Button node1, Button node2, CustomLineElement line)
    {
        ConnectedNodes cn = new ConnectedNodes();
        cn.connectedNode1 = node1;
        cn.connectedNode2 = node2;
        cn.connectingLine = line;
        return cn;
    }
    //add pulse effect to node
    void SetupPulseEffect(Button node)
    {
        if (!hasPulseEffectRegistered.Contains(node))
        {
            node.RegisterCallback<TransitionEndEvent>(evt => node.ToggleInClassList("PulseEffect"));
            hasPulseEffectRegistered.Add(node);
        }
    }
    //start pulse effect on all active nodes
    void StartPulseEffect()
    {
        foreach (var (floor, nodeList) in floorNodesList)
        {
            foreach (var node in nodeList)
            {
                if (node.enabledInHierarchy && hasPulseEffectRegistered.Contains(node))
                {
                    paperMap.schedule.Execute(() => node.ToggleInClassList("PulseEffect")).StartingIn(100);
                }
            }
        }
    }
    //reset map to default
    void ResetMap()
    {
        if (floorNodesList!=null)
            floorNodesList.Clear();
        if (nodeArea != null)
            nodeArea.Clear();
        if (connectedNodesList != null && paperMap != null)
        {
            foreach (var connectedNodes in connectedNodesList)
            {
                paperMap.Add(connectedNodes.connectingLine);
            }
        }
        gooseArmyCurrentFloor = -1;
        gooseLineMovementDelay = defaultGooseLineMovementDelay;
        rangerActive = false;
        if (floorNodesList != null)
            floorNodesList.Clear();
        if (connectedNodesList != null)
            connectedNodesList.Clear();
        if (hasPulseEffectRegistered != null)
            hasPulseEffectRegistered.Clear();
        if (closedNodes != null)
            closedNodes.Clear();
        if (gooseLine != null)
            gooseLine.style.width = defaultGooseLineWeight;
        currentNodeType = ENodeType.NormalCombat;
    }

    //used to create a draw line effect leading to the boss
    IEnumerator PopInLineEffect()
    {
        float animTime = 1.5f;
        foreach (var time in paperMap.resolvedStyle.transitionDuration)
        {
            animTime = time.value;
        }
        ;
        yield return new WaitForSeconds(animTime);
        UpdateLinePositions();
        foreach (var connectedNodes in connectedNodesList)
        {
            connectedNodes.connectingLine.RemoveFromClassList("LineHidden");
            connectedNodes.connectingLine.AddToClassList("LinePopIn");
            yield return new WaitForSeconds(0.05f);
        }
    }
    //uses GameManager to load a new scene based on ENodeType
    IEnumerator LoadLevel(ENodeType nodeType)
    {
        mainScreenArea.AddToClassList("FadeOut");
        float animTime = 1.5f;
        foreach (var time in paperMap.resolvedStyle.transitionDuration)
        {
            animTime = time.value;
        }
        yield return new WaitForSeconds(animTime);
        ProgressionManager.Instance.IncrementItemProgression();
        GameManager gm = GameObject.FindFirstObjectByType<GameManager>();
        gm.LoadScene(HonkScenes.Game, SaveBeforeLoad: true);
    }

    void ApplyDifficultyModifiers()
    {
        //check every node in every floor for rest or elite nodes, and apply the difficulty modifier
        foreach(SFloor f in floorData)
        {
            for(int i = 0; i < f.nodeTypesForThisFloor.Count; i++)
            {
                SMapNode nodeType = f.nodeTypesForThisFloor[i];
                if(nodeType.nodeType != ENodeType.Rest && nodeType.nodeType != ENodeType.EliteCombat)
                {
                    continue;
                }
                int newProbability = nodeType.nodeProbabilityWeight;
                if(nodeType.nodeType == ENodeType.Rest)
                {
                    newProbability = (int)(((float)nodeType.nodeProbabilityWeight) * GameManager.Instance.DifficultyManager.GetValue<float>("OverworldDifficultySettings", "RestLevelFrequency"));
                }else if(nodeType.nodeType == ENodeType.EliteCombat)
                {
                    newProbability = (int)(((float)nodeType.nodeProbabilityWeight) * GameManager.Instance.DifficultyManager.GetValue<float>("OverworldDifficultySettings", "EliteLevelFrequency"));
                }

                nodeType.nodeProbabilityWeight = newProbability;
                f.nodeTypesForThisFloor[i] = nodeType;
            }
            int gap = 100 - f.nodeTypesForThisFloor.Sum(x => x.nodeProbabilityWeight);

            //if the total weights dont make it to 100, add to standard combat
            //if the total goes over 100, remove it from the ones we just modified
            if(gap > 0)
            {
                for (int i = 0; i < f.nodeTypesForThisFloor.Count; i++)
                {
                    SMapNode nodeType = f.nodeTypesForThisFloor[i];
                    if (f.nodeTypesForThisFloor[i].nodeType == ENodeType.NormalCombat)
                    {
                        nodeType.nodeProbabilityWeight += gap;
                        f.nodeTypesForThisFloor[i] = nodeType;
                    }
                }
            }else if (gap < 0)
            {
                //TODO: FIX THIS, IT DOESNT DO WHAT i THINK IT DOES
                for (int i = 0; i < f.nodeTypesForThisFloor.Count; i++)
                {
                    SMapNode nodeType = f.nodeTypesForThisFloor[i];
                    
                        nodeType.nodeProbabilityWeight += gap / f.nodeTypesForThisFloor.Count;
                        f.nodeTypesForThisFloor[i] = nodeType;
                }
            }
        }
    }
    Button RangerHatSetup()
    {
        Button button = new Button();
        button.style.backgroundColor = new Color(0, 0, 0, 0);
        switch (GameManager.Instance.currentPlayerClass.classType.type)
        {
            case StatList.PlayerClassType.EPlayerClassType.Dash:
                button.AddToClassList("DashClass");
                break;
            case StatList.PlayerClassType.EPlayerClassType.Shield:
                button.AddToClassList("ShieldClass");
                break;
            case StatList.PlayerClassType.EPlayerClassType.Stealth:
                button.AddToClassList("StealthClass");
                break;
            case StatList.PlayerClassType.EPlayerClassType.Parry:
                button.AddToClassList("ParryClass");
                break;
            default:
                break;
        }
        button.style.borderLeftWidth = 0;
        button.style.borderRightWidth = 0;
        button.style.borderTopWidth = 0;
        button.style.borderBottomWidth = 0;
        button.style.position = new StyleEnum<Position>(Position.Absolute);
        button.pickingMode = PickingMode.Position;
        button.name = "RangerHat";
        return button;
    }

    public void SaveAllData()
    {
        //saving the entire level would be insane and not doable in the short time we have, so we're saving what the level should be and generating a new one. Players could abuse this to generate a favorable level but like, is it that big of a deal? -FT
        SaveManager.Instance.TrySaveData("SaveData.LevelData", "CurrentNodeType", currentNodeType);
        SaveManager.Instance.TrySaveData("SaveData.LevelData", "Biome", currentBiome);

        List<SavableFloorNode> savableFloors = new();
        Dictionary<Button, SavableFloorNode> AllButtonIDs = new();
        floorNodesList.ToList().ForEach(x => x.Value.ForEach(y => {
            var node = new SavableFloorNode() { ID = System.Guid.NewGuid().ToString(), floor = x.Key, type = (ENodeType)Enum.Parse(typeof(ENodeType), y.name), closed = closedNodes.Contains(y) };
            savableFloors.Add(node);
            AllButtonIDs.Add(y, node);
            }));
        SaveManager.Instance.TrySaveData("SaveData.LevelData", "FloorNodesList", savableFloors);

        List<SavableNodeConnection> savableNodeConnections = new();
        foreach(var conn in connectedNodesList)
        {
            var b1 =AllButtonIDs[conn.connectedNode1];
            var b2 =AllButtonIDs[conn.connectedNode2];

            savableNodeConnections.Add(new SavableNodeConnection() { FromID = b1.ID, ToID = b2.ID });
        }
        SaveManager.Instance.TrySaveData("SaveData.LevelData", "ConnectedNodesList", savableNodeConnections);
        if(playerLocationNode != null && AllButtonIDs.ContainsKey(playerLocationNode))
        {
            SaveManager.Instance.TrySaveData("SaveData.LevelData", "playerLocationNode", AllButtonIDs[playerLocationNode].ID);
        }

        SaveManager.Instance.TrySaveData("SaveData.LevelData", "GooseArmyCurrentFloor", gooseArmyCurrentFloor);
        SaveManager.Instance.TrySaveData("SaveData.LevelData", "GooseLineMovementDelay", gooseLineMovementDelay);


    }

    public void LoadAllData()
    {

        SaveManager.Instance.TryLoadData("SaveData.LevelData", "CurrentNodeType", out ENodeType l_currentNodeType);
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "FloorNodesList", out List<SavableFloorNode> l_FloorNodesList);
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "ConnectedNodesList", out List<SavableNodeConnection> l_savableNodeConnections);
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "Biome", out EBiome l_biome);
        Init(l_biome, true);
        currentNodeType = l_currentNodeType;

        Dictionary<SavableFloorNode, Button> AllButtons = new();
        foreach (SavableFloorNode node in l_FloorNodesList) {
            Button b = GenerateNodeButton(node.floor, node.type);
            AllButtons.Add(node, b);
            AddOrUpdateFloorNodeList(floorNodesList, node.floor,b);
        }

        foreach (var button in AllButtons)
        {
            if (button.Key.closed)
            {
                closedNodes.Add(button.Value);
            }
        }

        foreach (VisualElement floor in nodeArea.GetChildren<VisualElement>(false))
        {
            floor.RegisterCallback<GeometryChangedEvent, VisualElement>(AjustNodePOS, floor);
        }
        //build connections
        foreach (SavableNodeConnection conn in l_savableNodeConnections)
        {
            KeyValuePair<SavableFloorNode,Button> b1 = AllButtons.Where(x=> x.Key.ID ==conn.FromID).First();
            KeyValuePair<SavableFloorNode,Button> b2 = AllButtons.Where(x=> x.Key.ID ==conn.ToID).First();
            if(b1.Value != null && b2.Value != null)
            {
                CustomLineElement cle = new CustomLineElement(5, Color.black,b1.Value.worldBound.center, b2.Value.worldBound.center);
                connectedNodesList.Add(ConnectNodes(b1.Value, b2.Value, cle));
            }
        }
        foreach (var connectedNodes in connectedNodesList)
        {
            connectedNodes.connectingLine.AddToClassList("LineHidden");
            paperMap.Add(connectedNodes.connectingLine);
            connectedNodes.connectingLine.SendToBack();
        }

        //place player
        if (SaveManager.Instance.TryLoadData("SaveData.LevelData", "playerLocationNode", out string l_playerLocationNode))
        {
            var match = AllButtons.Where(x => x.Key.ID == l_playerLocationNode);
            if (match.Any())
            {
                rangerActive = true;
                playerLocationNode = AllButtons.Where(x => x.Key.ID == l_playerLocationNode).First().Value;
                playerLocationNode.iconImage = nodeData.Where(x => x.nodeType == ENodeType.Ranger).First().nodeIcon.texture;
                playerLocationNode.name = ENodeType.Ranger.ToString();
            }
            else
            {
                //player has no location on map, what do...
                rangerActive = false;
                playerLocationNode = null;
            }

        }
        else
        {
            rangerActive = false;
            playerLocationNode = floorNodesList.First().Value.First();
        }
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "GooseArmyCurrentFloor", out int l_gooseArmyCurrentFloor);
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "GooseLineMovementDelay",out int l_gooseLineMovementDelay);

        while(gooseArmyCurrentFloor < l_gooseArmyCurrentFloor)
        {
            MoveGooseLine(false);
        }
        gooseLineMovementDelay = l_gooseLineMovementDelay;

        AfterLoadSave = true;
    }

    private struct SavableFloorNode
    {
        public string ID;
        public int floor;
        public ENodeType type;
        public bool closed;
    }
    private struct SavableNodeConnection
    {
        public string ToID;
        public string FromID;
    }
}