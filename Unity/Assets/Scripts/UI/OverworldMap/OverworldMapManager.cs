using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.VFX;
[RequireComponent(typeof(UIDocument))]
public class OverworldMapManager : MonoBehaviour
{
    const int TOTAL_FLOORS = 5;

    [System.Serializable]
    struct SNodeTypeData
    {
        [SerializeField] public ENodeType nodeType;
        [SerializeField] public VisualTreeAsset nodeIcon;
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

    [SerializeField] List<SNodeTypeData> nodeTypeDataList = new List<SNodeTypeData>();
    Dictionary<Button,List<Button>> connectedNodeList = new Dictionary<Button,List<Button>>();
    SPlayerLocationAndConnectedNodes playerLocation = new SPlayerLocationAndConnectedNodes();
    Dictionary<int, List<Button>> floorAndNodesList = new Dictionary<int, List<Button>>();

    void OnEnable()
    {
        if (TryGetComponent<UIDocument>(out OverworldMapUI))
        {
            OverworldMapRootVE = OverworldMapUI.rootVisualElement.Q("MapContainer");
            DecorationContainer = OverworldMapRootVE.Q("DecorationContainer");
            MapPathContainer = OverworldMapRootVE.Q("MapPathContainer");
            HelperContainer = OverworldMapRootVE.Q("HelperContainer");
            MapNodesContainer = OverworldMapRootVE.Q("MapNodesContainer");

            playerLocation.connectedNodeList.Clear();
            floorAndNodesList.Clear();

            //setup floors and node list
            for (int i = 0; i < TOTAL_FLOORS; i++)
            {
                int nodeIndex = 0;
                foreach (var node in MapNodesContainer.Query<Button>().ToList())
                {
                    AddFloorNodeList(floorAndNodesList,i, MapNodesContainer.Q("Floor_" + i).Q<Button>("Node_" + nodeIndex));
                    nodeIndex++;
                }
            }
        }
    }
    void GenerateMap()
    { 
        
    }
    void AddFloorNodeList(Dictionary<int, List<Button>> floorDictionary, int key, Button value)
    {
        if (!floorDictionary.ContainsKey(key))
            floorDictionary.Add(key, new List<Button>());

        floorDictionary[key].Add(value);
    }
}
