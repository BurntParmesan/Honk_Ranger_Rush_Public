using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.VFX;
using static UnityEditor.Rendering.FilterWindow;
using static UnityEngine.Rendering.DebugUI.MessageBox;
using Random = UnityEngine.Random;
[RequireComponent(typeof(UIDocument))]
public class OverworldMapManager : MonoBehaviour
{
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

    [SerializeField] List<SNodeTypeData> nodeTypeDataList;
    [SerializeField] List<SFloor> floorDataList;
    Dictionary<Button, List<Button>> connectedNodeList;
    SPlayerLocationAndConnectedNodes playerLocation;
    Dictionary<int, List<Button>> floorAndNodesList;//used for setup
    //Dictionary<int, List<TemplateContainer>> floorAndTemplatesList = new Dictionary<int, List<TemplateContainer>>();//what is currently on the map
    bool displayHelperTips = true;

    void OnEnable()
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

            //setup floors and node list
            for (int i = 0; i < TOTAL_FLOORS; i++)
            {
                int nodeIndex = 0;
                foreach (var node in MapNodesContainer.Q("Floor_" + i).Query<Button>().ToList())
                {
                    AddFloorNodeList(floorAndNodesList,i, MapNodesContainer.Q("Floor_" + i).Q<Button>("Node_" + nodeIndex));
                    nodeIndex++;
                }
            }

            //Display helper tips
            HelperContainer.Q("HelperTipsContainer").style.display = displayHelperTips ? DisplayStyle.Flex : DisplayStyle.None;
            //Wait for UI to finish loading to get the correct resolvedStyle
            OverworldMapRootVE.RegisterCallback<GeometryChangedEvent>(evt => SetupMap());
            //TODO TESTING switch to show legend
            HelperContainer.Q("LegendPopup").RegisterCallback<MouseEnterEvent>(evt => ResetMap(), TrickleDown.TrickleDown);
        }
    }
    void SetupMap()
    {
        GenerateMapNodes();
        GeneratePaths();
        EnableConnectedNodes();
    }
    void GenerateMapNodes()
    {
        if (floorAndNodesList==null || floorAndNodesList.Count <= 0)
            return;

        foreach (var (floor,nodeList) in floorAndNodesList)
        {
            foreach (var node in nodeList)
            {
                TemplateContainer newTemplate = CalculateNodeProbability(floor).Instantiate();
                //AddFloorTmeplateList(floorAndTemplatesList,floor, newTemplate);
                MapNodesContainer.Q("Floor_" + floor).Add(newTemplate);
                //newTemplate.name = node.name;
                newTemplate.style.position = Position.Absolute;
                newTemplate .style.top = node.resolvedStyle.top;
                newTemplate.style.left = node.resolvedStyle.left;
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
        //GeneratePaths();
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
                        int PathNumb = 1;
                        if (prevNumbOfPaths == 2)
                            PathNumb = Random.Range(1, 3);
                        pathContainer = floorToFloor.Q(nodeFrom + "_Path_" + numbOfPaths + "_" + PathNumb);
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
                            if (i == 0)//TODO find better solution in the future
                            {
                                playerLocation.connectedNodeList.Add(MapNodesContainer.Q(destinationFloor).Q<Button>(nodeTo));
                            }
                        }
                    }
                }
            }
        }
        //EnableConnectedNodes();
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
    }
    void DisableConnectedNodes()
    {
        foreach (Button node in playerLocation.connectedNodeList)
        {
            if (node != null)
                node.SetEnabled(false);
        }
    }
    void OnNodeClickHandler(int floor,Button node, ENodeType nodeType)
    {
        Debug.Log("Node Clicked : "+ nodeType.ToString());
   
        if (nodeType != ENodeType.Boss)
        {
            //TODO play animation of player moving to new node, maybe use path positions

            //transform the node clicked into a ranger node
            foreach (var nodeData in nodeTypeDataList)
            {
                if (nodeData.nodeType == ENodeType.Ranger)
                {
                    TemplateContainer rangerTemplate = nodeData.nodeUXML.Instantiate();
                    MapNodesContainer.Q("Floor_" + floor).Add(rangerTemplate);
                    rangerTemplate.style.position = Position.Absolute;
                    rangerTemplate.style.top = node.style.top;
                    rangerTemplate.style.left = node.style.left;
                    rangerTemplate.style.width = Length.Percent(100);
                    rangerTemplate.style.height = Length.Percent(100);
                    rangerTemplate.pickingMode = PickingMode.Ignore;
                    node.parent.Add(rangerTemplate);
                }
                if (nodeData.nodeType == ENodeType.Closed)
                {
                    TemplateContainer closedTemplate = nodeData.nodeUXML.Instantiate();
                    MapNodesContainer.Q("Floor_" + (floor-1)).Add(closedTemplate);
                    closedTemplate.style.position = Position.Absolute;
                    closedTemplate.style.top = playerLocation.node.style.top;
                    closedTemplate.style.left = playerLocation.node.style.left;
                    closedTemplate.style.width = Length.Percent(100);
                    closedTemplate.style.height = Length.Percent(100);
                    closedTemplate.pickingMode = PickingMode.Ignore;
                    playerLocation.node.parent.Add(closedTemplate);
                }
            }

            playerLocation.node = node;
            DisableConnectedNodes();
            playerLocation.connectedNodeList.Clear();
            playerLocation.connectedNodeList.AddRange(connectedNodeList[node]);
            EnableConnectedNodes();
        } 
    }

    //add pulse effect to node
    void SetupPulseEffect(Button node)
    {
        //if (!hasPulseEffectRegistered.Contains(node))
        //{
        //    node.RegisterCallback<TransitionEndEvent>(evt => node.ToggleInClassList("PulseEffect"));
        //    hasPulseEffectRegistered.Add(node);
        //}
    }
    //start pulse effect on all active nodes
    void StartPulseEffect()
    {
        //foreach (var (floor, nodeList) in floorNodesList)
        //{
        //    foreach (var node in nodeList)
        //    {
        //        if (node.enabledInHierarchy && hasPulseEffectRegistered.Contains(node))
        //        {
        //            paperMap.schedule.Execute(() => node.ToggleInClassList("PulseEffect")).StartingIn(100);
        //        }
        //    }
        //}
    }
    //called to generate a new level using the current node type set in the OnNodeClickHandler
    public void StartNewLevel(ENodeType forceLoadNodeType = ENodeType.MAX)
    {
        //if (forceLoadNodeType != ENodeType.MAX)
        //    currentNodeType = forceLoadNodeType;
        //GenerateNewLevel(currentNodeType);
        //mainScreenArea.RemoveFromClassList("FadeOut");
    }

    public void ResetMap()
    {
        if (floorAndNodesList == null || floorAndNodesList.Count <= 0)
            return;
        //RESET PATH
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
                        pathContainer = floorToFloor.Q("Node_" + n + "_Path_" + p + "_"+ k);
                        if (pathContainer != null)
                        {
                            pathContainer.style.display = DisplayStyle.None;
                        }
                    }
                        
                }
            }
        }
        //RESET NODES
        //if (templateContainerList != null || templateContainerList.Count <= 0)
        //{
        //    IEnumerable<VisualElement> children = MapNodesContainer.Children();
        //    foreach (var child in children)
        //    {
        //        if (templateContainerList.Contains(child))
        //        {
        //            MapNodesContainer.Remove(child);
        //        }
        //    }
        //}


        //TESTING REMOVE
        GeneratePaths();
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
}
