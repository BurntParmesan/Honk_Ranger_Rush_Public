using System.Collections.Generic;
using System.Data.SqlTypes;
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
            OverworldMapRootVE.RegisterCallback<GeometryChangedEvent>(evt => GenerateMapNodes());
            //GenerateMapNodes();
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
                TemplateContainer nodeTOadd = CalculateNodeProbability(floor).Instantiate();
                MapNodesContainer.Q("Floor_" + floor).Add(nodeTOadd);
                nodeTOadd.style.position = Position.Absolute;
                //node.RegisterCallback<GeometryChangedEvent>(evt => {
                    nodeTOadd.style.top = node.resolvedStyle.top;
                    nodeTOadd.style.left = node.resolvedStyle.left;
                //});
                nodeTOadd.style.width = (TOTAL_FLOORS - 1 != floor)?Length.Percent(100) : Length.Percent(150);
                nodeTOadd.style.height = (TOTAL_FLOORS - 1 != floor) ? Length.Percent(100) : Length.Percent(150);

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
}
