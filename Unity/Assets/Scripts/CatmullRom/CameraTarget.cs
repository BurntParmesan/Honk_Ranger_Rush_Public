using UnityEngine;
using static CameraController;
using static UnityEditor.SceneView;

public class CameraTarget : MonoBehaviour
{
    public CatmullRomPath followPath;
    public int pathStartingIndex = 0;

    private float pathFollowSpeed = 2.0f;
    private int pathCurretIndex = 0;
    private bool finishedPath = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!GameManager.Instance.playCameraAnimation)
            finishedPath = true;
    }

    // Update is called once per frame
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
