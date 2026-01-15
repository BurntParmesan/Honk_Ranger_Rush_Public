using UnityEngine;

// File Created: 27/11/2025
// Author: Samuel Hogan
// I got fed up with being unable to see hitboxes in particular and the engine tools
// don't seem to be behaving quite as hoped.
//
// Ver. 1.1.1: 27/11/2025: Samuel Hogan
// + Created DrawHitBoxOutline() funciton
//
// Ver. 1.1.2: 15/01/2026: Samuel Hogan
// + changed version history from 0.#edit number# to #version#.#feature#.#fix#
//

public class DebugTools : MonoBehaviour
{
    public static void DrawHitBoxOutline(BoxCollider box)
    {
        float left = box.bounds.min.x;
        float right = box.bounds.max.x;

        float top = box.bounds.max.y;
        float bottom = box.bounds.min.y;

        float back = box.bounds.max.z;
        float front = box.bounds.min.z;

        // "front" box
        Debug.DrawLine(new Vector3(left, top, front), new Vector3(right, top, front));
        Debug.DrawLine(new Vector3(right, top, front), new Vector3(right, bottom, front));
        Debug.DrawLine(new Vector3(right, bottom, front), new Vector3(left, bottom, front));
        Debug.DrawLine(new Vector3(left, bottom, front), new Vector3(left, top, front));

        // "back" box
        Debug.DrawLine(new Vector3(left, top, back), new Vector3(right, top, back));
        Debug.DrawLine(new Vector3(right, top, back), new Vector3(right, bottom, back));
        Debug.DrawLine(new Vector3(right, bottom, back), new Vector3(left, bottom, back));
        Debug.DrawLine(new Vector3(left, bottom, back), new Vector3(left, top, back));

        // connections lines
        Debug.DrawLine(new Vector3(left, top, front), new Vector3(left, top, back));
        Debug.DrawLine(new Vector3(right, top, front), new Vector3(right, top, back));
        Debug.DrawLine(new Vector3(right, bottom, front), new Vector3(right, bottom, back));
        Debug.DrawLine(new Vector3(left, bottom, front), new Vector3(left, bottom, back));

    }


    //// Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
        
    //}

    //// Update is called once per frame
    //void Update()
    //{
        
    //}
}
