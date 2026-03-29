using HonkSceneTools;
using SavingInterfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UIElements;
using Button = UnityEngine.UIElements.Button;
using Random = UnityEngine.Random;

// File Created: 26/02/24
// Author: Filipe Botelho
// This file will Handle the logic for the overworld map.
// - New runs will generate a random map
// - Random nodes bassed on odds will fill the map
// - Paths randomly connect nodes
// - Clicking nodes will generate a new level
// - Player can only pick attached nodes
//
// Ver 0.1: 11/03/2026: Felix Turgeon
// + Added final boss level type, and a null value check when saving
//
// Ver 0.2: 26/03/2026: Filipe Botelho
// + fix for saving map
//
// Ver 0.3: 29/03/2026: Filipe Botelho
// + Added logic for final boss level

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
    FinalBoss,
    MAX
}
//Current Biomes, list order matters
public enum EBiome
{
    Forest,
    Tundra,
    StJohn,
    MAX
}
[RequireComponent(typeof(UIDocument))]
public class OverworldMapManager : MonoBehaviour, ISavable
{
    [SerializeField] bool DEBUG_OPEN_MAP;
    public static OverworldMapManager Instance { get; private set; }

    const int TOTAL_FLOORS = 6;//TODO may switch to query MapNodesContainer to find out number of floors

    /// <summary>
    /// Setup Structs for Map
    /// </summary>
    [System.Serializable]
    struct SNodeTypeData
    {
        public ENodeType nodeType;
        public VisualTreeAsset nodeUXML;
    }
    [System.Serializable]
    struct SNodeTypeProbability
    {
        public ENodeType nodeType;
        [Range(0, 100)]
        public int nodeProbabilityWeight;
    }
    [System.Serializable]
    struct SFloor
    {
        public string floorName;
        public List<SNodeTypeProbability> nodeTypesForThisFloor;
    }
    [System.Serializable]
    struct SBossIconData
    {
        public EBiome biome;
        public Sprite BossIcon;
    }
    /// <summary>
    /// Structs used to keep track of nodes
    /// </summary>
    struct SPlayerLocationAndConnectedNodes
    {
        public string playerFLoorID;
        public string playerNodeID;
        public Button node;
        public List<Button> connectedNodeList;
    }
    /// <summary>
    /// Structs used to save data
    /// </summary>
    struct SavableFloorAndNode
    {
        public string FloorID;
        public string NodeID;
        public ENodeType NodeType;
    }
    struct SavableActivePaths
    {
        public string FloorToFloorID;
        public string NodePathID;
    }
    struct SavebleConnectedNodes
    { 
        public string FloorID;
        public string NodeID;
        public string ConnectedFloorID;
        public string ConnectedNodeID;
    }
    //UI
    UIDocument OverworldMapUI;
    VisualElement OverworldMapRootVE;
    VisualElement DecorationContainer;
    VisualElement MapPathContainer;
    VisualElement HelperContainer;
    VisualElement MapNodesContainer;
    //Inspector settings
    [Range(0, 500)]
    [SerializeField] float PlayerIconSpeed = 300;// how fast the player icon moves on the map in Millisecond
    [SerializeField] List<SNodeTypeData> nodeTypeDataList;
    [SerializeField] List<SBossIconData> bossIconsList;
    [SerializeField] List<SFloor> floorDataList;
    [SerializeField] LevelGenerator LevelGeneratorPrefab;
    public ENodeType currentNodeType { get; private set; }
    Dictionary<Button, List<Button>> connectedNodeList;
    SPlayerLocationAndConnectedNodes playerLocation;
    Dictionary<int, List<Button>> floorAndNodesList;//used for setup
    //Lists to save
    List<SavableFloorAndNode> savableFloorAndNodeList;
    List<SavableActivePaths> savableActivePathsList; //save paths that need to flex
    List<SavebleConnectedNodes> savebleConnectedNodeList;

    bool displayHelperTips = true;
    bool nodeClosedAnim = false;//used to help handle the Player moving on the map

