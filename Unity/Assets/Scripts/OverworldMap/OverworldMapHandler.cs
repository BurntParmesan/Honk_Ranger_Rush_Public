using MapButtonInterface;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem.HID;
using UnityEngine.UI;
using UnityEngine.XR;
using static UnityEditor.MaterialProperty;
using static UnityEngine.Rendering.HighDefinition.CameraSettings;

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
    public GameObject generateMapButtonPrefab;//TODO for testing ***REMOVE***
    public List<int> numbOfNodesPerFloor = new List<int>();
    public Image gooseArmyLine;
    int gooseArmyCurrentFloor = 0;
    //force max number of nodes per floor
    int maxNumbOfNodesOnFloor = 5;
    List<Vector3> nodePosList = new List<Vector3>();
    List<GameObject> randomButtonPrefabs = new List<GameObject>();
    Dictionary<int, List<GameObject>> floorNodes = new Dictionary<int, List<GameObject>>();
    Dictionary<int, Dictionary<GameObject,float>> oddsOfNodeSpawn = new Dictionary<int, Dictionary<GameObject, float>>();
    List<GameObject> lineConnections = new List<GameObject>();

    List<GameObject> regenerateMap = new List<GameObject>();//TODO for testing ***REMOVE***

    Vector2 resolution;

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
            else if (nmbOfNodes==1)
            {
                //first node
                pos = new Vector3(xVal, 0, 0);
                nodePosList.Add(pos);
            }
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
    private void OnClickMapHandler(GameObject node)
    {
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

        //start effect on connected nods without disabled icon
        //TODO check if disabled icon
        {
            INodeHandler nodeHandler;
            if (node.TryGetComponent<INodeHandler>(out nodeHandler))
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
        //move goosearmy line
        {
            MoveGooseLine(false);
        }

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
                    button.GetComponent<IPulse>()?.StartPulseEffect();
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
            button = (GameObject)Instantiate(generateMapButtonPrefab);
            rectTransform = button.gameObject.GetComponent<RectTransform>();
            rectTransform.SetParent(mapCanvas.transform);
            rectTransform.transform.position = new Vector3(-5.5f, 6, 0);//TODO find better solution in the future instead of hardcoded numbers
            button.GetComponent<Button>().onClick.AddListener(ResetMap);
            regenerateMap.Add(button);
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
            //attach all floor 1 nodes to start node
            foreach (var node in floorNodes[1])
            {
                lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[0][0].transform, node.transform));
                nodeHandler.ConnectedNode(node);
                if (node.TryGetComponent<INodeHandler>(out nodeHandler))
                {
                    nodeHandler.ConnectedNode(floorNodes[0][0]);
                }
            }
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
        }
        else
        {
            float distanceBetweenX = ((xVal / numbOfNodesPerFloor.Count)*0.88f) * -1; ;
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
