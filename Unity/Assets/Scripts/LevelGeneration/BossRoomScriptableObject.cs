using UnityEngine;
[CreateAssetMenu(fileName = "[BossName]_BossRoom", menuName = "Scriptable Objects/Level/Boss Room Data")]
public class BossRoomScriptableObject : ScriptableObject
{
    public GameObject bossPrefab;
    public Vector2 roomDimensions;

}
