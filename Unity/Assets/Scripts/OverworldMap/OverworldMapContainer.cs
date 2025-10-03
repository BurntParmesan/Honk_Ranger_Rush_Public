using UnityEngine;
using UnityEngine.InputSystem;

public class OverworldMapContainer : MonoBehaviour
{
    public GameObject overworldMap;
    public GameObject UIGameObject;
    public Camera mapCam;
    public int mapLayer;
    
    int layerMask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        layerMask = 1 << mapLayer;
        DontDestroyOnLoad(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisplayOverworldMap(bool display)
    {
        //ver1
        //Camera cam = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
        //overworldMap.GetComponent<Canvas>().worldCamera= cam;
        //overworldMap.SetActive(display);
        //overworldMap.GetComponent<OverworldMapHandler>().ReDrawLineConnections();
        //ver2
        //if (display)
        //{
        //    overworldMap.GetComponent<OverworldMapHandler>().ShowMap();
        //}
        //else
        //{
        //    overworldMap.GetComponent<OverworldMapHandler>().HideMap();
        //}

        //ver3
        //if (display)
        //{
        //    mapCam.GetComponent<PlayerInput>().DeactivateInput();
        //    mapCam.transform.position = new Vector3(0, 0.5f, -10);
        //    mapCam.cullingMask = layerMask;
        //    overworldMap.GetComponent<OverworldMapHandler>().ShowMap();
        //    UIGameObject.SetActive(false);
        //    GameManager myManager = GameObject.FindFirstObjectByType<GameManager>();
        //    myManager.PlayerList[0].playerScript.GetComponent<GameObject>().SetActive(false);
        //}
        //else 
        //{
        //    mapCam.cullingMask = ~layerMask;
        //    mapCam.GetComponent<PlayerInput>().ActivateInput();
        //    overworldMap.GetComponent<OverworldMapHandler>().HideMap();
        //    UIGameObject.SetActive(true);
        //    GameManager myManager = GameObject.FindFirstObjectByType<GameManager>();
        //    myManager.PlayerList[0].playerScript.GetComponent<GameObject>().SetActive(true);
        //}
    }
}