    public void Init(bool displayerTips = true,bool skipGeneration = false)
    {
        if (TryGetComponent<UIDocument>(out OverworldMapUI))
        {
            OverworldMapRootVE = OverworldMapUI.rootVisualElement.Q("MapContainer");
            DecorationContainer = OverworldMapRootVE.Q("DecorationContainer");
            MapPathContainer = OverworldMapRootVE.Q("MapPathContainer");
            HelperContainer = OverworldMapRootVE.Q("HelperContainer");
            MapNodesContainer = OverworldMapRootVE.Q("MapNodesContainer");

            connectedNodeList = new Dictionary<Button, List<Button>>();
            playerLocation = new SPlayerLocationAndConnectedNodes();
            playerLocation.connectedNodeList = new List<Button>();
            floorAndNodesList = new Dictionary<int, List<Button>>();
            savableFloorAndNodeList = new List<SavableFloorAndNode>();  
            savableActivePathsList = new List<SavableActivePaths>();
            savebleConnectedNodeList = new List<SavebleConnectedNodes>();
            savableFloorAndNodeList.Clear();
            savableActivePathsList.Clear();
            floorAndNodesList.Clear();
            //setup floors and node list
            for (int i = 0; i < TOTAL_FLOORS; i++)
            {
                int nodeIndex = 0;
                foreach (var node in MapNodesContainer.Q("Floor_" + i).Query<Button>().ToList())
                {
                    AddFloorNodeList(floorAndNodesList, i, MapNodesContainer.Q("Floor_" + i).Q<Button>("Node_" + nodeIndex+"_P"));
                    nodeIndex++;
                }
            }
            displayHelperTips = displayerTips;
            //Display helper tips
            HelperContainer.Q("HelperTipsContainer").style.display = displayHelperTips ? DisplayStyle.Flex : DisplayStyle.None;
            
            if(!skipGeneration)
                OverworldMapRootVE.RegisterCallbackOnce<GeometryChangedEvent>(evt => SetupMap());//Wait for UI to finish loading to get the correct resolvedStyle

            HelperContainer.Q("LegendPopup").RegisterCallback<MouseEnterEvent>(evt => { HelperContainer.Q("Legend").style.visibility = Visibility.Visible; });
            HelperContainer.Q("Legend").RegisterCallback<MouseLeaveEvent>(evt => { HelperContainer.Q("Legend").style.visibility = Visibility.Hidden; });
        }
    }
    public void SetupMap()
    {
        //pick background matching the current biome
        DecorationContainer.Q(GameManager.Instance.currentBiome.ToString()).style.display = DisplayStyle.Flex;
        GenerateMapNodes();
        GeneratePaths();
    }
    void GenerateMapNodes(bool loadSavedData = false)
    {
        if (floorAndNodesList==null || floorAndNodesList.Count <= 0)
            return;

        foreach (var (floor,nodeList) in floorAndNodesList)
        {
            foreach (var node in nodeList)
            {
                string currentFloorName = "Floor_" + floor;
                if (floor == 0)//place closed node on first node under player
                {
                    foreach (var nodeType in nodeTypeDataList)
                    {
                        if (nodeType.nodeType == ENodeType.Closed)
                        {
                            TemplateContainer closedTemplate = SwapToTemplateContainer(nodeType.nodeUXML, node, false);
                            MapNodesContainer.Q(currentFloorName).Add(closedTemplate);
                            closedTemplate.name = node.name[..^2];
                        }
                    }
                }
                TemplateContainer newTemplate = SwapToTemplateContainer(CalculateNodeProbability(floor), node, false);
                AddToMapNodesContainer(newTemplate,floor,node.name);
            }
        }
    }
    void AddToMapNodesContainer(TemplateContainer templateContainer, int floor,string nodeName)
    {
        string currentFloorName = "Floor_" + floor;
        SavableFloorAndNode savableFloorAndNode = new SavableFloorAndNode();
        savableFloorAndNode.FloorID = currentFloorName;
        savableFloorAndNode.NodeID = nodeName;

        MapNodesContainer.Q(currentFloorName).Add(templateContainer);
        Button newButton = templateContainer.Q<Button>("Node_Button");
        foreach (var classes in newButton.GetClasses())
        {
            bool nodeTypeFound = false;
            templateContainer.style.width = Length.Percent(100);
            templateContainer.style.height = Length.Percent(100);
            newButton.style.opacity = 100f;
            switch (classes)
            {
                
                case "Ranger":
                    {
                        playerLocation.node = newButton;
                        playerLocation.node.style.transitionProperty = new StyleList<StylePropertyName>(new List<StylePropertyName> { "translate" });
                        playerLocation.node.style.transitionDuration = new StyleList<TimeValue>(new List<TimeValue> { new TimeValue(PlayerIconSpeed, TimeUnit.Millisecond) });
                        playerLocation.node.style.transitionTimingFunction = new StyleList<EasingFunction>(new List<EasingFunction> { new EasingFunction(EasingMode.Linear) });
                        savableFloorAndNode.NodeType = ENodeType.Ranger;
                        nodeTypeFound = true;
                        break;
                    }
                case "NormalCombat":
                    {
                        newButton.RegisterCallback<ClickEvent>(evt => OnNodeClickHandler(floor, newButton, ENodeType.NormalCombat));
                        savableFloorAndNode.NodeType = ENodeType.NormalCombat;
                        nodeTypeFound = true;
                        break;
                    }
                case "Rest":
                    {
                        newButton.RegisterCallback<ClickEvent>(evt => OnNodeClickHandler(floor, newButton, ENodeType.Rest));
                        savableFloorAndNode.NodeType = ENodeType.Rest;
                        nodeTypeFound = true;
                        break;
                    }
                case "EliteCombat":
                    {
                        newButton.RegisterCallback<ClickEvent>(evt => OnNodeClickHandler(floor, newButton, ENodeType.EliteCombat));
                        savableFloorAndNode.NodeType = ENodeType.EliteCombat;
                        nodeTypeFound = true;
                        break;
                    }
                case "Boss":
                    {
                        newButton.RegisterCallback<ClickEvent>(evt => OnNodeClickHandler(floor, newButton, ENodeType.Boss));
                        nodeTypeFound = true;
                        Texture2D bossIcon = bossIconsList.FirstOrDefault(SBossIconData => SBossIconData.biome == GameManager.Instance.currentBiome).BossIcon.texture;
                        newButton.Q("BossIcon").style.backgroundImage = bossIcon;
                        HelperContainer.Q("Legend").Q("BossIcon").style.backgroundImage = bossIcon;
                        savableFloorAndNode.NodeType = ENodeType.Boss;
                        templateContainer.style.width = Length.Percent(150);
                        templateContainer.style.height = Length.Percent(150);
                        break;
                    }
                case "FinalBoss":
                    {
                        newButton.RegisterCallback<ClickEvent>(evt => OnNodeClickHandler(floor, newButton, ENodeType.FinalBoss));
                        nodeTypeFound = true;
                        savableFloorAndNode.NodeType = ENodeType.FinalBoss;
                        templateContainer.style.width = Length.Percent(150);
                        templateContainer.style.height = Length.Percent(150);
                        newButton.style.opacity = GameManager.Instance.currentBiome==EBiome.StJohn ? 100f : 0;
                        break;
                    }
                default:
                    break;
            }
            if (nodeTypeFound)
                break;
        }
        newButton.SetEnabled(false);
        newButton.name = nodeName[..^2];
        
        savableFloorAndNodeList.Add(savableFloorAndNode);
    }
    VisualTreeAsset CalculateNodeProbability(int floorNumber)
    {
        ENodeType nodeTypeToUse = ENodeType.Ranger;
        int totalWeights = 0;
        Dictionary<SNodeTypeProbability, int> nodeWeights = new Dictionary<SNodeTypeProbability, int>();

        //find which node type to use
        foreach (var mapNode in floorDataList[floorNumber].nodeTypesForThisFloor)
        {
            totalWeights += mapNode.nodeProbabilityWeight;
            nodeWeights.Add(mapNode, totalWeights);
        }
        int result = Random.Range(0, totalWeights);
        foreach (var node in nodeWeights)
        {
            if (result <= node.Value)
            {
                nodeTypeToUse =node.Key.nodeType;
                break;
            }
        }
        //get node type matching UXML to return
        foreach (var node in nodeTypeDataList)
        {
            if (node.nodeType == nodeTypeToUse)
            {
                return node.nodeUXML;
            }
        }
        return null;
    }
    void GeneratePaths()
    {
        for (int i = 0; i < TOTAL_FLOORS; i++)
        {
            SavableActivePaths savableActivePaths = new SavableActivePaths();
            string startingFloor = "Floor_" + i;
            string destinationFloor = "Floor_" + (i + 1);
            VisualElement floorToFloor = MapPathContainer.Q(startingFloor +"_"+ destinationFloor);
            savableActivePaths.FloorToFloorID = startingFloor + "_" + destinationFloor;
            if (floorToFloor != null)
            {
                int prevNumbOfPaths = 0;//used to make sure all nodes are connected
                for (int n = 0; n < floorAndNodesList[i].Count; n++)
                {
                    if (floorToFloor.ClassListContains("FinalBossPath") && GameManager.Instance.currentBiome != EBiome.StJohn)
                    {
                        break;
                    }
                    else
                    {
                        floorToFloor.style.display = DisplayStyle.Flex;
                    }
                    string nodeFrom = "Node_" + n;
                    string nodeTo;
                    int numbOfPaths = Random.Range(1, 3);
                    VisualElement pathContainer = null;
                    if (numbOfPaths == 2)
                    {
                        pathContainer = floorToFloor.Q(nodeFrom + "_Path_" + numbOfPaths);
                        prevNumbOfPaths = 2;
                    }
                    else
                    {
                        //logic to keep it random but also to make sure all nodes are connected
                        int PathNumb = 1;
                        if (prevNumbOfPaths == 2 && n + 1 < floorAndNodesList[i].Count)
                        {
                            PathNumb = Random.Range(1, 3);
                            pathContainer = floorToFloor.Q(nodeFrom + "_Path_" + numbOfPaths + "_" + PathNumb); //random
                        }
                        else if (n + 1 >= floorAndNodesList[i].Count)
                        {
                            numbOfPaths = 2;
                            pathContainer = floorToFloor.Q(nodeFrom + "_Path_" + numbOfPaths);//last path always connects
                        }
                        else
                        {
                            pathContainer = floorToFloor.Q(nodeFrom + "_Path_" + numbOfPaths + "_" + PathNumb);//top path
                        }
                        
                        prevNumbOfPaths = 1;
                    }
                    if (pathContainer != null)
                    {
                        foreach (var child in pathContainer.Children())
                        {
                            nodeTo = "Node_" + child.name[^1];
                            ConnectNodes(startingFloor, nodeFrom, destinationFloor, nodeTo);
                        }

                        pathContainer.style.display = DisplayStyle.Flex;
                        savableActivePaths.NodePathID = pathContainer.name;
                        savableActivePathsList.Add(savableActivePaths);
                    }
                    else
                    {
                        for(int j =0;j< floorAndNodesList[i+1].Count; j++)
                        {
                            nodeTo = "Node_" + j;

                            if (floorToFloor.Q(nodeFrom + "_" + nodeTo) != null)
                            {
                                ConnectNodes(startingFloor, nodeFrom, destinationFloor, nodeTo);
                            }
                            if (i == 0)//initilize player connected node list
                            {
                                playerLocation.connectedNodeList.Add(MapNodesContainer.Q(destinationFloor).Q<Button>(nodeTo));
                            }
                        }
                    }
                }
            }
        }
    }
    void ConnectNodes(string floorFrom,string nodeFrom, string floorTo, string nodeTo)
    {
        AddConnectedNodeList(connectedNodeList, MapNodesContainer.Q(floorFrom).Q<Button>(nodeFrom), MapNodesContainer.Q(floorTo).Q<Button>(nodeTo));
        SavebleConnectedNodes savebleConnectedNodes = new SavebleConnectedNodes();
        savebleConnectedNodes.FloorID = floorFrom;
        savebleConnectedNodes.NodeID = nodeFrom;
        savebleConnectedNodes.ConnectedFloorID = floorTo;
        savebleConnectedNodes.ConnectedNodeID = nodeTo;
        savebleConnectedNodeList.Add(savebleConnectedNodes);
    }
    void EnableConnectedNodes()
    {
        foreach (Button node in playerLocation.connectedNodeList)
        { 
            if(node !=null)
                node.SetEnabled(true);
        }
        StartPulseEffect();
    }
    void DisableConnectedNodes()
    {
        foreach (Button node in playerLocation.connectedNodeList)
        {
            if (node != null)
            {
                RemovePulseEffect();
                node.SetEnabled(false);
            }     
        }
    }
    void OnNodeClickHandler(int floor,Button node, ENodeType nodeType)
    {
        HelperContainer.Q("HelperTipsContainer").style.visibility = Visibility.Hidden;
        displayHelperTips = false;
        currentNodeType = nodeType;
        int initialPathNumb = 0;
        RangerNodeMovement(node,floor, initialPathNumb);
        nodeClosedAnim = false;
        DisableConnectedNodes();
        foreach (var nodeToClose in playerLocation.connectedNodeList) //TODO may switch to close all nodes on a floor
        {
            if (nodeToClose != node)
            {
                foreach (var nodeData in nodeTypeDataList)
                {
                    if (nodeData.nodeType == ENodeType.Closed)
                    {
                        TemplateContainer closedTemplate = SwapToTemplateContainer(nodeData.nodeUXML, playerLocation.node);
                        string floorID = "Floor_" + floor;
                        MapNodesContainer.Q(floorID).Add(closedTemplate);
                        nodeToClose.parent.Add(closedTemplate);
                        closedTemplate.name = nodeToClose.name;
                        for (int i = 0; i < savableFloorAndNodeList.Count; i++)
                        {
                            SavableFloorAndNode savableFloorAndNode = new();
                            savableFloorAndNode = savableFloorAndNodeList[i];
                            if (savableFloorAndNode.NodeID == nodeToClose.name+"_P" && savableFloorAndNode.FloorID == floorID)
                            {
                                savableFloorAndNode.NodeType = ENodeType.Closed;
                                savableFloorAndNodeList[i] = savableFloorAndNode;
                            }
                        }
                    }
                }
            }
        }
        playerLocation.connectedNodeList.Clear();
        playerLocation.connectedNodeList.AddRange(connectedNodeList.ContainsKey(node)? connectedNodeList[node]:new List<Button>());
        playerLocation.playerFLoorID = "Floor_"+floor;
        playerLocation.playerNodeID = node.name;
    }
    //add pulse effect to node
    void SetupPulseEffect(Button node)
    {
        if (!node.ClassListContains("PulseEffect"))
        {
            node.AddToClassList("PulsingTransition");
            node.RegisterCallback<TransitionEndEvent>(evt => node.ToggleInClassList("PulseEffect"));
        }
    }
    void RemovePulseEffect()
    {
        foreach (var node in MapNodesContainer.Query<VisualElement>(className: "PulseEffect").ToList())
        {
            node.RemoveFromClassList("PulseEffect");
        }
        foreach (var node in MapNodesContainer.Query<VisualElement>(className: "PulsingTransition").ToList())
        {
            node.RemoveFromClassList("PulsingTransition");
        }
    }
    //start pulse effect on all active nodes
    void StartPulseEffect()
    {
        foreach(var connectedNode in playerLocation.connectedNodeList)
        {
            SetupPulseEffect(connectedNode);
            MapNodesContainer.schedule.Execute(() => connectedNode.ToggleInClassList("PulseEffect")).StartingIn(100);
        }
    }
    //called to generate a new level using the current node type set in the OnNodeClickHandler
    public void StartNewLevel(ENodeType forceLoadNodeType = ENodeType.MAX)
    {
        HideMap();
        if (forceLoadNodeType != ENodeType.MAX)
            currentNodeType = forceLoadNodeType;
        LevelGenerator levelGen = Instantiate(LevelGeneratorPrefab, new Vector3(0, 0, 0), Quaternion.identity);

        levelGen.Init(currentNodeType, GameManager.Instance.currentBiome);
        levelGen.GenerateLevel();
        levelGen.SpawnEnemies();
    }
    //uses GameManager to load a new scene based on ENodeType
    IEnumerator LoadNewLevel(VisualElement targetNode)
    {
        while (!playerLocation.node.worldBound.Overlaps(targetNode.worldBound))
        {
            yield return null;
        }
        float time = 0f;
        while (time < 0.5f)//for better transition to the loading screen
        {
            time += Time.deltaTime;
            yield return null;
        }
        GameManager.Instance.LoadScene(HonkScenes.Game, SaveBeforeLoad: true);
    }
    public void ResetMapToDefault(bool displayTips = false)
    {
        DecorationContainer.Children().ToList().ForEach(biome => biome.style.display = DisplayStyle.None);
        //RESET PATHS
        MapPathContainer.Query<VisualElement>()
            .Where(ve => ve.name != null && Regex.IsMatch(ve.name, @"^Node_\d_Path_.+$"))
            .ForEach(ve => ve.style.display = DisplayStyle.None);

        RemovePulseEffect();
        displayHelperTips = displayTips;
        HelperContainer.Q("HelperTipsContainer").style.display = displayHelperTips ? DisplayStyle.Flex : DisplayStyle.None;
        connectedNodeList.Clear();
        if (playerLocation.node != null)
        {
            playerLocation.node.visible = false;
        }
        playerLocation.connectedNodeList.Clear();

        playerLocation.playerFLoorID = "Floor_0";
        playerLocation.playerNodeID = "Node_0";
        currentNodeType = ENodeType.NormalCombat;
        //REMOVE NODES
        MapNodesContainer.Query<VisualElement>()
            .Where(b => b.name != null && Regex.IsMatch(b.name, @"Node_\d"))
            .ForEach(b => b.RemoveFromHierarchy());
        //clear saved data
        savableActivePathsList.Clear();
        savableFloorAndNodeList.Clear();
        savebleConnectedNodeList.Clear();

    }
    void RangerNodeMovement(VisualElement targetNode,int floorNumb, int pathNumb)
    {
        //find path segments between ranger and target node
        List<VisualElement> pathSegment = new List<VisualElement>();
        VisualElement test = MapPathContainer.Q("Floor_" + (floorNumb - 1) + "_Floor_" + floorNumb);
        if (test!=null)
        {
            VisualElement test2 = test.Q(playerLocation.node.name + "_" + targetNode.name);
            if (test2 != null)
            {
                pathSegment = test2.Children().ToList();
            }
            else
            {
                test2 = test.Q(playerLocation.node.name + "_Path_1_1");
                if (test2 != null && test2.resolvedStyle.display != DisplayStyle.None && test2.Q("P_" + playerLocation.node.name + "_" + targetNode.name)!=null)
                {
                    pathSegment = test2.Q("P_" + playerLocation.node.name + "_" + targetNode.name).Children().ToList();
                }
                else
                {
                    test2 = test.Q(playerLocation.node.name + "_Path_1_2");
                    if (test2 != null && test2.resolvedStyle.display != DisplayStyle.None && test2.Q("P_" + playerLocation.node.name + "_" + targetNode.name)!=null)
                    {
                        pathSegment = test2.Q("P_" + playerLocation.node.name + "_" + targetNode.name).Children().ToList();
                    }
                    else
                    {
                        test2 = test.Q(playerLocation.node.name + "_Path_2");
                        if (test2 != null && test2.Q("P_" + playerLocation.node.name + "_" + targetNode.name) != null)
                        {
                            pathSegment = test2.Q("P_" + playerLocation.node.name + "_" + targetNode.name).Children().ToList();

                        }
                    }
                }
            }
        }
        //move ranger node to final destination
        if (pathNumb>=pathSegment.Count && nodeClosedAnim==false)
        {
            nodeClosedAnim = true;
            foreach (var nodeData in nodeTypeDataList)
            {
                if (nodeData.nodeType == ENodeType.Closed)
                {
                    TemplateContainer closedTemplate = SwapToTemplateContainer(nodeData.nodeUXML, playerLocation.node);
                    string floorID = "Floor_" + floorNumb;
                    MapNodesContainer.Q(floorID).Add(closedTemplate);
                    targetNode.parent.Add(closedTemplate);
                    closedTemplate.name = targetNode.name;
                    for (int i = 0; i < savableFloorAndNodeList.Count; i++)
                    {
                        SavableFloorAndNode savableFloorAndNode = new();
                        savableFloorAndNode = savableFloorAndNodeList[i];
                        if (savableFloorAndNode.NodeID == targetNode.name + "_P" && savableFloorAndNode.FloorID == floorID)
                        {
                            savableFloorAndNode.NodeType = ENodeType.Closed;
                            savableFloorAndNodeList[i] = savableFloorAndNode;
                            break;
                        }
                    }
                }
            }
            Vector2 nodePOS = targetNode.worldBound.center;
            Vector2 moveTo = playerLocation.node.parent.WorldToLocal(nodePOS);

            float x = moveTo.x - playerLocation.node.layout.center.x;
            float y = moveTo.y - playerLocation.node.layout.center.y;

            playerLocation.node.style.translate = new Translate(x, y, 0);
            playerLocation.node.name = targetNode.name;
            StartCoroutine(LoadNewLevel(targetNode));
            return;
        }
        //move ranger node along the path
        if (pathSegment != null && pathNumb < pathSegment.Count)
        {
            Vector2 pathPOS = pathSegment[pathNumb].worldBound.center;
            Vector2 moveTo = playerLocation.node.parent.WorldToLocal(pathPOS);

            float x = moveTo.x - playerLocation.node.layout.center.x;
            float y = moveTo.y - playerLocation.node.layout.center.y;

            playerLocation.node.style.translate = new Translate(x, y, 0);

            playerLocation.node.RegisterCallbackOnce<TransitionEndEvent>(evt =>
            {
                RangerNodeMovement(targetNode, floorNumb, pathNumb + 1);   
            });
        } 
    }
    public void ShowMap()
    {
        OverworldMapRootVE.AddToClassList("Active");
        OverworldMapRootVE.RemoveFromClassList("Inactive");
        EnableConnectedNodes();
    }
    public void HideMap()
    {
        OverworldMapRootVE.AddToClassList("Inactive");
        OverworldMapRootVE.RemoveFromClassList("Active"); 
    }
    void AddFloorNodeList(Dictionary<int, List<Button>> floorDictionary, int key, Button value)
    {
        if (!floorDictionary.ContainsKey(key))
            floorDictionary.Add(key, new List<Button>());

        floorDictionary[key].Add(value);
    }
    void AddFloorTmeplateList(Dictionary<int, List<TemplateContainer>> floorDictionary, int key, TemplateContainer value)
    {
        if (!floorDictionary.ContainsKey(key))
            floorDictionary.Add(key, new List<TemplateContainer>());

        floorDictionary[key].Add(value);
    }
    void AddConnectedNodeList(Dictionary<Button, List<Button>> floorDictionary, Button key, Button value)
    {
        if (!floorDictionary.ContainsKey(key))
            floorDictionary.Add(key, new List<Button>());

        floorDictionary[key].Add(value);
    }
    TemplateContainer SwapToTemplateContainer(VisualTreeAsset visualTreeAsset, VisualElement placeHolderVE,bool style=true)
    {
        TemplateContainer templateContainer = visualTreeAsset.Instantiate();
        templateContainer.style.position = Position.Absolute;
        templateContainer.style.top = (style)? placeHolderVE.style.top : placeHolderVE.resolvedStyle.top;
        templateContainer.style.left = (style) ? placeHolderVE.style.left : placeHolderVE.resolvedStyle.left;
        templateContainer.style.width = Length.Percent(100);
        templateContainer.style.height = Length.Percent(100);
        templateContainer.pickingMode = PickingMode.Ignore;
        return templateContainer;
    }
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
            Init();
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
    public void SaveAllData()
    {
        //saving the entire level would be insane and not doable in the short time we have, so we're saving what the level should be and generating a new one. Players could abuse this to generate a favorable level but like, is it that big of a deal? -FT
        SaveManager.Instance.TrySaveData("SaveData.LevelData", "CurrentNodeType", currentNodeType);

        SaveManager.Instance.TrySaveData("SaveData.LevelData", "FloorAndNodeList", savableFloorAndNodeList);

        SaveManager.Instance.TrySaveData("SaveData.LevelData", "ActivePathsList", savableActivePathsList);

        SaveManager.Instance.TrySaveData("SaveData.LevelData", "ConnectedNodesList", savebleConnectedNodeList);
        if(playerLocation.playerFLoorID != null)
        {
            SaveManager.Instance.TrySaveData("SaveData.LevelData", "PlayerLocationFloor", playerLocation.playerFLoorID);
        }
        if (playerLocation.playerNodeID != null)
        {
        SaveManager.Instance.TrySaveData("SaveData.LevelData", "PlayerLocationNode", playerLocation.playerNodeID);
        }
        SaveManager.Instance.TrySaveData("SaveData.LevelData", "Biome", GameManager.Instance.currentBiome);
    }
    public void LoadAllData()
    {
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "CurrentNodeType", out ENodeType l_currentNodeType);
        currentNodeType = l_currentNodeType;
        Init(false,true);
        OverworldMapRootVE.RegisterCallbackOnce<GeometryChangedEvent>(evt => LoadDataAfterGeometryChangedEvent());//Wait for UI to finish loading to get the correct resolvedStyle
    }
    void LoadDataAfterGeometryChangedEvent()
    {
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "FloorAndNodeList", out List<SavableFloorAndNode> l_savableFloorAndNodeList);
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "ActivePathsList", out List<SavableActivePaths> l_savableActivePathsList);
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "ConnectedNodesList", out List<SavebleConnectedNodes> l_savebleConnectedNodeList);
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "PlayerLocationFloor", out string l_playerFLoorID);
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "PlayerLocationNode", out string l_playerNodeID);
        SaveManager.Instance.TryLoadData("SaveData.LevelData", "Biome", out EBiome l_CurrBiome);
        DecorationContainer.Q(l_CurrBiome.ToString()).style.display = DisplayStyle.Flex;

        //PATH SETUP
        foreach (var pathToFlex in l_savableActivePathsList)
        {
            MapPathContainer.Q(pathToFlex.FloorToFloorID).Q(pathToFlex.NodePathID).style.display = DisplayStyle.Flex;
        }

        //NODE SETUP
        foreach (var floorAndNode in l_savableFloorAndNodeList)
        {
            VisualElement floor = MapNodesContainer.Q(floorAndNode.FloorID);
            int floorNumb = int.Parse(floorAndNode.FloorID.Substring(floorAndNode.FloorID.Length-1));
            if (floor != null)
            {
                VisualElement nodePlaceholder = floor.Q(floorAndNode.NodeID);
                if (l_playerFLoorID == floorAndNode.FloorID && l_playerNodeID + "_P" == floorAndNode.NodeID)
                {
                    //add closed node behind player
                    AddToMapNodesContainer(
                        SwapToTemplateContainer(
                            nodeTypeDataList.AsQueryable().Where(b => b.nodeType == ENodeType.Closed).First().nodeUXML,
                            nodePlaceholder,
                            false),
                        floorNumb,
                        floorAndNode.NodeID);
                    //add player
                    AddToMapNodesContainer(
                        SwapToTemplateContainer(
                            nodeTypeDataList.AsQueryable().Where(b => b.nodeType == ENodeType.Ranger).First().nodeUXML,
                            nodePlaceholder,
                            false),
                        floorNumb,
                        floorAndNode.NodeID);
                }
                else if (floorAndNode.NodeType != ENodeType.Ranger)
                {
                    AddToMapNodesContainer(
                        SwapToTemplateContainer(
                            nodeTypeDataList.AsQueryable().Where(b => b.nodeType == floorAndNode.NodeType).First().nodeUXML,
                            nodePlaceholder,
                            false),
                        floorNumb,
                        floorAndNode.NodeID);
                }
                else
                {
                    //closed node in the first node
                    AddToMapNodesContainer(
                            SwapToTemplateContainer(
                                nodeTypeDataList.AsQueryable().Where(b => b.nodeType == ENodeType.Closed).First().nodeUXML,
                                nodePlaceholder,
                                false),
                            floorNumb,
                            floorAndNode.NodeID);
                }
                
            }
        }

        //CONNECT NODES
        foreach (var connectID in l_savebleConnectedNodeList)
        {
            ConnectNodes(connectID.FloorID, connectID.NodeID, connectID.ConnectedFloorID, connectID.ConnectedNodeID);
        }

        //SETUP PLAYER
        Button targetNode = MapNodesContainer.Q(l_playerFLoorID).Q<Button>(l_playerNodeID);
        playerLocation.connectedNodeList.Clear();
        playerLocation.connectedNodeList.AddRange(connectedNodeList.ContainsKey(targetNode) ? connectedNodeList[targetNode] : new List<Button>());

        //transfer saved data
        savableFloorAndNodeList = l_savableFloorAndNodeList;
        savableActivePathsList = l_savableActivePathsList;
        savebleConnectedNodeList = l_savebleConnectedNodeList;
        playerLocation.playerFLoorID = l_playerFLoorID;
        playerLocation.playerNodeID = l_playerNodeID;
    }
}
//REF:
//https://discussions.unity.com/t/positioning-gameobjects-based-on-visualelement-coordinates/816256