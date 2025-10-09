using UnityEngine;

// File Created: 25/10/06
// Author: Filipe Botelho
// This file will Handle the logic for triggering the end of level and overworld map display
//
//TODO handle what happends to the player here (despawn,imune to dmg etc.) using gm

// Ver 0.0.2: 07/10/2025: Daniel Azevedo
// +Disabled the player instead of destroying it
// -Removed what i just did lol ^ but added comments

// Ver 0.0.3: 07/10/2025: Filipe Botelho
// + added a check if the node was a boss level to load a new map

public class EndLevelHandler : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
       
    }

    public void TriggerEndLevel()
    {
        GameManager gm = GameObject.FindFirstObjectByType<GameManager>();
        //TODO handle what happends to the player here (despawn,inmune to dmg etc.) using gm
        OverworldMapHandler map = GameObject.FindFirstObjectByType<OverworldMapHandler>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        //Have the player despawn in gamemanager
        Destroy(player);
        if (map.currentNodeType != ENodeType.Boss)
        {
            map.ShowMap();
            gm.playerInstance.ShouldRespawn = true;
        }
        else 
        {
            //load new map when boss is defeated
            gm.LoadScene(gm.sceneGame, true);
        }
        
        
        
        //CameraControllerII camera = GameObject.Find("Camera Rig").GetComponent<CameraControllerII>();
        //camera.SetCameraMode(CameraControllerII.ECameraControllerMode.None);
        //Debug.Log("set to none");
        
    }
}
