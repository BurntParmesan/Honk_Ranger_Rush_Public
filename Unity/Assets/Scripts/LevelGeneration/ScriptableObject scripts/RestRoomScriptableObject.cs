using UnityEngine;
[CreateAssetMenu(fileName = "[BiomeName]_RestRoom", menuName = "Scriptable Objects/Level/Rest Room Data")]
public class RestRoomScriptableObject : ScriptableObject
{
    public GameObject bossPrefab;
    public Vector2 roomDimensions;

}
