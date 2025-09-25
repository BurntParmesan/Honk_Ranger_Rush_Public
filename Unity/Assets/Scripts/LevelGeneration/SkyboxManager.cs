using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

// File Created: 25/09/2025
// Author: Michael Vogl
// Your one stop shop for all your retro skybox needs

// Ver 0.0.1: 25/09/2025: Michael
// +Wrote basic implementation of Skybox Manager and SkyboxLayer


//A struct containing data for a single skybox layer
[System.Serializable]
public class SkyboxLayer
{
    [SerializeField] public GameObject layerObject;
    [SerializeField] public float rotationSpeed;

    //Updates this skybox layer
    public void UpdateSkybox()
    {
        if (!layerObject || rotationSpeed == 0) return;

        layerObject.transform.Rotate(Vector3.up, rotationSpeed * Time.fixedDeltaTime);
    }

}

public class SkyboxManager : MonoBehaviour
{
    [SerializeField] public List<SkyboxLayer> layers;

    public void FixedUpdate()
    {
        foreach (SkyboxLayer layer in layers)
        {
            layer.UpdateSkybox();
        }
    }
}

/*
#if UNITY_EDITOR
[CustomEditor(typeof(SkyboxManager))]
public class SkyboxManagerInspector : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
    }
}
#endif
*/