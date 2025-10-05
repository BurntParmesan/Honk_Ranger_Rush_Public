using UnityEngine;
// File Created: 25/10/05
// Author: Filipe Botelho
// This file can be added to any gameobject that needs to be DontDestroyOnLoad
// HOWTO: Drag and drop file in the component list
public class DontDestroyComponent : MonoBehaviour
{
    [HideInInspector]
    public string objectID;
    private void Awake()
    {
        objectID = name + transform.position.ToString() + transform.eulerAngles.ToString();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var obj in Object.FindObjectsByType<DontDestroyComponent>(FindObjectsSortMode.InstanceID))
        {
            if (obj != this)
            {
                if (obj.objectID == objectID)
                {
                    Destroy(gameObject);
                }
            }
        }

        DontDestroyOnLoad(gameObject);
        
    }

}
//Referenced videos/files
//https://www.youtube.com/watch?v=HXaFLm3gQws
