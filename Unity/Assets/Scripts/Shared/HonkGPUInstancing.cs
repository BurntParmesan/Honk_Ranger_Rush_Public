
using System.Collections.Generic;
using UnityEngine;
using Matrix4x4 = UnityEngine.Matrix4x4;

public class HonkGPUInstancing : MonoBehaviour
{

    public List<GameObject> objectToRenderList { get; set; }
    [SerializeField] bool diableRender;
    Mesh mesh { get; set; }
    Material material { get; set; }

    MeshFilter meshFilter { get; set; }

    List<List<Matrix4x4>> theMatrix = new List<List<Matrix4x4>>();
    //Matrix4x4[] matrices;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //objectToRenderList.Clear();
        //theMatrix.Clear();
    }

    // Update is called once per frame
    void Update()
    {
        if(!diableRender)
            RenderMeshOnGPU();
    }

    void RenderMeshOnGPU()
    {
        if (objectToRenderList == null || objectToRenderList.Count <= 0)
            return;
        


        
        
        if (theMatrix.Count<=0)
        {
            mesh = objectToRenderList[0].GetComponent<MeshFilter>().sharedMesh;
            material = objectToRenderList[0].GetComponent<MeshRenderer>().sharedMaterial;
            int batch = 0;
            List<Matrix4x4> matricesList = new List<Matrix4x4>();

            theMatrix.Add(matricesList);
            foreach (var objToRenderL in objectToRenderList)
            {
                if (objToRenderL == null)
                {
                    continue;
                }

                //foreach (var objToRender in objToRenderL)
                {
                    //Vector3 POS = Terrain.activeTerrain.transform.TransformPoint(objToRenderL.transform.position);
                    //if(Vector2.Discantce(new Vector2(player.position.x, player.position.z), new Vector2(objToRender.x,objToRender.z)) < renderRange)  //use if we don't wann to render at all times based on distance
                    theMatrix[batch].Add(Matrix4x4.TRS(objToRenderL.transform.position, objToRenderL.transform.rotation, objToRenderL.transform.lossyScale));
                    //Instantiate(objToRenderL);
                    if (theMatrix[batch].Count > 1000)
                    {
                        batch++;
                        List<Matrix4x4> newMatrixList = new List<Matrix4x4>();
                        theMatrix.Add(newMatrixList);
                    }
                }
            }
        }
        

        for (int i = 0; i < theMatrix.Count; i++)
        {
            Graphics.DrawMeshInstanced(mesh, 0, material, theMatrix[i]);
        }

    }
}
//ref GPU instancing guide: https://youtu.be/AAOcAF7DDBY?list=LL
