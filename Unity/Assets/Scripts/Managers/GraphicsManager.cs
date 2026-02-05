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
            go.transform.rotation = light.transform.rotation;
            go.transform.rotation = Quaternion.Euler(new Vector3(90, go.transform.rotation.eulerAngles.y, go.transform.rotation.eulerAngles.z));
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void AddShadows()
    {
        GameObject[] gameObjects = GameObject.FindGameObjectsWithTag("Shadow");
        foreach (GameObject go in gameObjects)
        {

            go.SetActive(true);
        }
    }
    public void RemoveShadows()
    {
        GameObject[] gameObjects = GameObject.FindGameObjectsWithTag("Shadow");
        foreach (GameObject go in gameObjects)
        {
            go.SetActive(false);
        }
    }
}
