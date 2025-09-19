using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndLevelHandler : MonoBehaviour
{
    GameObject map;
    GameObject playerContainer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //mapScene = SceneManager.GetSceneByName("OverworldMap");
        map = GameObject.FindWithTag("OverworldMap");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //ver1
            //GameObject mapScene = GameObject.FindWithTag("OverworldMap");
            //if (mapScene)
            //{
            //    OverworldMapContainer contain = mapScene.GetComponent<OverworldMapContainer>();
            //    contain.DisplayOverworldMap(true);
            //    SceneManager.SetActiveScene(contain.mapScene);
            //}
            //else
            //{
            //    SceneManager.LoadScene("OverworldMap", LoadSceneMode.Single);
            //}
            //
            //other.transform.localPosition = new Vector3(17.8100395f, 0, -3.29893994f);
            GameObject manager = GameObject.FindWithTag("GameController");
            other.transform.localPosition = manager.GetComponent<GameManager>().playerRespawnLocation;
            other.transform.SetParent(map.GetComponent<OverworldMapContainer>().testMap.transform);
           
            map.GetComponent<OverworldMapContainer>().DisplayOverworldMap(true);
            
            map.GetComponent<OverworldMapContainer>().DisplayTestLevel(false);
        }
    }
}
