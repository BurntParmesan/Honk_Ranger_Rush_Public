using UnityEngine;

// File Created: 25/10/06
// Author: Filipe Botelho
// This file will Handle the logic for triggering the end of level and overworld map display
//
//TODO handle what happends to the player here (despawn,imune to dmg etc.) using gm

// Ver 0.0.4: 07/10/2025: Daniel Azevedo
// +Disabled the player instead of destroying it
// -Removed what i just did lol ^ but added comments

// Ver 0.0.5: 07/10/2025: Felix Turgeon
// + Added call to disable player controls,to prevent input events firing to non-existent player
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
        map.ShowMap();
        //Have the player despawn in gamemanager
        player.GetComponent<PlayerScript>()?.DisableControls();
        Destroy(player);
        
        //CameraControllerII camera = GameObject.Find("Camera Rig").GetComponent<CameraControllerII>();
        //camera.SetCameraMode(CameraControllerII.ECameraControllerMode.None);
        //Debug.Log("set to none");
        gm.playerInstance.ShouldRespawn = true;
    }
}
