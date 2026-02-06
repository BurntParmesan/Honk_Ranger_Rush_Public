// File Created: 31/01/2026
// Author: Daniel Azevedo
// This script implements a target on a spline to follow

// Ver. 0.01: 31/01/2025: Daniel Azevedo
// + Implemented moving target on spline for camera to follow
//
// Ver 0.2: 06/02/2026: Felix Turgeon
// + Removed usings for build
using UnityEngine;
using static CameraController;

public class CameraTarget : MonoBehaviour
{
    public CatmullRomPath followPath;
    public int pathStartingIndex = 0;

    private float pathFollowSpeed = 2.0f;
    private int pathCurretIndex = 0;
    private bool finishedPath = false;
    void Start()
    {
        if (!GameManager.Instance.playCameraAnimation)
            finishedPath = true;
    }

    void FixedUpdate()
    {
        if (!finishedPath)
            MoveToNextNode();
    }

    Vector3 GetNextNode()
    {
        if (pathCurretIndex >= followPath.Points.Count)
            pathCurretIndex = 0;

        return followPath.Points[pathCurretIndex];
    }

    void MoveToNextNode()
    {
        Vector3 location = transform.position;
        Vector3 targetLocation = GetNextNode();
        Vector3 dir = (targetLocation - location).normalized;

        float distance = Vector3.Distance(location, targetLocation);
        float distanceToTravel = pathFollowSpeed * Time.deltaTime;

        Vector3 displacement;

        if (distanceToTravel > distance)
        {
            while (distanceToTravel >= 0.0f)
            {
                if (distance > distanceToTravel)
                {
                    displacement = dir * distanceToTravel;
                }
                else
                {
                    displacement = dir * distance;
                }

                location += displacement;

                distanceToTravel -= distance;
                pathCurretIndex += 1;
                if (pathCurretIndex >= followPath.Points.Count)
                {
                    finishedPath = true;
                    break;
                }

                targetLocation = GetNextNode();
                dir = (targetLocation - location).normalized;
                distance = Vector3.Distance(location, targetLocation);
            }
        }
        else
        {
            displacement = dir * distanceToTravel;
            location += displacement;
        }

        transform.position = location;
    }
}
