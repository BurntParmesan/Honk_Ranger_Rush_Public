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
    public GameObject generateMapButtonPrefab;

    List<GameObject> randomButtonPrefabs = new List<GameObject>();
    List<GameObject> allNodes = new List<GameObject>();
    List<GameObject> floor1 = new List<GameObject>();
    //Dictionary<GameObject,bool> availableNodes = new Dictionary<GameObject,bool>();
    List<GameObject> floor2 = new List<GameObject>();
    List<GameObject> floor3 = new List<GameObject>();
    List<GameObject> floor4 = new List<GameObject>();
    List<GameObject> boss = new List<GameObject>();
    List<GameObject> lineConnections = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        mapCanvas = gameObject.GetComponent<Canvas>();
        randomButtonPrefabs.Add(combatButtonPrefab);
        randomButtonPrefabs.Add(eliteButtonPrefab);
        randomButtonPrefabs.Add(chestButtonPrefab);
        randomButtonPrefabs.Add(shopButtonPrefab);
        ResetMap();

        

    }

    private void OnCombatClick(GameObject node)
    {

        //disable effect on all buttons
        foreach (GameObject nodeToDisable in allNodes)
        {
            IPulse pulse;
            if (nodeToDisable.TryGetComponent<IPulse>(out pulse))
            {
                pulse.StopPulseEffect();
            }
            nodeToDisable.GetComponent<Button>().enabled = false;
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
       
    }
    void ResetMap()
    {
        ClearMap();
        GenerateMapNodes();
        GenerateLineConnecters();
    }
    void GenerateMapNodes()
    {
        
        RectTransform rectTransform;
        //TODO make a function for all this logic
        for (int i = 0; i < 3; i++)
        {
            GameObject button = new GameObject();
            button = (GameObject)Instantiate(combatButtonPrefab);
            rectTransform = button.gameObject.GetComponent<RectTransform>();
            rectTransform.SetParent(mapCanvas.transform);
            rectTransform.transform.position = new Vector3(-5.5f, (i * 4) - 4, 0);//TODO find better solution in the future instead of hardcoded numbers
            button.GetComponent<Button>().onClick.AddListener(()=>OnCombatClick(button));
            button.GetComponent<IPulse>()?.StartPulseEffect();
            floor1.Add(button);
            allNodes.Add(button);
        }

        for (int i = 0; i < 4; i++)
        {
            GameObject button = new GameObject();
            System.Random rnd = new System.Random();
            button = (GameObject)Instantiate(randomButtonPrefabs[rnd.Next(randomButtonPrefabs.Count)]);
            rectTransform = button.gameObject.GetComponent<RectTransform>();
            rectTransform.SetParent(mapCanvas.transform);
            rectTransform.transform.position = new Vector3(-2.5f, (i * 2) - rnd.Next(2, 4), 0);//TODO find better solution in the future instead of hardcoded numbers
            button.GetComponent<Button>().onClick.AddListener(() => OnCombatClick(button));
            button.GetComponent<Button>().enabled = false;
            floor2.Add(button);
            allNodes.Add(button);
        }

        for (int i = 0; i < 4; i++)
        {
            GameObject button = new GameObject();
            System.Random rnd = new System.Random();
            button = (GameObject)Instantiate(randomButtonPrefabs[rnd.Next(randomButtonPrefabs.Count)]);
            rectTransform = button.gameObject.GetComponent<RectTransform>();
            rectTransform.SetParent(mapCanvas.transform);
            rectTransform.transform.position = new Vector3(0, (i * 2) - rnd.Next(2, 4), 0);//TODO find better solution in the future instead of hardcoded numbers
            button.GetComponent<Button>().onClick.AddListener(() => OnCombatClick(button));
            button.GetComponent<Button>().enabled = false;
            floor3.Add(button);
            allNodes.Add(button);
        }

        for (int i = 0; i < 4; i++)
        {
            GameObject button = new GameObject();
            System.Random rnd = new System.Random();
            button = (GameObject)Instantiate(randomButtonPrefabs[rnd.Next(randomButtonPrefabs.Count)]);
            rectTransform = button.gameObject.GetComponent<RectTransform>();
            rectTransform.SetParent(mapCanvas.transform);
            rectTransform.transform.position = new Vector3(2.5f, (i * 2) - rnd.Next(2,4), 0);//TODO find better solution in the future instead of hardcoded numbers
            button.GetComponent<Button>().onClick.AddListener(() => OnCombatClick(button));
            button.GetComponent<Button>().enabled = false;
            floor4.Add(button);
            allNodes.Add(button);
        }
        {
            GameObject button = new GameObject();
            button = (GameObject)Instantiate(bossButtonPrefab);
            rectTransform = button.gameObject.GetComponent<RectTransform>();
            rectTransform.SetParent(mapCanvas.transform);
            rectTransform.transform.position = new Vector3(5.5f, 0, 0);//TODO find better solution in the future instead of hardcoded numbers
            button.GetComponent<Button>().onClick.AddListener(() => OnCombatClick(button));
            button.GetComponent<Button>().enabled = false;
            boss.Add(button);
            allNodes.Add(button);
        }
        {
            //TODO for testing ***REMOVE***
            GameObject button = new GameObject();
            button = (GameObject)Instantiate(generateMapButtonPrefab);
            rectTransform = button.gameObject.GetComponent<RectTransform>();
            rectTransform.SetParent(mapCanvas.transform);
            rectTransform.transform.position = new Vector3(-5.5f, 6, 0);//TODO find better solution in the future instead of hardcoded numbers
            button.GetComponent<Button>().onClick.AddListener(ResetMap);
            boss.Add(button);
            //***Remove***
        }
    }

    void GenerateLineConnecters()
    {
        lineConnector.lineGO = linePrefab;
        INodeHandler nodeHandler;

        //TODO improve logic, put in functions...
        //floor1->2
        lineConnections.Add(lineConnector.GenerateLineConnection(floor1[0].transform, floor2[0].transform));//always connected the buttom nodes
        
        if (floor1[0].TryGetComponent<INodeHandler>(out nodeHandler))
        {
            nodeHandler.ConnectedNode(floor2[0]);
        }
        lineConnections.Add(lineConnector.GenerateLineConnection(floor1[floor1.Count - 1].transform, floor2[floor2.Count - 1].transform));//always connected the top nodes
        if (floor1[floor1.Count - 1].TryGetComponent<INodeHandler>(out nodeHandler))
        {
            nodeHandler.ConnectedNode(floor2[floor2.Count - 1]);
        }

        for (int i = 0; i < floor1.Count;i++)
        {
            System.Random rnd = new System.Random();
            int numbOfConnectedNodes = rnd.Next(1, 3);
            for (int j=0; j< numbOfConnectedNodes; j++)
            {
                if(floor2.Count>(j+i))
                { 
                    lineConnections.Add(lineConnector.GenerateLineConnection(floor1[i].transform, floor2[i + j].transform));
                    if (floor1[i].TryGetComponent<INodeHandler>(out nodeHandler))
                    {
                        nodeHandler.ConnectedNode(floor2[i + j]);
                    }
                } 
            }
               
        }
        //floor2->3
        lineConnections.Add(lineConnector.GenerateLineConnection(floor2[0].transform, floor3[0].transform));//always connected the buttom nodes
        if (floor2[0].TryGetComponent<INodeHandler>(out nodeHandler))
        {
            nodeHandler.ConnectedNode(floor3[0]);
        }
        lineConnections.Add(lineConnector.GenerateLineConnection(floor2[floor2.Count - 1].transform, floor3[floor3.Count - 1].transform));//always connected the top nodes
        if (floor2[floor2.Count - 1].TryGetComponent<INodeHandler>(out nodeHandler))
        {
            nodeHandler.ConnectedNode(floor3[floor3.Count - 1]);
        }
        for (int i = 0; i < floor2.Count; i++)
        {
            System.Random rnd = new System.Random();
            int numbOfConnectedNodes = rnd.Next(1, 3);
            for (int j = 0; j < numbOfConnectedNodes; j++)
            {
                if (floor3.Count > (j + i))
                {
                    lineConnections.Add(lineConnector.GenerateLineConnection(floor2[i].transform, floor3[i + j].transform));
                    if (floor2[i].TryGetComponent<INodeHandler>(out nodeHandler))
                    {
                        nodeHandler.ConnectedNode(floor3[i + j]);
                    }
                }
            }

        }
        //floor3->4
        lineConnections.Add(lineConnector.GenerateLineConnection(floor3[0].transform, floor4[0].transform));//always connected the buttom nodes
        if (floor3[0].TryGetComponent<INodeHandler>(out nodeHandler))
        {
            nodeHandler.ConnectedNode(floor4[0]);
        }
        lineConnections.Add(lineConnector.GenerateLineConnection(floor3[floor3.Count - 1].transform, floor4[floor4.Count - 1].transform));//always connected the top nodes
        if (floor3[floor3.Count - 1].TryGetComponent<INodeHandler>(out nodeHandler))
        {
            nodeHandler.ConnectedNode(floor4[floor4.Count - 1]);
        }
        for (int i = 0; i < floor3.Count; i++)
        {
            System.Random rnd = new System.Random();
            int numbOfConnectedNodes = rnd.Next(1, 3);
            for (int j = 0; j < numbOfConnectedNodes; j++)
            {
                if (floor4.Count > (j + i))
                {
                    lineConnections.Add(lineConnector.GenerateLineConnection(floor3[i].transform, floor4[i + j].transform));
                    if (floor3[i].TryGetComponent<INodeHandler>(out nodeHandler))
                    {
                        nodeHandler.ConnectedNode(floor4[i + j]);
                    }
                }
            }

        }
        //floor4->boss
        for (int i = 0; i < floor4.Count; i++)
        {
            lineConnections.Add(lineConnector.GenerateLineConnection(floor4[i].transform, boss[0].transform));
            if (floor4[i].TryGetComponent<INodeHandler>(out nodeHandler))
            {
                nodeHandler.ConnectedNode(boss[0]);
            }
        }
    }
    void ClearMap()
    {
        foreach (var node in floor1)
        {
            Destroy(node);
        }
        floor1.Clear();
        foreach (var node in floor2)
        {
            Destroy(node);
        }
        floor2.Clear();
        foreach (var node in floor3)
        {
            Destroy(node);
        }
        floor3.Clear();
        foreach (var node in floor4)
        {
            Destroy(node);
        }
        floor4.Clear();
        foreach (var node in boss)
        {
            Destroy(node);
        }
        boss.Clear();

        foreach (var line in lineConnections)
        {
            Destroy(line);
        }
        lineConnections.Clear();

        foreach(var node in allNodes)
        { 
            Destroy(node); 
        }
        allNodes.Clear();
    }

}
