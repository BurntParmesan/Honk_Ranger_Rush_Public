using MapButtonInterface;
using Mono.Cecil.Cil;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.HID;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR;
using static UnityEditor.MaterialProperty;
using static UnityEngine.Rendering.HighDefinition.CameraSettings;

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



public class OverworldMapHandler : MonoBehaviour
{
    public Canvas mapCanvas;
    public LineConnector lineConnector;
    public GameObject linePrefab;
    public GameObject combatButtonPrefab;
    public GameObject eliteButtonPrefab;
    public GameObject chestButtonPrefab;
    public GameObject shopButtonPrefab;
    public GameObject bossButtonPrefab;
    //public GameObject generateMapButtonPrefab;//TODO for testing ***REMOVE***
    public List<int> numbOfNodesPerFloor = new List<int>();
    public Image gooseArmyLine;

    Vector2 resolution;//Track resolution of screen to check for changes to scale the map
    GameObject playerLocationNode;//Track the players current node
    int gooseArmyCurrentFloor = 0;//Track what floor the goose line is currently
    int loadLevelDelay = 1;//Timed delay between map and level
    int gooseArmyMoveDelay = 1;//Delay the goose line from moving after picking a node
    int maxNumbOfNodesOnFloor = 4;//force max number of nodes per floor
    List<Vector3> nodePosList = new List<Vector3>();
    List<GameObject> randomButtonPrefabs = new List<GameObject>();
    Dictionary<int, List<GameObject>> floorNodes = new Dictionary<int, List<GameObject>>();
    List<GameObject> lineConnections = new List<GameObject>();

    //List<GameObject> regenerateMap = new List<GameObject>();//TODO for testing ***REMOVE***

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        mapCanvas = gameObject.GetComponent<Canvas>();
        randomButtonPrefabs.Add(combatButtonPrefab);
        randomButtonPrefabs.Add(eliteButtonPrefab);
        randomButtonPrefabs.Add(chestButtonPrefab);
        randomButtonPrefabs.Add(shopButtonPrefab);
        
        //TODO make the nodes hold the min and max int for odds
        ////initial setup of odds
        //for (int i = 0; i < floorNodes.Count; i++)
        //{
        //    Dictionary<GameObject,float> tempDict = new Dictionary<GameObject,float>();
        //    tempDict.Add(combatButtonPrefab, 25);
        //    tempDict.Add(eliteButtonPrefab, 25);
        //    tempDict.Add(chestButtonPrefab, 25);
        //    tempDict.Add(shopButtonPrefab, 25);
        //    oddsOfNodeSpawn.Add(i, tempDict);
        //}
        

        //force max number of nodes per floor
        for (int i=0;i< numbOfNodesPerFloor.Count; i++)
        {
            if (numbOfNodesPerFloor[i] > maxNumbOfNodesOnFloor)
            {
                numbOfNodesPerFloor[i] = maxNumbOfNodesOnFloor;
            }
        }

