using MapButtonInterface;
using NUnit.Framework.Interfaces;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

//using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI.MessageBox;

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
[System.Serializable]
public struct SMapNode
{
    [SerializeField] public ENodeType nodeType;
    [Range(0, 100)]
    [SerializeField] public int nodeProbabilityWeight;
}
[System.Serializable]
public struct SFloor
{
    [SerializeField] string floorName;
    [SerializeField] public int numberOfNodesOnThisFloor;
    [SerializeField] public List<SMapNode> nodeTypesForThisFloor;
}
[System.Serializable]
public struct SNodeData
{
    [SerializeField] public ENodeType nodeType;
    [SerializeField] public Sprite nodeIcon;
}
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
    None,
    MAX
}

public class OverworldMapHandler : MonoBehaviour
{
    VisualElement mapContainer;
    VisualElement paperMap;
    VisualElement mainScreenArea;
    VisualElement NodeArea;
    Button toggleMap; //TODO used for testing **REMOVE**
    

    public List<SFloor> floorData = new List<SFloor>();

    public List<SNodeData> nodeData = new List<SNodeData>();

    Dictionary<int,List<Button>> floorNodesList = new Dictionary<int,List<Button>>();

    public UnityEngine.UI.Image gooseArmyLine;
    public LineConnector lineConnector;
    public GameObject linePrefab;
    GameObject playerLocationNode;//Track the players current node
    int gooseArmyCurrentFloor = 0;//Track what floor the goose line is currently
    int loadLevelDelay = 1;//Timed delay between map and level
    int gooseArmyMoveDelay = 1;//Delay the goose line from moving after picking a node
    List<GameObject> lineConnections = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        mapContainer = root.Q<VisualElement>("MapContainer");
        paperMap = root.Q<VisualElement>("PaperArea");
        mainScreenArea = root.Q<VisualElement>("MainScreenArea");
        NodeArea = root.Q<VisualElement>("NodeArea");

        toggleMap = root.Q<Button>("OpenClose");//TODO used for testing **REMOVE**
        toggleMap.RegisterCallback<ClickEvent>(ToggleMap);//TODO used for testing **REMOVE**

