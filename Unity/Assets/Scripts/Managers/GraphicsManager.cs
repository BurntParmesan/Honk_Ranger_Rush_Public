using UnityEditor.Rendering.Universal;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GraphicsManager : MonoBehaviour
{
    public GameObject light;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (light == null)
            light = GameObject.FindGameObjectWithTag("Main Light");

        if (light == null)
        {
            Debug.LogWarning("WEE WOO THIS BAD no light");
            return;
        }

        //Shadow calculation
        GameObject[] gameObjects = GameObject.FindGameObjectsWithTag("Shadow");
        foreach (GameObject go in gameObjects)
        {
            if (go.transform.childCount < 1)
                continue;

            GameObject decal = go.transform.GetChild(0).gameObject;

            decal.transform.rotation = light.transform.rotation;
            decal.transform.rotation = Quaternion.Euler(new Vector3(90, decal.transform.rotation.eulerAngles.y, decal.transform.rotation.eulerAngles.z));
            DecalProjector decalProjector = decal.GetComponent<DecalProjector>();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
