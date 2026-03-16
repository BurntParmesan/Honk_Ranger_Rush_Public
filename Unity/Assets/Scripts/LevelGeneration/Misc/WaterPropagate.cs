using UnityEngine;

public class WaterPropagate : MonoBehaviour
{
    [SerializeField] GameObject waterPlane;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float height = transform.position.y;
        transform.position = Terrain.activeTerrain.transform.position;
        Vector3 terrainDimensions = Terrain.activeTerrain.terrainData.size;
        for (int x = 0; x < terrainDimensions.x; x+=20)
        {
            for (int z = 0; z < terrainDimensions.z; z += 20)
            {
                Instantiate(waterPlane,new Vector3(x+ transform.position.x, height, z+ transform.position.z),Quaternion.identity,this.transform);
            }
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
