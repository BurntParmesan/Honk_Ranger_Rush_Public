// File Created: 25/09/2025
// Author: Michael Vogl
// A reworking of Aimee's camera controller
//
// Ver. 0.01: 25/09/2025: Michael Vogl
// +
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CameraControllerII : MonoBehaviour
{
    //An enum to store the current camera mode
    public enum ECameraControllerMode
    { 
        FollowPlayer,
        FollowTarget,
        DebugFocusObject
    }

    //A struct to be used as constraints
    [System.Serializable]
    public struct AngleConstraint
    {
        [SerializeField] public float min;
        [SerializeField] public float max;
    }

    public ECameraControllerMode cameraMode;
    public Transform activeTarget;
    public float targetRotation;
    private PlayerScript player;
    private Transform previousTarget;
    private Camera myCamera;

    public float movementSpeed;
    public float rotationSpeed;

    public void Awake()
    {
        targetRotation = transform.rotation.y;
    }

    //Updates the camera
    public void FixedUpdate()
    {
        switch (cameraMode)
        {
            case ECameraControllerMode.FollowPlayer:
                //If there's no player, find one or don't bother with the rest
                if (!player)
                {
                    FindPlayer();
                    return;
                }
                break;

            case ECameraControllerMode.FollowTarget:
                break;

            case ECameraControllerMode.DebugFocusObject:
                break;
        }

        if (!activeTarget)
            return;

        TrackTarget();
        RotateCamera();
    }

    //////////////////////////////////////////////////////////
    ///                 Camera Functions                   ///
    //////////////////////////////////////////////////////////

    public void RotateCamera()
    {
        Quaternion newRotation = Quaternion.identity;
        //Vector3.RotateTowards(transform.eulerAngles, new Vector3(transform.eulerAngles.x, targetRotation, transform.eulerAngles.z));

        transform.rotation = newRotation;
    }

    public void TrackTarget()
    {
        Vector3 targetPosition = activeTarget.position;

        transform.position = Vector3.Slerp(transform.position, targetPosition, Time.fixedDeltaTime * movementSpeed);
    }

    //////////////////////////////////////////////////////////
    ///                      Debugging                     ///
    //////////////////////////////////////////////////////////
    



    //////////////////////////////////////////////////////////
    ///                        Utilities                   ///
    //////////////////////////////////////////////////////////

    //Set the camera mode to something else
    public void SetCameraMode(ECameraControllerMode newMode, Transform newTarget = default(Transform))
    {
        switch (newMode)
        {
            //If we're going to be following the player, set the active target back to the player
            case ECameraControllerMode.FollowPlayer:
                activeTarget = player.gameObject.transform;
                break;

            //If we're going to be following a target, set it to the provided target or the previous target
            case ECameraControllerMode.FollowTarget:
                if (newTarget != default(Transform))
                {
                    activeTarget = newTarget;
                }

                if (previousTarget)
                {
                    activeTarget = previousTarget;
                }

                break;
            case ECameraControllerMode.DebugFocusObject:

                break;
        }

        cameraMode = newMode;
    }

    //Function to find the player
    public void FindPlayer()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerScript>();
    }

    //Function to set the target to something new
    public void SetTarget(Transform newTarget)
    {
        previousTarget = activeTarget;
        activeTarget = newTarget;
    }
}
