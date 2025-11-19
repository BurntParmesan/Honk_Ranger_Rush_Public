// File Created: 18/11/2025
// Author: Patrick McLaren
// This script can be attached as a component to make any 2D object a billboard, i.e. it looks at the camera all the time.

// Ver 0.0.1: 118/11/2025: Patrick McLaren
// + Added billboard functionality

using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        if (!cam)
        {
            cam = Camera.current;
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(cam.transform.position);
    }
}
