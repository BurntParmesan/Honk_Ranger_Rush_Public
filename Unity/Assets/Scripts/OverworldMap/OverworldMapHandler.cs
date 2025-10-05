using MapButtonInterface;
using NUnit.Framework.Interfaces;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using Unity.AppUI.UI;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


//using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEditor.Rendering.FilterWindow;
using static UnityEngine.Rendering.DebugUI.MessageBox;
using Button = UnityEngine.UIElements.Button;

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
// + Refactor code to use UI toolkit
//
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
    Closed ,
    Ranger ,
    None,
    MAX
}
public class ConnectedNodes
{
    public Button connectedNode1 { get; set; }
    public Button connectedNode2 { get; set; }
    public CustomLineElement connectingLine { get; set; }
}
public class OverworldMapHandler : MonoBehaviour
{
    public static OverworldMapHandler Instance { get; private set; }

    VisualElement mapContainer;
    VisualElement paperMap;
    VisualElement mainScreenArea;
    VisualElement nodeArea;
    Button toggleMap; //TODO used for testing **REMOVE**

    public List<SFloor> floorData = new List<SFloor>();

    public List<SNodeData> nodeData = new List<SNodeData>();

    Dictionary<int,List<Button>> floorNodesList = new Dictionary<int,List<Button>>();
    
    List<ConnectedNodes> connectedNodesList = new List<ConnectedNodes>();

    List<Button> hasPulseEffectRegistered = new List<Button>();
    //public UnityEngine.UI.Image gooseArmyLine;
    //public LineConnector lineConnector;
    //public GameObject linePrefab;
    Button playerLocationNode;//Track the players current node
    int gooseArmyCurrentFloor = -1;//Track what floor the goose line is currently
    int gooseArmyMoveDelay = 1;//Delay the goose line from moving after picking a node
    int counttest = 0;
    bool rangerActive = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        var root = GetComponent<UIDocument>().rootVisualElement;

        mapContainer = root.Q<VisualElement>("MapContainer");
        paperMap = root.Q<VisualElement>("PaperArea");
        mainScreenArea = root.Q<VisualElement>("MainScreenArea");
        nodeArea = root.Q<VisualElement>("NodeArea");

        toggleMap = root.Q<Button>("OpenClose");//TODO used for testing **REMOVE**
        toggleMap.RegisterCallback<ClickEvent>(ToggleMap);//TODO used for testing **REMOVE**

        //Blackout screen while level loads...TODO move this to game manager for a loading screen.
        mainScreenArea.AddToClassList("FadeOut");
        StartCoroutine(LevelStart());

        GenrateFloorAreas();
        GenerateMapNodes();

        //Ajust node Positions once the UI elements are in place
        foreach (VisualElement floor in nodeArea.GetChildren<VisualElement>(false))
        {
            floor.RegisterCallback<GeometryChangedEvent, VisualElement>(AjustNodePOS, floor);

        }
        GenerateLineConnecters(); 
    }

    private void UpdateLinePositions()
    {
        foreach (var connectedNodes in connectedNodesList)
        {
            Vector2 startPOS = connectedNodes.connectedNode1.worldBound.center;
            Vector2 endPOS = connectedNodes.connectedNode2.worldBound.center;

            connectedNodes.connectingLine.UpdateLine(startPOS, endPOS);
        }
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
            nodeArea.Add(floor);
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

                AddOrUpdateFloorNodeList(floorNodesList, floorNumb, GenerateNodeButton(floorNumb, nodeTypeToUse));
               
                //enable first floor
                if (firstFloor)
                {  
                    floorNodesList[floorNumb][^1].SetEnabled(true);
                    
                    SetupPulseEffect(floorNodesList[floorNumb][^1]);
                } 
            }
            firstFloor=false;
            floorNumb++;
        }  
    }
    Button GenerateNodeButton(int floorNumber,ENodeType nodeType)
    {
        Button button = new Button();
        //button.RegisterCallback<ClickEvent, ENodeType>(OnNodeClickHandler, nodeType);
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
        //TODO enable connected nodes if ranger type node present.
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
    IEnumerator PopInLineEffect()
    {
        float animTime = 1.5f;
        foreach (var item in paperMap.resolvedStyle.transitionDuration)
        {
            animTime = item.value;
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
    private void OnNodeClickHandler(Button node,ENodeType nodeType)
    {
        Debug.Log("NodeType: " + nodeType);
        
        HideMap();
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
        {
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
        }
        //disable all buttons
        {
            foreach (var (floor,nodeList) in floorNodesList)
            {
                foreach (var nodeToDisable in nodeList)
                {
                    nodeToDisable.SetEnabled(false);
                }
            }
        }
        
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

        //load level
        {
            StartCoroutine(LoadLevel());
        }

    }
    void AddOrUpdateFloorNodeList(Dictionary<int, List<Button>> floorDictionary, int key, Button value)
    {
        if (!floorDictionary.ContainsKey(key))
            floorDictionary.Add(key, new List<Button>());

        floorDictionary[key].Add(value);
    }
    
    ConnectedNodes ConnectNodes(Button node1,Button node2, CustomLineElement line)
    {
        ConnectedNodes cn = new ConnectedNodes();

        cn.connectedNode1 = node1;
        cn.connectedNode2 = node2;
        cn.connectingLine = line;
        return cn;
    }
    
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
        Debug.Log("connectedNodesList : "+ connectedNodesList.Count);
    }
    void SetupPulseEffect(Button node)
    {
        if(!hasPulseEffectRegistered.Contains(node)) 
        {
            node.RegisterCallback<TransitionEndEvent>(evt => node.ToggleInClassList("PulseEffect"));
            hasPulseEffectRegistered.Add(node);
        }
    }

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
    IEnumerator LoadLevel()
    {
        mainScreenArea.AddToClassList("FadeOut");
        float animTime = 1.5f;
        foreach (var item in paperMap.resolvedStyle.transitionDuration)
        {
            animTime = item.value;
        };

        yield return new WaitForSeconds(animTime);
        GameManager myManager = GameObject.FindFirstObjectByType<GameManager>();
        myManager.LoadScene(myManager.sceneGame); 
        StartCoroutine(LevelStart());
    }
    IEnumerator LevelStart()
    {
        yield return new WaitForSeconds(0.2f);
        mainScreenArea.RemoveFromClassList("FadeOut");
    }
}
