using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndLevelHandler : MonoBehaviour
{
    GameObject map;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
            GameObject manager = GameObject.FindWithTag("GameController");
            other.transform.localPosition = manager.GetComponent<GameManager>().playerRespawnLocation;
            map.GetComponent<OverworldMapContainer>().DisplayOverworldMap(true);
        }
    }
}
