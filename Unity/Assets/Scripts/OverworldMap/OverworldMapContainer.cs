using UnityEngine;
using UnityEngine.SceneManagement;

public class OverworldMapContainer : MonoBehaviour
{
    public GameObject overworldMap;
    public GameObject testMap;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        //DontDestroyOnLoad(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisplayOverworldMap(bool display)
    {

        //Camera cam = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
        //overworldMap.GetComponent<Canvas>().worldCamera= cam;
        //overworldMap.SetActive(display);
        //overworldMap.GetComponent<OverworldMapHandler>().ReDrawLineConnections();

        if (display)
        {
            overworldMap.GetComponent<OverworldMapHandler>().ShowMap();
        }
        else
        {
            overworldMap.GetComponent<OverworldMapHandler>().HideMap();
        }

    }

    public void DisplayTestLevel(bool display)
    {
        if (display)
        {
            testMap.SetActive(true);
        }
        else
        {
            testMap.SetActive(false);
        }
    }
}
