using UnityEngine;

// File Created: 25/10/06
// Author: Filipe Botelho
// This file will Handle the logic for triggering the end of level and overworld map display
//
//TODO handle what happends to the player here (despawn,imune to dmg etc.) using gm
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
        Destroy(player);
        gm.PlayerList[0].ShouldRespawn = true;
    }
}
