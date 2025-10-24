using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static TreeEditor.TreeEditorHelper;
[System.Serializable]
public struct STerrainData
{
    [SerializeField] public List<ENodeType> nodeTypeList;
    [SerializeField] public EBiome biome;
    [SerializeField] public GameObject terrainPrefab;
    [SerializeField] public TerrainScriptableObject terrainScriptableObject;
}
public class TerrainGenerator : MonoBehaviour
{

    [SerializeField] List<STerrainData> terrainDataList = new List<STerrainData>();
    Dictionary<ENodeType, Terrain> terrainDictionary = new Dictionary<ENodeType, Terrain>();
    ENodeType currentLevelType;

    public void Init(EBiome biome, ENodeType nodeType, bool loadTerrain=true)
    {
        TerrainScriptableObject data = SelectTerrainScriptableObject(biome, nodeType);
        if (data == null)
        {
            Debug.Log("TerrainGenerator: did not find TerrainScriptableObject");
            return;
        }
        foreach (var terrainType in terrainDataList)
        {
            Terrain terrainToInsert;
            if (!terrainType.terrainPrefab.TryGetComponent<Terrain>(out terrainToInsert))
            {
                Debug.Log("TerrainGenerator: terrainDataList did not contain valid terrain gameobject");
                return;
            }
            foreach (var node in terrainType.nodeTypeList)
            {
                terrainDictionary.Add(node, terrainToInsert);
            }
        }
        currentLevelType = nodeType;

        if (loadTerrain)
            LoadTerrain();
    }

    TerrainScriptableObject SelectTerrainScriptableObject(EBiome biome, ENodeType nodeType)
    {
        foreach (var data in terrainDataList)
        {
            if (data.biome == biome && data.nodeTypeList.Contains(nodeType))
            {
                return data.terrainScriptableObject;
            }
        }
        return null;
    }

    public void LoadTerrain()
    {
        Vector3 terrainSize = terrainDictionary[currentLevelType].terrainData.size;
        Vector3 terrainPOS = new Vector3(-terrainSize.x / 2, -1.42f, -terrainSize.z / 2);
        Instantiate(terrainDictionary[currentLevelType], terrainPOS, Quaternion.identity);
    }

}
