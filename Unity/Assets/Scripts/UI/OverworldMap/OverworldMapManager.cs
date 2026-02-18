using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.VFX;
using static UnityEditor.Rendering.FilterWindow;
[RequireComponent(typeof(UIDocument))]
public class OverworldMapManager : MonoBehaviour
{
    const int TOTAL_FLOORS = 5;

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
    struct SPlayerLocationAndConnectedNodes
    {
        public Button Node_0;
        public List<Button> connectedNodeList;
    }

    //UI
    UIDocument OverworldMapUI;
    VisualElement OverworldMapRootVE;
    VisualElement DecorationContainer;
    VisualElement MapPathContainer;
    VisualElement HelperContainer;
    VisualElement MapNodesContainer;

    [SerializeField] List<SNodeTypeData> nodeTypeDataList;
    [SerializeField] List<SFloor> floorDataList;
    Dictionary<Button,List<Button>> connectedNodeList;
    SPlayerLocationAndConnectedNodes playerLocation;
    Dictionary<int, List<Button>> floorAndNodesList;
    List<TemplateContainer> templateContainerList = new List<TemplateContainer>();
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
            OverworldMapRootVE.RegisterCallback<GeometryChangedEvent>(evt => GenerateMapNodes());
            //TESTING
            HelperContainer.Q("LegendPopup").RegisterCallback<MouseEnterEvent>(evt => ResetMap(), TrickleDown.TrickleDown);
            
            GeneratePaths();
        }
    }
    void GenerateMapNodes()
    {
        if (floorAndNodesList==null || floorAndNodesList.Count <= 0)
            return;

        foreach (var (floor,nodeList) in floorAndNodesList)
        {
            foreach (var node in nodeList)
            {
                templateContainerList.Add(CalculateNodeProbability(floor).Instantiate());
                MapNodesContainer.Q("Floor_" + floor).Add(templateContainerList[^1]);
                templateContainerList[^1].style.position = Position.Absolute;
                templateContainerList[^1].style.top = node.resolvedStyle.top;
                templateContainerList[^1].style.left = node.resolvedStyle.left;
                templateContainerList[^1].style.width = (TOTAL_FLOORS - 1 != floor)?Length.Percent(100) : Length.Percent(150);
                templateContainerList[^1].style.height = (TOTAL_FLOORS - 1 != floor) ? Length.Percent(100) : Length.Percent(150);
                node.SetEnabled(false);
            }
        }
    }
    void AddFloorNodeList(Dictionary<int, List<Button>> floorDictionary, int key, Button value)
    {
        if (!floorDictionary.ContainsKey(key))
            floorDictionary.Add(key, new List<Button>());

        floorDictionary[key].Add(value);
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
        for (int i = 1; i < TOTAL_FLOORS-1; i++)
        {
            VisualElement floorToFloor = MapPathContainer.Q("Floor_" + i + "_Floor_" + (i + 1));
            int prevNumbOfPaths = 0;//used to make sure all nodes are connected
            for (int n=0;n< floorAndNodesList[i].Count; n++)
            {
                int numbOfPaths = Random.Range(1, 3);
                VisualElement pathContainer = null;
                if (numbOfPaths == 2)
                {
                    pathContainer = floorToFloor.Q("Node_" + n + "_Path_" + numbOfPaths);
                    prevNumbOfPaths = 2;
                }
                else
                {
                    int PathNumb = 1;
                    if (prevNumbOfPaths==2)
                        PathNumb = Random.Range(1, 3);
                    pathContainer = floorToFloor.Q("Node_" + n + "_Path_" + numbOfPaths+"_"+ PathNumb);
                    prevNumbOfPaths = 1;
                }
                if (pathContainer != null)
                {
                    pathContainer.style.display = DisplayStyle.Flex;
                }
            }
        }
    }
    void OnNodeClickHandler(Button node, ENodeType nodeType)
    { 
    
    }
    void enableConnectedNodes()
    { 
    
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
}