        ResetMap();
        HideMap();
    }
    private void Awake()
    {
        resolution = new Vector2(Screen.width, Screen.height);
    }

    void GenerateNodePOS()
    { 
        Vector3 pos;
        System.Random rand = new System.Random();

        int screenW = Screen.width;
        int screenH = Screen.height;

        float xVal = -0.4f*screenW;
        float distanceBetweenX = ((xVal / numbOfNodesPerFloor.Count )*2f)* -1;
       
        foreach (int nmbOfNodes in numbOfNodesPerFloor)
        {
            float yVal = -0.4f * screenH;
            float distanceBetweenY = ((yVal / nmbOfNodes) * 2f) * -1;
            if (nmbOfNodes == -1)
            {
                //Boss node
                pos = new Vector3(xVal + distanceBetweenX, 0, 0);
                nodePosList.Add(pos);
            }
            //else if (nmbOfNodes==1)
            //{
            //    //first node
            //    pos = new Vector3(xVal, 0, 0);
            //    nodePosList.Add(pos);
            //}
            else
            {
                for (int i = 0; i < nmbOfNodes; i++)
                {
                    pos = new Vector3(rand.Next((int)xVal, (int)(xVal + (distanceBetweenX / 2))), rand.Next((int)yVal, (int)(yVal + (distanceBetweenY / 2))), 0);
                    nodePosList.Add(pos);
                    yVal += distanceBetweenY;
                }
            }
            xVal += distanceBetweenX;
        }
    }
    public void ShowMap()
    {
        this.gameObject.SetActive(true);
        //start effect on connected nods without disabled icon
        {
            INodeHandler nodeHandler;
            if (playerLocationNode != null)
            {
                if (playerLocationNode.TryGetComponent<INodeHandler>(out nodeHandler))
                {
                    foreach (GameObject connectedNode in nodeHandler.GetConnectedNodes())
                    {
                        IPulse pulse;
                        if (connectedNode.TryGetComponent<IPulse>(out pulse))
                        {
                            connectedNode.GetComponent<Button>().enabled = true;
                            pulse.StartPulseEffect();
                        }
                    }
                }
            }
            else
            {
                List<GameObject> buttons;
                floorNodes.TryGetValue(0, out buttons);

                foreach (var node in buttons)
                {
                    node.GetComponent<Button>().enabled = true;
                    node.GetComponent<IPulse>()?.StartPulseEffect();
                }
                


            }
        }

    }
    public void HideMap()
    {
        this.gameObject.SetActive(false);
    }
    private void OnClickMapHandler(GameObject node)
    {
        
        
        //Move Player Icon
        {
            INodeHandler nodeHandler;
            if (playerLocationNode != null)
            {
                if (playerLocationNode.TryGetComponent<INodeHandler>(out nodeHandler))
                {
                    nodeHandler.SetPlayerHere(false);
                }
            }

            playerLocationNode = node;

            if (node.TryGetComponent<INodeHandler>(out nodeHandler))
            {
                nodeHandler.SetPlayerHere(true);
            }

        }

        //disable effect on all buttons
        foreach (var (floor, nodeList) in floorNodes)
        {
            foreach (var nodeToDisable in nodeList)
            {
                IPulse pulse;
                if (nodeToDisable.TryGetComponent<IPulse>(out pulse))
                {
                    pulse.StopPulseEffect();
                }
                nodeToDisable.GetComponent<Button>().enabled = false;
            }
        }

        //move goosearmy line
        {
            //if the player clicked on a goosed node delay the army
            INodeHandler nodeHandler;
            if (node != null)
            {
                if (node.TryGetComponent<INodeHandler>(out nodeHandler))
                {
                    if (nodeHandler.IsGoosed())
                    {
                        gooseArmyMoveDelay = 1;
                    }
                }
            }
            MoveGooseLine(false);
        }

        //TODO check node type, load level
        {
            //if (node.gameObject == combatButtonPrefab)
            {
                //TODO save map
                Debug.Log("Saved Scene");
                //TODO transition animation'
                StartCoroutine(LoadLevel());
            }
        }

    }
    private IEnumerator LoadLevel()
    {
        yield return new WaitForSeconds(loadLevelDelay);
        //TODO change to scene manager
        //SceneManager.LoadScene("tempPlayerMapTrigger");
        HideMap();
        FindAnyObjectByType<OverworldMapContainer>().DisplayTestLevel(true);

    }
    // Update is called once per frame
    void Update()
    {
        if (resolution.x != Screen.width || resolution.y != Screen.height)
        {
            resolution.x = Screen.width;
            resolution.y = Screen.height;
            ResetMap();//TODO don't fully reset, need to check if node is complete
        }

        
    }
    void ResetMap()
    {
        ClearMap();
        GenerateNodePOS();
        GenerateMapNodes();
        GenerateLineConnecters();
        MoveGooseLine(true);
    }
    void GenerateMapNodes()
    {
        
        RectTransform rectTransform;
        System.Random rand = new System.Random();
        GameObject button;
        bool firstFloor = true;
        int indexPOS = 0;
        int indexFloor = 0;

        foreach (int numbOfNodes in numbOfNodesPerFloor)
        {
            //Boss Node
            if (numbOfNodes == -1)
            {
                button = GenerateNodeButton(bossButtonPrefab, nodePosList[nodePosList.Count-1]);//this assumes that the last position is the boss node
                AddOrUpdateFloorNode(floorNodes, indexFloor, button);
                break;
            }

            for (int i=0; i<numbOfNodes ;i++)
            { 
                if (firstFloor)
                {
                    button = GenerateNodeButton(combatButtonPrefab, nodePosList[indexPOS]);
                    button.GetComponent<Button>().enabled = true;
                    //button.GetComponent<IPulse>()?.StartPulseEffect();
                }
                else 
                {
                    button = GenerateNodeButton(randomButtonPrefabs[rand.Next(randomButtonPrefabs.Count)], nodePosList[indexPOS]);
                }

                AddOrUpdateFloorNode(floorNodes, indexFloor, button);
                indexPOS++;
            }

            firstFloor = false;
            indexFloor++;

        }

        {
            //TODO for testing ***REMOVE***
            //button = (GameObject)Instantiate(generateMapButtonPrefab);
            //rectTransform = button.gameObject.GetComponent<RectTransform>();
            //rectTransform.SetParent(mapCanvas.transform);
            //rectTransform.transform.position = new Vector3(-5.5f, 6, 0);//TODO find better solution in the future instead of hardcoded numbers
            //button.GetComponent<Button>().onClick.AddListener(ResetMap);
            //regenerateMap.Add(button);
            //***Remove***
        }
    }

    GameObject GenerateNodeButton(GameObject nodeType, Vector3 pos)
    {
        GameObject button;
        RectTransform rectTransform;

        button = (GameObject)Instantiate(nodeType);
        button.transform.SetParent (mapCanvas.transform);
        rectTransform = button.gameObject.GetComponent<RectTransform>();
        rectTransform.SetParent(mapCanvas.transform);
        rectTransform.transform.localPosition = pos;
        button.GetComponent<Button>().onClick.AddListener(() => OnClickMapHandler(button));
        button.GetComponent<Button>().enabled = false;

        return button;
    }

    void AddOrUpdateFloorNode(Dictionary<int, List<GameObject>> floorDictionary, int key, GameObject value)
    {
        if (!floorDictionary.ContainsKey(key))
            floorDictionary.Add(key, new List<GameObject>());

        floorDictionary[key].Add(value);
    }
    
    void GenerateLineConnecters()
    {
        //TODO check if line is already connected before creating a new one
        lineConnector.lineGO = linePrefab;
        INodeHandler nodeHandler;
        System.Random rnd = new System.Random();
        for (int i = 0; i < floorNodes.Count-1; i++)
        {

            //attach all top nodes
            lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[i][0].transform, floorNodes[i + 1][0].transform));//always connected the buttom nodes
            if (floorNodes[i][0].TryGetComponent<INodeHandler>(out nodeHandler))
            {
                nodeHandler.ConnectedNode(floorNodes[i + 1][0]);
                if (floorNodes[i + 1][0].TryGetComponent<INodeHandler>(out nodeHandler))
                {
                    nodeHandler.ConnectedNode(floorNodes[i][0]);
                }
            }
            //attach all buttom nodes
            lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[i][floorNodes[i].Count - 1].transform, floorNodes[i + 1][floorNodes[i + 1].Count - 1].transform));//always connected the top nodes
            if (floorNodes[i][floorNodes[i].Count - 1].TryGetComponent<INodeHandler>(out nodeHandler))
            {
                nodeHandler.ConnectedNode(floorNodes[i + 1][floorNodes[i + 1].Count - 1]);
                if (floorNodes[i + 1][floorNodes[i + 1].Count - 1].TryGetComponent<INodeHandler>(out nodeHandler))
                {
                    nodeHandler.ConnectedNode(floorNodes[i][floorNodes[i].Count - 1]);
                }
            }
            ////attach all floor 1 nodes to start node
            //foreach (var node in floorNodes[1])
            //{
            //    lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[0][0].transform, node.transform));
            //    nodeHandler.ConnectedNode(node);
            //    if (node.TryGetComponent<INodeHandler>(out nodeHandler))
            //    {
            //        nodeHandler.ConnectedNode(floorNodes[0][0]);
            //    }
            //}
            //attach all other nodes
            for (int k = 1; k < floorNodes[i].Count; k++)
            {
                
                int numbOfConnectedNodes = rnd.Next(1, 3);
                for (int j = 0; j < numbOfConnectedNodes; j++)
                {
                    if (floorNodes[i + 1].Count == 1)
                    {
                        //BossFloor
                        lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[i][k].transform, floorNodes[i + 1][0].transform));
                        if (floorNodes[i][k].TryGetComponent<INodeHandler>(out nodeHandler))
                        {
                            nodeHandler.ConnectedNode(floorNodes[i + 1][0]);

                        }
                    }
                    else if (floorNodes[i + 1].Count > (j + k))
                    {
                        lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[i][k].transform, floorNodes[i + 1][k + j].transform));
                        if (floorNodes[i][k].TryGetComponent<INodeHandler>(out nodeHandler))
                        {
                            nodeHandler.ConnectedNode(floorNodes[i + 1][k + j]);
                            if (floorNodes[i + 1][k + j].TryGetComponent<INodeHandler>(out nodeHandler))
                            {
                                nodeHandler.ConnectedNode(floorNodes[i][k]);
                            }
                        }
                    }
                }
            }

            //TODO check if a node is not connected
        }
    }

    public void ReDrawLineConnections()
    {
        foreach (var line in lineConnections)
        {
            Destroy(line);
        }
        lineConnections.Clear();
        lineConnector.lineGO = linePrefab;
        INodeHandler nodeHandler;
        foreach (var (floor, nodes) in floorNodes)
        {
            foreach (var node in nodes)
            {
                if (node.TryGetComponent<INodeHandler>(out nodeHandler))
                {
                    foreach (var connectedNode in nodeHandler.GetConnectedNodes())
                    {
                        lineConnections.Add(lineConnector.GenerateLineConnection(node.transform, connectedNode.transform));
                    }
                }
            }
        }
    }

    void MoveGooseLine(bool reset)
    {
       
        INodeHandler nodeHandler;
        int screenW = Screen.width;
        int screenH = Screen.height;

        float xVal = -0.95f * screenW;

        RectTransform gooseArmyLineRectTransform = gooseArmyLine.GetComponent<RectTransform>();
        gooseArmyLineRectTransform.SetParent(mapCanvas.transform);
        gooseArmyLineRectTransform.sizeDelta = resolution;
        if (reset)
        {
            gooseArmyLineRectTransform.transform.localPosition = new Vector3(xVal, 0, 0);
            gooseArmyCurrentFloor = 0;
            gooseArmyMoveDelay = 1;//TODO don't hardcode here
        }
        else
        {
            if (gooseArmyMoveDelay <= 0)
            {
                float distanceBetweenX = ((xVal / numbOfNodesPerFloor.Count) * 0.88f) * -1; ;
                Vector3 ogPos = gooseArmyLineRectTransform.transform.localPosition;
                gooseArmyLineRectTransform.transform.localPosition = new Vector3(ogPos.x + distanceBetweenX, 0, 0);
                xVal += distanceBetweenX;
                //switch icons of buttons behind line to a goose icon
                foreach (var node in floorNodes[gooseArmyCurrentFloor])
                {
                    if (node.TryGetComponent<INodeHandler>(out nodeHandler))
                    {
                        nodeHandler.SetGoosed(true);
                    }
                }
                gooseArmyCurrentFloor++;
            }
            else
            {
                gooseArmyMoveDelay--;
            }
            

        }    
        

    }

    void GenerateOddsForNodes()
    {
        
    }
    
    void ClearMap()
    {
        foreach (var (floor,nodeList) in floorNodes)
        {
            foreach (var node in nodeList)
            {
                Destroy(node);
            }
            nodeList.Clear();
        }

        foreach (var line in lineConnections)
        {
            Destroy(line);
        }
        lineConnections.Clear();
        nodePosList.Clear();
        


    }

}