        GenrateFloorAreas();
        GenerateMapNodes();

    }
    void GenrateFloorAreas()
    {
        List<VisualElement> floorList = new List<VisualElement>();

        for (int i=0;i<floorData.Count ;i++) 
        {
            VisualElement floor = new VisualElement();
            floor.name = "Floor"+i;
            floor.style.flexDirection = FlexDirection.Column;
            floor.style.justifyContent = Justify.SpaceAround;
            NodeArea.Add(floor);
        }


    }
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
                ENodeType nodeTypeToUse = ENodeType.None;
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

                //floorNodesList.TryAdd(floorNumb, new List<Button> { GenerateNodeButton(floorNumb, nodeTypeToUse) });
                if (!floorNodesList.ContainsKey(floorNumb))
                {
                    floorNodesList.Add(floorNumb, new List<Button> { GenerateNodeButton(floorNumb, nodeTypeToUse) });
                }
                else
                {
                    floorNodesList[floorNumb].Add(GenerateNodeButton(floorNumb, nodeTypeToUse));
                }
                //enable first floor
                if (firstFloor)
                {  
                    floorNodesList[floorNumb][^1].SetEnabled(true);
                } 
            }
            firstFloor=false;
            floorNumb++;
        }  
    }
    Button GenerateNodeButton(int floorNumber,ENodeType nodeType)
    {
        Button button = new Button();
        button.RegisterCallback<ClickEvent, ENodeType>(OnNodeClickHandler, nodeType);
        button.SetEnabled(false);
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
        NodeArea.Q<VisualElement>("Floor"+ floorNumber).Add(button);
        return button;
    }
    void GenerateNodePOS()
    { 

        //System.Random rand = new System.Random();

        //for (int i = 0; i < floorList.Count; i++)
        //{

        //    int nmbOfNodesOnThisFLoor = floorList[i].nodeList.Count;  

        //    //Last node is the boss node
        //    if (i == floorList.Count)
        //    {
        //        pos = new Vector3(xVal + distanceBetweenX, 0, 0);
        //        floorList[i].nodeList[0].node = floorList[i].nodeList[0].nodeUMXL.CloneTree().Q<Button>();
                
        //        floorList[i].nodeList[0].node.transform.position = pos;
        //    }
        //    else
        //    {
        //        for (int n = 0; n < nmbOfNodesOnThisFLoor; n++)
        //        {
        //            pos = new Vector3(rand.Next((int)xVal, (int)(xVal + (distanceBetweenX / 2))), rand.Next((int)yVal, (int)(yVal + (distanceBetweenY / 2))), 0);
        //            floorList[i].nodeList[n].node.transform.position = pos;
        //            yVal += distanceBetweenY;
        //        }
        //    }
        //    xVal += distanceBetweenX;
        //}
        //int screenW = Screen.width;
        //int screenH = Screen.height;

        //float xVal = -0.4f * screenW;
        //float distanceBetweenX = ((xVal / floorList.Count) * 2f) * -1;
        //foreach(SFloor floor in floorList)
        //{
        //    float yVal = -0.4f * screenH;
        //    float distanceBetweenY = ((yVal / floor.nodeList.Count) * 2f) * -1;
        //    if (nmbOfNodes == -1)
        //    {
        //        //Boss node
        //        pos = new Vector3(xVal + distanceBetweenX, 0, 0);
        //        nodePosList.Add(pos);
        //    }
        //    //else if (nmbOfNodes==1)
        //    //{
        //    //    //first node
        //    //    pos = new Vector3(xVal, 0, 0);
        //    //    nodePosList.Add(pos);
        //    //}
        //    else
        //    {
        //        for (int i = 0; i < nmbOfNodes; i++)
        //        {
        //            pos = new Vector3(rand.Next((int)xVal, (int)(xVal + (distanceBetweenX / 2))), rand.Next((int)yVal, (int)(yVal + (distanceBetweenY / 2))), 0);
        //            nodePosList.Add(pos);
        //            yVal += distanceBetweenY;
        //        }
        //    }
        //    xVal += distanceBetweenX;
        //}
    }
    public void ToggleMap(ClickEvent clickEvent)
    {
        if (paperMap.ClassListContains("OpenMapAnim"))
        {
            mainScreenArea.RemoveFromClassList("FadeOut");
            paperMap.RemoveFromClassList("OpenMapAnim");
        }
        else
        {
            mainScreenArea.AddToClassList("FadeOut");
            paperMap.AddToClassList("OpenMapAnim");
        } 
    }
    public void ShowMap()
    {
        //TODO fade out main screen dont use DisplayStyle.Flex
        //mapContainer.style.display = DisplayStyle.Flex;
        mainScreenArea.AddToClassList("FadeOut");
        paperMap.AddToClassList("OpenMapAnim");
    }
    public void HideMap()
    {
        mainScreenArea.RemoveFromClassList("FadeOut");
        //TODO fade in main screen don't use DisplayStyle.None
        paperMap.RemoveFromClassList("OpenMapAnim");
        //mapContainer.style.display = DisplayStyle.None;
        //this.gameObject.SetActive(false);
    }
    private void OnNodeClickHandler(ClickEvent clickEvent,ENodeType nodeType)
    {
        Debug.Log("NodeType: " + nodeType);
        //Move Player Icon
        {
            //INodeHandler nodeHandler;
            //if (playerLocationNode != null)
            //{
            //    if (playerLocationNode.TryGetComponent<INodeHandler>(out nodeHandler))
            //    {
            //        nodeHandler.SetPlayerHere(false);
            //    }
            //}
            //playerLocationNode = node;
            //if (node.TryGetComponent<INodeHandler>(out nodeHandler))
            //{
            //    nodeHandler.SetPlayerHere(true);
            //}
        }
        //disable effect on all buttons
        //foreach (var floor in floorList)
        //{
        //    foreach (var nodeToDisable in floor.nodeList)
        //    {
        //        IPulse pulse;
        //        if (nodeToDisable.node.TryGetComponent<IPulse>(out pulse))
        //        {
        //            pulse.StopPulseEffect();
        //        }
        //        nodeToDisable.node.GetComponent<UnityEngine.UI.Button>().enabled = false;
        //    }
        //}
        //move goosearmy line
        {
            ////if the player clicked on a goosed node delay the army
            //INodeHandler nodeHandler;
            //if (node != null)
            //{
            //    if (node.TryGetComponent<INodeHandler>(out nodeHandler))
            //    {
            //        if (nodeHandler.IsGoosed())
            //        {
            //            gooseArmyMoveDelay = 1;
            //        }
            //    }
            //}
            //MoveGooseLine(false);
        }

        //TODO check node type, load level
        {
            ////if (node.gameObject == combatButtonPrefab)
            //{
            //    //TODO save map
            //    Debug.Log("Saved Scene");
            //    //TODO transition animation'
            //    StartCoroutine(LoadLevel());
            //}
        }

    }
    private IEnumerator LoadLevel()
    {
        yield return new WaitForSeconds(loadLevelDelay);
        FindAnyObjectByType<OverworldMapContainer>().DisplayOverworldMap(false);//TODO change to scene manager
    }
    // Update is called once per frame
    void Update()
    {
        //if (resolution.x != Screen.width || resolution.y != Screen.height)
        //{
        //    resolution.x = Screen.width;
        //    resolution.y = Screen.height;

        //    //TODO adjust icon size

        //    ResetMap();//TODO don't fully reset, need to check if node is complete
        //} 
    }
    void ResetMap()
    {
        ClearMap();
        GenerateNodePOS();
        GenerateMapNodes();
        GenerateLineConnecters();
        MoveGooseLine(true);
    }
    

    

    void AddOrUpdateFloorNode(Dictionary<int, List<GameObject>> floorDictionary, int key, GameObject value)
    {
        if (!floorDictionary.ContainsKey(key))
            floorDictionary.Add(key, new List<GameObject>());

        floorDictionary[key].Add(value);
    }
    
    void GenerateLineConnecters()
    {
        ////TODO check if line is already connected before creating a new one
        //lineConnector.lineGO = linePrefab;
        //INodeHandler nodeHandler;
        //System.Random rnd = new System.Random();
        //for (int i = 0; i < floorNodes.Count-1; i++)
        //{

        //    //attach all top nodes
        //    lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[i][0].transform, floorNodes[i + 1][0].transform));//always connected the buttom nodes
        //    if (floorNodes[i][0].TryGetComponent<INodeHandler>(out nodeHandler))
        //    {
        //        nodeHandler.ConnectedNode(floorNodes[i + 1][0]);
        //        if (floorNodes[i + 1][0].TryGetComponent<INodeHandler>(out nodeHandler))
        //        {
        //            nodeHandler.ConnectedNode(floorNodes[i][0]);
        //        }
        //    }
        //    //attach all buttom nodes
        //    lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[i][floorNodes[i].Count - 1].transform, floorNodes[i + 1][floorNodes[i + 1].Count - 1].transform));//always connected the top nodes
        //    if (floorNodes[i][floorNodes[i].Count - 1].TryGetComponent<INodeHandler>(out nodeHandler))
        //    {
        //        nodeHandler.ConnectedNode(floorNodes[i + 1][floorNodes[i + 1].Count - 1]);
        //        if (floorNodes[i + 1][floorNodes[i + 1].Count - 1].TryGetComponent<INodeHandler>(out nodeHandler))
        //        {
        //            nodeHandler.ConnectedNode(floorNodes[i][floorNodes[i].Count - 1]);
        //        }
        //    }
        //    ////attach all floor 1 nodes to start node
        //    //foreach (var node in floorNodes[1])
        //    //{
        //    //    lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[0][0].transform, node.transform));
        //    //    nodeHandler.ConnectedNode(node);
        //    //    if (node.TryGetComponent<INodeHandler>(out nodeHandler))
        //    //    {
        //    //        nodeHandler.ConnectedNode(floorNodes[0][0]);
        //    //    }
        //    //}
        //    //attach all other nodes
        //    for (int k = 1; k < floorNodes[i].Count; k++)
        //    {
                
        //        int numbOfConnectedNodes = rnd.Next(1, 3);
        //        for (int j = 0; j < numbOfConnectedNodes; j++)
        //        {
        //            if (floorNodes[i + 1].Count == 1)
        //            {
        //                //BossFloor
        //                lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[i][k].transform, floorNodes[i + 1][0].transform));
        //                if (floorNodes[i][k].TryGetComponent<INodeHandler>(out nodeHandler))
        //                {
        //                    nodeHandler.ConnectedNode(floorNodes[i + 1][0]);

        //                }
        //            }
        //            else if (floorNodes[i + 1].Count > (j + k))
        //            {
        //                lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[i][k].transform, floorNodes[i + 1][k + j].transform));
        //                if (floorNodes[i][k].TryGetComponent<INodeHandler>(out nodeHandler))
        //                {
        //                    nodeHandler.ConnectedNode(floorNodes[i + 1][k + j]);
        //                    if (floorNodes[i + 1][k + j].TryGetComponent<INodeHandler>(out nodeHandler))
        //                    {
        //                        nodeHandler.ConnectedNode(floorNodes[i][k]);
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    //TODO check if a node is not connected
        //}
    }

    public void ReDrawLineConnections()
    {
        //foreach (var line in lineConnections)
        //{
        //    Destroy(line);
        //}
        //lineConnections.Clear();
        //lineConnector.lineGO = linePrefab;
        //INodeHandler nodeHandler;
        //foreach (var (floor, nodes) in floorNodes)
        //{
        //    foreach (var node in nodes)
        //    {
        //        if (node.TryGetComponent<INodeHandler>(out nodeHandler))
        //        {
        //            foreach (var connectedNode in nodeHandler.GetConnectedNodes())
        //            {
        //                lineConnections.Add(lineConnector.GenerateLineConnection(node.transform, connectedNode.transform));
        //            }
        //        }
        //    }
        //}
    }

    void MoveGooseLine(bool reset)
    {
       
        //INodeHandler nodeHandler;
        //int screenW = Screen.width;
        //int screenH = Screen.height;

        //float xVal = -0.95f * screenW;

        //RectTransform gooseArmyLineRectTransform = gooseArmyLine.GetComponent<RectTransform>();
        //gooseArmyLineRectTransform.SetParent(mapCanvas.transform);
        //gooseArmyLineRectTransform.sizeDelta = resolution;
        //if (reset)
        //{
        //    gooseArmyLineRectTransform.transform.localPosition = new Vector3(xVal, 0, 0);
        //    gooseArmyCurrentFloor = 0;
        //    gooseArmyMoveDelay = 1;//TODO don't hardcode here
        //}
        //else
        //{
        //    if (gooseArmyMoveDelay <= 0)
        //    {
        //        float distanceBetweenX = ((xVal / numbOfNodesPerFloor.Count) * 0.88f) * -1; ;
        //        Vector3 ogPos = gooseArmyLineRectTransform.transform.localPosition;
        //        gooseArmyLineRectTransform.transform.localPosition = new Vector3(ogPos.x + distanceBetweenX, 0, 0);
        //        xVal += distanceBetweenX;
        //        //switch icons of buttons behind line to a goose icon
        //        foreach (var node in floorNodes[gooseArmyCurrentFloor])
        //        {
        //            if (node.TryGetComponent<INodeHandler>(out nodeHandler))
        //            {
        //                nodeHandler.SetGoosed(true);
        //            }
        //        }
        //        gooseArmyCurrentFloor++;
        //    }
        //    else
        //    {
        //        gooseArmyMoveDelay--;
        //    }
            

        //}    
        

    }

    void GenerateOddsForNodes()
    {
        
    }
    
    void ClearMap()
    {
        //foreach (var (floor,nodeList) in floorNodes)
        //{
        //    foreach (var node in nodeList)
        //    {
        //        Destroy(node);
        //    }
        //    nodeList.Clear();
        //}

        //foreach (var line in lineConnections)
        //{
        //    Destroy(line);
        //}
        //lineConnections.Clear();
        //nodePosList.Clear();
        


    }

}
