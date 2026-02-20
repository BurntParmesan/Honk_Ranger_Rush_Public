using HonkSceneTools;
using NUnit.Framework.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.AppUI.UI;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static TreeEditor.TreeEditorHelper;
using static UnityEngine.Rendering.DebugUI;
using Button = UnityEngine.UIElements.Button;
using Random = UnityEngine.Random;
[RequireComponent(typeof(UIDocument))]
public class OverworldMapManager : MonoBehaviour
{
    [SerializeField] bool DEBUG_OPEN_MAP;
    public static OverworldMapManager Instance { get; private set; }
    const int TOTAL_FLOORS = 5;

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
        public Button node;
        public List<Button> connectedNodeList;
    }
    //struct SFloorAndTemplates
    //{
    //    int floorNumber;
    //    List<TemplateContainer> templatesOnThisFloor;
    //}
    //UI
    UIDocument OverworldMapUI;
    VisualElement OverworldMapRootVE;
    VisualElement DecorationContainer;
    VisualElement MapPathContainer;
    VisualElement HelperContainer;
    VisualElement MapNodesContainer;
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
    bool displayHelperTips = true;
    bool nodeClosedAnim = false;
    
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
            floorAndNodesList.Clear();
            //setup floors and node list
            for (int i = 0; i < TOTAL_FLOORS; i++)
            {
                int nodeIndex = 0;
                foreach (var node in MapNodesContainer.Q("Floor_" + i).Query<Button>().ToList())
                {
                    AddFloorNodeList(floorAndNodesList, i, MapNodesContainer.Q("Floor_" + i).Q<Button>("Node_" + nodeIndex));
                    nodeIndex++;
                }
            }
            displayHelperTips = displayerTips;
            //Display helper tips
            HelperContainer.Q("HelperTipsContainer").style.display = displayHelperTips ? DisplayStyle.Flex : DisplayStyle.None;
            //Wait for UI to finish loading to get the correct resolvedStyle
            if(!skipGeneration)
                OverworldMapRootVE.RegisterCallbackOnce<GeometryChangedEvent>(evt => SetupMap());

            HelperContainer.Q("LegendPopup").RegisterCallback<MouseEnterEvent>(evt => { HelperContainer.Q("Legend").style.visibility = Visibility.Visible; });
            HelperContainer.Q("Legend").RegisterCallback<MouseLeaveEvent>(evt => { HelperContainer.Q("Legend").style.visibility = Visibility.Hidden; });
        }
    }
    void SetupMap()
    {
        //TODO pick background matching the current biome
        GenerateMapNodes();
        GeneratePaths();
    }
    void GenerateMapNodes()
    {
        if (floorAndNodesList==null || floorAndNodesList.Count <= 0)
            return;

        foreach (var (floor,nodeList) in floorAndNodesList)
        {
            foreach (var node in nodeList)
            {
                if (floor == 0)
                {
                    foreach (var nodeType in nodeTypeDataList)
                    {
                        if (nodeType.nodeType == ENodeType.Closed)
                        {
                            TemplateContainer closedTemplate = SwapToTemplateContainer(nodeType.nodeUXML, node, false);
                            MapNodesContainer.Q("Floor_" + floor).Add(closedTemplate);
                        }
                    }
                   
                }

                TemplateContainer newTemplate = SwapToTemplateContainer(CalculateNodeProbability(floor), node,false);
                MapNodesContainer.Q("Floor_" + floor).Add(newTemplate);
                newTemplate.style.width = (TOTAL_FLOORS - 1 != floor)?Length.Percent(100) : Length.Percent(150);
                newTemplate.style.height = (TOTAL_FLOORS - 1 != floor) ? Length.Percent(100) : Length.Percent(150);
                Button newButton = newTemplate.Q<Button>("Node_Button");
                foreach (var classes in newButton.GetClasses())
                {
                    bool nodeTypeFound = false;
                    switch (classes)
                    {
                        case "Ranger":
                            {
                                playerLocation.node = newButton;
                                playerLocation.node.style.transitionProperty = new StyleList<StylePropertyName>(new List<StylePropertyName> { "translate" });
                                playerLocation.node.style.transitionDuration = new StyleList<TimeValue>(new List<TimeValue> { new TimeValue(PlayerIconSpeed, TimeUnit.Millisecond) });
                                playerLocation.node.style.transitionTimingFunction = new StyleList<EasingFunction>(new List<EasingFunction> { new EasingFunction(EasingMode.Linear) });
                                nodeTypeFound = true;
                                break;
                            }
                        case "NormalCombat":
                            {
                                newButton.RegisterCallback<ClickEvent>(evt => OnNodeClickHandler(floor, newButton, ENodeType.NormalCombat));
                                nodeTypeFound = true;
                                break;
                            }
                        case "Rest":
                            {
                                newButton.RegisterCallback<ClickEvent>(evt => OnNodeClickHandler(floor, newButton, ENodeType.Rest));
                                nodeTypeFound = true;
                                break;
                            }
                        case "EliteCombat":
                            {
                                newButton.RegisterCallback<ClickEvent>(evt => OnNodeClickHandler(floor, newButton, ENodeType.EliteCombat));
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
                                break;
                            }
                        default:
                            break;
                    }
                    if (nodeTypeFound)
                        break;
                }
                newButton.SetEnabled(false);
                newButton.name = node.name;
                newButton.style.opacity = 100f;
                node.name = "placeholder";
                node.SetEnabled(false);
            }
        }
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
            string startingFloor = "Floor_" + i;
            string destinationFloor = "Floor_" + (i + 1);
            VisualElement floorToFloor = MapPathContainer.Q(startingFloor +"_"+ destinationFloor);
            if (floorToFloor != null)
            {
                int prevNumbOfPaths = 0;//used to make sure all nodes are connected
                for (int n = 0; n < floorAndNodesList[i].Count; n++)
                {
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
                            //string[] nodeNames = child.name.Split('_', StringSplitOptions.RemoveEmptyEntries);
                            nodeTo = "Node_" + child.name[^1];
                            
                            ConnectNodes(startingFloor, nodeFrom, destinationFloor, nodeTo);
                        }

                        pathContainer.style.display = DisplayStyle.Flex;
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
        foreach (var nodeToClose in playerLocation.connectedNodeList)
        {
            if (nodeToClose != node)
            {
                foreach (var nodeData in nodeTypeDataList)
                {
                    if (nodeData.nodeType == ENodeType.Closed)
                    {
                        TemplateContainer closedTemplate = SwapToTemplateContainer(nodeData.nodeUXML, playerLocation.node);
                        MapNodesContainer.Q("Floor_" + (floor - 1)).Add(closedTemplate);
                        nodeToClose.parent.Add(closedTemplate);
                    }
                }
            }
        }
        playerLocation.connectedNodeList.Clear();
        playerLocation.connectedNodeList.AddRange(connectedNodeList.ContainsKey(node)? connectedNodeList[node]:new List<Button>());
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
        //time = 0f;
        //while (time < 0.5f)
        //{
        //    time += Time.deltaTime;
        //    yield return null;
        //}
        //HideMap();
        ResetMap();
    }
    public void ResetMap(bool displayTips = false)
    {
        //OverworldMapRootVE.UnregisterCallback<GeometryChangedEvent>(evt => SetupMap());

        //RESET PATHS
        if (floorAndNodesList != null || floorAndNodesList.Count <= 0)
        {
            for (int i = 1; i < TOTAL_FLOORS - 1; i++)
            {
                VisualElement floorToFloor = MapPathContainer.Q("Floor_" + i + "_Floor_" + (i + 1));
                for (int n = 0; n < floorAndNodesList[i].Count; n++)
                {
                    for (int p = 1; p < 3; p++)
                    {
                        VisualElement pathContainer = floorToFloor.Q("Node_" + n + "_Path_" + p);
                        if (pathContainer != null)
                        {
                            pathContainer.style.display = DisplayStyle.None;
                        }
                        for (int k = 1; k < 3; k++)
                        {
                            pathContainer = floorToFloor.Q("Node_" + n + "_Path_" + p + "_" + k);
                            if (pathContainer != null)
                            {
                                pathContainer.style.display = DisplayStyle.None;
                            }
                        }

                    }
                }
            }
        }
        //RESET NODES
        //TODO may need to change node names to "Node_Button"
        //floorAndNodesList.Clear();
        //setup floors and node list
        //for (int i = 0; i < TOTAL_FLOORS; i++)
        //{
        //    int nodeIndex = 0;
        //    foreach (var node in MapNodesContainer.Q("Floor_" + i).Query<Button>().ToList())
        //    {
        //        AddFloorNodeList(floorAndNodesList, i, MapNodesContainer.Q("Floor_" + i).Q<Button>("Node_" + nodeIndex));
        //        nodeIndex++;
        //    }
        //}
        displayHelperTips = displayTips;
        HelperContainer.Q("HelperTipsContainer").style.display = displayHelperTips ? DisplayStyle.Flex : DisplayStyle.None;
        //playerLocation.connectedNodeList.Clear();
        connectedNodeList.Clear();
        playerLocation.node.visible = false;
        OverworldMapRootVE.RegisterCallbackOnce<GeometryChangedEvent>(evt => SetupMap());
        //SetupMap();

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
                    MapNodesContainer.Q("Floor_" + (floorNumb - 1)).Add(closedTemplate);
                    targetNode.parent.Add(closedTemplate);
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
    public void LoadAllData()
    {
        //TODO
        //SaveManager.Instance.TryLoadData("SaveData.LevelData", "CurrentNodeType", out ENodeType l_currentNodeType);
        //SaveManager.Instance.TryLoadData("SaveData.LevelData", "FloorNodesList", out List<SavableFloorNode> l_FloorNodesList);
        //SaveManager.Instance.TryLoadData("SaveData.LevelData", "ConnectedNodesList", out List<SavableNodeConnection> l_savableNodeConnections);
        //SaveManager.Instance.TryLoadData("SaveData.LevelData", "Biome", out EBiome l_biome);
        //Init(l_biome, true);
        //currentNodeType = l_currentNodeType;

        //Dictionary<SavableFloorNode, Button> AllButtons = new();
        //foreach (SavableFloorNode node in l_FloorNodesList)
        //{
        //    Button b = GenerateNodeButton(node.floor, node.type);
        //    AllButtons.Add(node, b);
        //    AddOrUpdateFloorNodeList(floorNodesList, node.floor, b);
        //}

        //foreach (var button in AllButtons)
        //{
        //    if (button.Key.closed)
        //    {
        //        closedNodes.Add(button.Value);
        //    }
        //}

        //foreach (VisualElement floor in nodeArea.GetChildren<VisualElement>(false))
        //{
        //    floor.RegisterCallback<GeometryChangedEvent, VisualElement>(AjustNodePOS, floor);
        //}
        ////build connections
        //foreach (SavableNodeConnection conn in l_savableNodeConnections)
        //{
        //    KeyValuePair<SavableFloorNode, Button> b1 = AllButtons.Where(x => x.Key.ID == conn.FromID).First();
        //    KeyValuePair<SavableFloorNode, Button> b2 = AllButtons.Where(x => x.Key.ID == conn.ToID).First();
        //    if (b1.Value != null && b2.Value != null)
        //    {
        //        CustomLineElement cle = new CustomLineElement(5, Color.black, b1.Value.worldBound.center, b2.Value.worldBound.center);
        //        connectedNodesList.Add(ConnectNodes(b1.Value, b2.Value, cle));
        //    }
        //}
        //foreach (var connectedNodes in connectedNodesList)
        //{
        //    connectedNodes.connectingLine.AddToClassList("LineHidden");
        //    paperMap.Add(connectedNodes.connectingLine);
        //    connectedNodes.connectingLine.SendToBack();
        //}

        ////place player
        //if (SaveManager.Instance.TryLoadData("SaveData.LevelData", "playerLocationNode", out string l_playerLocationNode))
        //{
        //    var match = AllButtons.Where(x => x.Key.ID == l_playerLocationNode);
        //    if (match.Any())
        //    {
        //        rangerActive = true;
        //        playerLocationNode = AllButtons.Where(x => x.Key.ID == l_playerLocationNode).First().Value;
        //        playerLocationNode.iconImage = nodeData.Where(x => x.nodeType == ENodeType.Ranger).First().nodeIcon.texture;
        //        playerLocationNode.name = ENodeType.Ranger.ToString();
        //    }
        //    else
        //    {
        //        //player has no location on map, what do...
        //        rangerActive = false;
        //        playerLocationNode = null;
        //    }

        //}
        //else
        //{
        //    rangerActive = false;
        //    playerLocationNode = floorNodesList.First().Value.First();
        //}
        //SaveManager.Instance.TryLoadData("SaveData.LevelData", "GooseArmyCurrentFloor", out int l_gooseArmyCurrentFloor);
        //SaveManager.Instance.TryLoadData("SaveData.LevelData", "GooseLineMovementDelay", out int l_gooseLineMovementDelay);

        //while (gooseArmyCurrentFloor < l_gooseArmyCurrentFloor)
        //{
        //    MoveGooseLine(false);
        //}
        //gooseLineMovementDelay = l_gooseLineMovementDelay;

        //AfterLoadSave = true;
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
}
//REF:
//https://discussions.unity.com/t/positioning-gameobjects-based-on-visualelement-coordinates/816256