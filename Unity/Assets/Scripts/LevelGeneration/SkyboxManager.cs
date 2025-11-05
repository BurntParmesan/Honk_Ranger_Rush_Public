using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

// File Created: 25/09/2025
// Author: Michael Vogl
// Your one stop shop for all your retro skybox needs

// Ver 0.0.1: 25/09/2025: Michael
// +Wrote basic implementation of Skybox Manager and SkyboxLayer

// Ver 0.0.2: 08/10/2025: Michael
// +Added functions to scale the skybox and skybox layers based on the bounds of the level

//Ver. 0.0.3 13/10/2025: Michael Vogl
// + Changed Start() function to Initialize() so that it can be called in the correct order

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
    //The child layers of this object (clouds, etc.)
    [SerializeField] private List<SkyboxLayer> layers;

    //The scale of this skybox relative to the level size
    [SerializeField] private float skyboxScale = 1.5f;

    //The calculated size of the level
    private Bounds levelScale = default(Bounds);

    public void Initialize()
    {
        levelScale = GetWorldScale();
        UpdateSize();
    }

    public void FixedUpdate()
    {
        //Loop through each layer in teh skybox and rotate it
        foreach (SkyboxLayer layer in layers)
        {
            layer.UpdateSkybox();
        }
    }

    //Function to find the object containing the level data and get its scale
    Bounds GetWorldScale()
    {
        //Find the level data and get each renderer within it
        GameObject levelData = GameObject.FindGameObjectWithTag("Environment");

        Renderer[] renderers = levelData.GetComponentsInChildren<Renderer>();

        //Calculate the size of the level using the bounds of the meshes within it
        if (renderers.Length > 0)
        {
            Bounds bounds = renderers[0].bounds;
            for (int i = 1, ni = renderers.Length; i < ni; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            return bounds;
        }
        else
        {
            return new Bounds();
        }
    }

    //Scales this skybox based on the level size
    void UpdateSize()
    {
        if (levelScale == default(Bounds))
            return;

        this.transform.position = levelScale.center;
        this.transform.localScale = (Vector3.one * levelScale.extents.magnitude * 2.5f) * skyboxScale;
    }
}