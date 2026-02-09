// File Created: 06/02/2026
// Author: Daniel Azevedo
// This script enacts the changes to graphics settings specified in the setting sharedMisc file

// Ver 0.0.2: 06/02/2026: Daniel Azevedo
// +Added shadow settings 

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

        InitializeShadows();
    }


    public void InitializeShadows()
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


        switch (GameManager.Instance.gameSettings.LightShadows)
        {
            case LightShadows.None:
                ToggleShadows(false);
                break;
            case LightShadows.Hard:
                ToggleShadows(true);
                break;
            case LightShadows.Soft:
                ToggleShadows(true);
                break;
        }
    }

    public void ToggleShadows(bool isActive)
    {
        GameObject[] gameObjects = GameObject.FindGameObjectsWithTag("Shadow");
        foreach (GameObject go in gameObjects)
        {
            go.SetActive(isActive);
        }
    }

}
