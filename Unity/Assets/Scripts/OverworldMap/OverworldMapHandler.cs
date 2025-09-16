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

    //force max number of nodes per floor
    int maxNumbOfNodesOnFloor = 5;
    List<Vector3> nodePosList = new List<Vector3>();
    List<GameObject> randomButtonPrefabs = new List<GameObject>();
    Dictionary<int, List<GameObject>> floorNodes = new Dictionary<int, List<GameObject>>();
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
        //force max number of nodes per floor
        for(int i=0;i< numbOfNodesPerFloor.Count; i++)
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
        float distanceBetweenX = 2.5f;
        float xVal = -5.5f;
        System.Random rand = new System.Random();

        foreach (int nmbOfNodes in numbOfNodesPerFloor)
        {
            if (nmbOfNodes==-1)
            {
                pos = new Vector3(xVal,0, 0);
                nodePosList.Add(pos);
            }
            for (int i = 0; i < nmbOfNodes; i++)
            {
                pos = new Vector3(xVal, (i * 2) - rand.Next(2, 4), 0);
                nodePosList.Add(pos);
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
        //TODO move goosearmy line
        //TODO switch icons of buttons behind line to a goose icon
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
        button.transform.parent = mapCanvas.transform;
        rectTransform = button.gameObject.GetComponent<RectTransform>();
        rectTransform.SetParent(mapCanvas.transform);
        rectTransform.transform.position = pos;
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
        lineConnector.lineGO = linePrefab;
        INodeHandler nodeHandler;

        //TODO improve logic, put in functions...
        //floor0->1
        lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[0][0].transform, floorNodes[1][0].transform));//always connected the buttom nodes
        if (floorNodes[0][0].TryGetComponent<INodeHandler>(out nodeHandler))
        {
            nodeHandler.ConnectedNode(floorNodes[1][0]);
        }

        lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[0][floorNodes[0].Count - 1].transform, floorNodes[1][floorNodes[1].Count - 1].transform));//always connected the top nodes
        if (floorNodes[0][floorNodes[0].Count - 1].TryGetComponent<INodeHandler>(out nodeHandler))
        {
            nodeHandler.ConnectedNode(floorNodes[1][floorNodes[1].Count - 1]);
        }

        for (int i = 0; i < floorNodes[0].Count; i++)
        {
            System.Random rnd = new System.Random();
            int numbOfConnectedNodes = rnd.Next(1, 3);
            for (int j=0; j< numbOfConnectedNodes; j++)
            {
                if (floorNodes[1].Count > (j + i))
                {
                    lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[0][i].transform, floorNodes[1][i + j].transform));
                    if (floorNodes[0][i].TryGetComponent<INodeHandler>(out nodeHandler))
                    {
                        nodeHandler.ConnectedNode(floorNodes[1][i + j]);
                    }
                } 
            }
               
        }
        //floor1->2
        lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[1][0].transform, floorNodes[2][0].transform));//always connected the buttom nodes
        if (floorNodes[1][0].TryGetComponent<INodeHandler>(out nodeHandler))
        {
            nodeHandler.ConnectedNode(floorNodes[2][0]);
        }
        lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[1][floorNodes[1].Count - 1].transform, floorNodes[2][floorNodes[2].Count - 1].transform));//always connected the top nodes
        if (floorNodes[1][floorNodes[1].Count - 1].TryGetComponent<INodeHandler>(out nodeHandler))
        {
            nodeHandler.ConnectedNode(floorNodes[2][floorNodes[2].Count - 1]);
        }
        for (int i = 0; i < floorNodes[1].Count; i++)
        {
            System.Random rnd = new System.Random();
            int numbOfConnectedNodes = rnd.Next(1, 3);
            for (int j = 0; j < numbOfConnectedNodes; j++)
            {
                if (floorNodes[2].Count > (j + i))
                {
                    lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[1][i].transform, floorNodes[2][i + j].transform));
                    if (floorNodes[1][i].TryGetComponent<INodeHandler>(out nodeHandler))
                    {
                        nodeHandler.ConnectedNode(floorNodes[2][i + j]);
                    }
                }
            }

        }
        //floor2->3
        lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[2][0].transform, floorNodes[3][0].transform));//always connected the buttom nodes
        if (floorNodes[2][0].TryGetComponent<INodeHandler>(out nodeHandler))
        {
            nodeHandler.ConnectedNode(floorNodes[3][0]);
        }
        lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[2][floorNodes[2].Count - 1].transform, floorNodes[3][floorNodes[3].Count - 1].transform));//always connected the top nodes
        if (floorNodes[2][floorNodes[2].Count - 1].TryGetComponent<INodeHandler>(out nodeHandler))
        {
            nodeHandler.ConnectedNode(floorNodes[3][floorNodes[3].Count - 1]);
        }
        for (int i = 0; i < floorNodes[2].Count; i++)
        {
            System.Random rnd = new System.Random();
            int numbOfConnectedNodes = rnd.Next(1, 3);
            for (int j = 0; j < numbOfConnectedNodes; j++)
            {
                if (floorNodes[3].Count > (j + i))
                {
                    lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[2][i].transform, floorNodes[3][i + j].transform));
                    if (floorNodes[2][i].TryGetComponent<INodeHandler>(out nodeHandler))
                    {
                        nodeHandler.ConnectedNode(floorNodes[3][i + j]);
                    }
                }
            }

        }
        //floor3->4
        for (int i = 0; i < floorNodes[3].Count; i++)
        {
            lineConnections.Add(lineConnector.GenerateLineConnection(floorNodes[3][i].transform, floorNodes[4][0].transform));
            if (floorNodes[3][i].TryGetComponent<INodeHandler>(out nodeHandler))
            {
                nodeHandler.ConnectedNode(floorNodes[4][0]);
            }
        }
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
