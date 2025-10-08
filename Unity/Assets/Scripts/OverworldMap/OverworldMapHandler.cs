using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.AppUI.UI;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;
using static TreeEditor.TreeEditorHelper;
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
    Closed ,
    Ranger ,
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
public enum EBiome
{
    Forest,
    Tundra,
    StJohn,
    MAX
}
public class OverworldMapHandler : MonoBehaviour
{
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
    int gooseArmyCurrentFloor = -1;                 //Track what floor the goose line is currently
    bool rangerActive = false;                      //used if the player is currently in a map node
    StyleLength defaultGooseLineWeight;
    int defaultGooseLineMovementDelay = 2;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void Init(EBiome biome)
    {
        OverworldMapScriptableObject data = SelectOverworldMapScriptableObject(biome);
        if (data == null)
        {
            Debug.Log("OverworldMapHandler did not find OverworldMapScriptableObject");
            return;
        }
        floorData = data.floorData;
        currentBiome = data.biome;
        var root = GetComponent<UIDocument>().rootVisualElement;
        mapContainer = root.Q<VisualElement>("MapContainer");
        paperMap = root.Q<VisualElement>("PaperArea");
        mainScreenArea = root.Q<VisualElement>("MainScreenArea");
        nodeArea = root.Q<VisualElement>("NodeArea");
        gooseLine = root.Q<VisualElement>("GooseLine");
        defaultGooseLineWeight = gooseLine.style.width;
        defaultGooseLineMovementDelay = gooseLineMovementDelay;
        //Blackout screen while level loads...TODO move this to game manager for a loading screen.
        mainScreenArea.AddToClassList("FadeOut");
        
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
        //default starting level
       
        //StartCoroutine(LevelStart(ENodeType.NormalCombat));
        LevelStart(ENodeType.NormalCombat);
    }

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
        mainScreenArea.AddToClassList("FadeOut");
        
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
        //LoadNewLevel(ENodeType.NormalCombat);
        //StartCoroutine(LevelStart(ENodeType.NormalCombat));
        LevelStart(ENodeType.NormalCombat);
    }
    OverworldMapScriptableObject SelectOverworldMapScriptableObject(EBiome biome)
    {
        OverworldMapScriptableObject returnData = new OverworldMapScriptableObject();
        foreach (var data in mapData)
        {
            if (data.biome == biome)
            {
                returnData = data.mapScriptableObject;
                break;
            }
        }
        return returnData;
    }
    void LoadNewLevel(ENodeType nodeType)
    {
        LevelGenerator levelGen = Instantiate(levelGeneratorPrefab, new Vector3(0, 0, 0), quaternion.identity);
        if (levelGen == null)
        {
            return;
        }
        //TODO levelGen.m_difficulty  = (Node type + floor number)
        levelGen.Init(nodeType);
        levelGen.GenerateLevel();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //MOVED TO Init
        //var root = GetComponent<UIDocument>().rootVisualElement;
        //mapContainer = root.Q<VisualElement>("MapContainer");
        //paperMap = root.Q<VisualElement>("PaperArea");
        //mainScreenArea = root.Q<VisualElement>("MainScreenArea");
        //nodeArea = root.Q<VisualElement>("NodeArea");
        //gooseLine = root.Q<VisualElement>("GooseLine");
        ////Blackout screen while level loads...TODO move this to game manager for a loading screen.
        //mainScreenArea.AddToClassList("FadeOut");
        //StartCoroutine(LevelStart());
        ////create a VisualElement for each floor
        //GenerateFloorAreas();
        ////Create the map nodes for each floor
        //GenerateMapNodes();
        ////Ajust node Positions once the UI elements are in place
        //foreach (VisualElement floor in nodeArea.GetChildren<VisualElement>(false))
        //{
        //    floor.RegisterCallback<GeometryChangedEvent, VisualElement>(AjustNodePOS, floor);
        //}
        //GenerateLineConnecters(); 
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
        if (rangerActive)
        {
            enableConnectedNodes();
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
        for (int i=0;i<floorData.Count ;i++) 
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
            for(int i=0;i<floor.numberOfNodesOnThisFloor ;i++)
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
    Button GenerateNodeButton(int floorNumber,ENodeType nodeType)
    {
        Button button = new Button();
        button.RegisterCallback<ClickEvent>(evt => OnNodeClickHandler(button, nodeType));
        button.SetEnabled(false);
        button.name=nodeType.ToString();
        foreach (var node in nodeData)
        {
            if (node.nodeType == nodeType)
            {
                button.iconImage = node.nodeIcon.texture;
                break;
            }
        }
        button.style.backgroundColor = new Color(0, 0, 0, 0);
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
    void AjustNodePOS(GeometryChangedEvent geoChangeEvent,VisualElement floor)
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
    void OnNodeClickHandler(Button node,ENodeType nodeType)
    {
        closedNodes.Add(node);
        //close previous location
        if (rangerActive)
        {
            foreach (var noded in nodeData)
            {
                if (noded.nodeType == ENodeType.Closed)
                {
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
                node.iconImage = noded.nodeIcon.texture;
                rangerActive= true;
                playerLocationNode = node;
                node.name = ENodeType.Ranger.ToString();
                break;
            }
        }
        //disable all buttons
        foreach (var (floor,nodeList) in floorNodesList)
        {
            foreach (var nodeToDisable in nodeList)
            {
                nodeToDisable.SetEnabled(false);
            }
        }
        //move goosearmy line
        {
            //if the player clicked on a goosed node delay the army
            //if (nodeType == ENodeType.Goosed)
            //{
            //    gooseLineMovementDelay = 1;
            //}
            MoveGooseLine(false);
        }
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
    ConnectedNodes ConnectNodes(Button node1,Button node2, CustomLineElement line)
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
        if(!hasPulseEffectRegistered.Contains(node)) 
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
        floorNodesList.Clear();
        nodeArea.Clear();
        gooseArmyCurrentFloor = -1;
        gooseLineMovementDelay = defaultGooseLineMovementDelay; //TODO create const
        rangerActive = false;
        floorNodesList.Clear(); //floor number and the list of nodes on said floor
        connectedNodesList.Clear();               //ref class ConnectedNodes
        hasPulseEffectRegistered.Clear();                         //list of nodes that has been given ToggleInClassList("PulseEffect")
        closedNodes.Clear();
        gooseLine.style.width = defaultGooseLineWeight;
    }

    //used to create a draw line effect leading to the boss
    IEnumerator PopInLineEffect()
    {
        float animTime = 1.5f;
        foreach (var time in paperMap.resolvedStyle.transitionDuration)
        {
            animTime = time.value;
        };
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
        GameManager gm= GameObject.FindFirstObjectByType<GameManager>();
        gm.LoadScene(gm.sceneGame);
        //switch (nodeType)
        //{
        //    case ENodeType.NormalCombat:
        //        gm.LoadScene(gm.sceneGame);
        //        break;
        //    case ENodeType.EliteCombat:
        //        gm.LoadScene(gm.sceneGame);
        //        break;
        //    case ENodeType.Goosed:
        //        gm.LoadScene(gm.sceneGame);
        //        break;
        //    case ENodeType.Boss:
        //        gm.LoadScene(gm.sceneGame,true);
        //        break;
        //    case ENodeType.TimeTrial:
        //        gm.LoadScene(gm.sceneGame);
        //        break;
        //    case ENodeType.Rest:
        //        gm.LoadScene(gm.sceneGame);
        //        break;
        //    case ENodeType.Puzzle:
        //        gm.LoadScene(gm.sceneGame);
        //        break;
        //    default:
        //        gm.LoadScene(gm.sceneGame);
        //        break;
        //}
       
        LevelStart(nodeType);
    }
    //create fade in effect on level load
    void LevelStart(ENodeType nodeType)
    {
        LoadNewLevel(nodeType);
        float animTime = 1.5f;
        foreach (var time in paperMap.resolvedStyle.transitionDuration)
        {
            animTime = time.value;
        }
        //yield return new WaitForSeconds(animTime);
        mainScreenArea.RemoveFromClassList("FadeOut");
    }
}
