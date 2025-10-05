using UnityEngine;

public class EndLevelHandler : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager gm = GameObject.FindFirstObjectByType<GameManager>();
            //TODO handle what happends to the player here (despawn,inmune to dmg etc.) using gm
            OverworldMapHandler map = GameObject.FindFirstObjectByType<OverworldMapHandler>();
            map.ShowMap();
        }
    }
}
