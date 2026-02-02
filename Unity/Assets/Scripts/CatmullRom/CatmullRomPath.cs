// File Created: 26/01/2026
// Author: Daniel Azevedo
// This script implements the CatmullRomPath learned in Brad's algorythm's class

// Ver. 0.01: 25/09/2025: Daniel Azevedo
// + Implementing safety feature for splines that don't loop
using System.Collections.Generic;
using UnityEngine;

public class CatmullRomPath : MonoBehaviour
{
    private CatmullRomSpline spline;
    private List<Vector3> pathPoints = new List<Vector3>();

    public List<Vector3> Points { get { return pathPoints; } }

    void Awake()
    {
        spline = GetComponent<CatmullRomSpline>();
        RebuildPath();
    }

    public void RebuildPath()
    {
        if (spline == null)
            spline = GetComponent<CatmullRomSpline>();

        const int detail = 16;

        pathPoints.Clear();

        for (int i = 0; i < spline.PointCount; i++)
        {
            if (i == 0 && !spline.doesLoop || 
                i == spline.PointCount - 1 && !spline.doesLoop || 
                i == spline.PointCount - 2 && !spline.doesLoop)
                continue; 

            CatmullRomSegment segment = spline.GetSegment(i);

            for (float t = segment.T1; t < segment.T2; t += (segment.T2 - segment.T1) / detail)
            {
                Vector3 point = segment.GetPoint(t, false);
                if (pathPoints.Count == 0 || pathPoints[pathPoints.Count - 1] != point)
                {
                    pathPoints.Add(point);
                }
            }
        }
    }
}
