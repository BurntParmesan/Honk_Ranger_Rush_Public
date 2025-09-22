using UnityEngine;
using UnityEngine.SceneManagement;

public class OverworldMapContainer : MonoBehaviour
{
    public GameObject overworldMap;
    public GameObject UIGameObject;
    public Camera mainCam;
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
        if (display)
        {
            mainCam.cullingMask = layerMask;
            overworldMap.GetComponent<OverworldMapHandler>().ShowMap();
            UIGameObject.SetActive(false);

        }
        else 
        {
            mainCam.cullingMask = ~layerMask;
            overworldMap.GetComponent<OverworldMapHandler>().HideMap();
            UIGameObject.SetActive(true);
        }
    }
}
