// File Created: 2025/10/16
// Author: Filipe Botelho
// Scriptable Object to hold environment and Unique Environment data
//
// Ver. 0.0.2: 25/10/16: Filipe Botelho
// + _BossRoom

using UnityEngine;
[CreateAssetMenu(fileName = "[BossName]_BossRoom", menuName = "Scriptable Objects/Level/Boss Room Data")]
public class BossRoomScriptableObject : ScriptableObject
{
    public GameObject bossPrefab;
    public Vector2 roomDimensions;

}
