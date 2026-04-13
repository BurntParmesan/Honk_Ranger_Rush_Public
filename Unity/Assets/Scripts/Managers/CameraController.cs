using HonkSceneTools;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// File Created: 25/09/2025
// Author: Michael Vogl
// A reworking of Aimee's camera controller
//
// Ver. 0.01: 25/09/2025: Michael Vogl
// +Wrote base of new camera controller
//
// Ver. 0.02: 29/09/2025: Michael Vogl
// +Finished implementation of new camera controller
//
// Ver. 0.03: 30/09/2025: Michael Vogl
// +Removed ROTATION_INPUT and ZOOM_INPUT
// +Rejiggled rotation functions to take input from the PlayerObject
//
// Ver. 0.04: 06/10/2025: Filipe Botelho
// + null check for camera in ZoomCamera()
//
// Ver. 0.05: 07/10/2025: Michael Vogl
// + Added a None mode for when we don't want to track anything
//
// Ver. 0.06: 08/10/2025: Michael Vogl
// + Added a Y offset for the player so that we're not zooming in at their feet
// + Added offset parameter to TrackTarget
//
// Ver. 0.07: 22/10/2025: Michael Vogl
// + Renamed this script from CameraControllerII to CameraController after removing the old one
//
// Ver 0.08: 03/12/2025: Felix Turgeon
// + added camera sensitivity pulled from options
//
// Ver 0.09: 16/01/2026: Daniel Azevedo
// + Made default targetZoom to the average between max and min zoom
//
// Ver 0.10: 25/01/2026: Daniel Azevedo
// + Added raycast from cam to player to see if any trees are blocking our view
// + Added support for multiple object raycasts
//
// Ver 0.11: 01/02/2026: Daniel Azevedo
// + Added cinematic camera support 
//
// Ver. 0.1.2: 05/02/2026: Samuel Hogan
// + Added GetWorldYawRotation() function, returns the yaw of the camera overall in the world
//
// Ver 0.1.2: 06/02/2026: Felix Turgeon
// + Updated check for tracking player
//
// Ver 0.1.3: 04/04/2026: Thomas Rozon
// + Added checks for the dithering shader with Dan

public class CameraController : MonoBehaviour
{
    //An enum to store the current camera mode
    public enum ECameraControllerMode
    {
        FollowPlayer,
        FollowTarget,
        FollowCatmullRomPath,
        OverworldMap,
        DebugFocusObject,
        DebugMove,
        None,
    }

    //A struct to be used as constraints
    [System.Serializable]
    public struct CameraConstraint
    {
        public CameraConstraint(float newMin, float newMax)
        {
            min = newMin;
            max = newMax;
        }

        [SerializeField] public float min;
        [SerializeField] public float max;
    }

    public ECameraControllerMode cameraMode;
    public Transform? activeTarget;

    public Vector3 targetRotation;
    private PlayerObject player;
    public float playerOffset = 0.1f;

    private Transform previousTarget;
    private Transform fallbackTarget;

    ///             Variables - Opacity Masking        ///

    public LayerMask TreeLayer;
    private List<GameObject> transparentObjects;
    private List<GameObject> visibleTrees;



    ///             Variables - Zoom                   ///

    private float targetZoom = 0.0f;

    public CameraConstraint zoomLimits = new CameraConstraint(2, 15);
    public CameraConstraint xRotationLimits = new CameraConstraint(0, 90);
    public CameraConstraint yRotationLimits = new CameraConstraint(0, 360);

    ///             Variables - Movement               ///

    [SerializeField] public float movementSpeed { get; set; } = 5;
    [SerializeField] float rotationSpeed;
    [SerializeField] float rotationDamping;

    public Transform CameraRig { get { return cameraRig; } }
    private Transform cameraRig;
    private Transform GimbalArm;
    public Camera MyCamera { get { return myCamera; } }
    private Camera myCamera;

    ///             Variables - Spline Follow         ///

    public CatmullRomPath followPath;
    public int pathStartingIndex = 0;

    private float pathFollowSpeed = 5.0f;
    private int pathCurretIndex = 0;

    public float TrigAngleValue { get { return trigAngleValue; } }
    private float trigAngleValue = 0;

    public bool DebugCamera = false;
    public void Awake()
    {
        targetRotation = transform.eulerAngles;
        myCamera = gameObject.GetComponentInChildren<Camera>();
        transparentObjects = new List<GameObject>();
        visibleTrees = new List<GameObject>();

        cameraRig = this.transform;
        GimbalArm = this.transform.GetChild(0);

        pathCurretIndex = pathStartingIndex;

        if (GameManager.Instance == null)
        {
            Debug.Log("Just as I thought, trash");
            targetZoom = (zoomLimits.max + zoomLimits.min) / 2.0f;
            return;
        }

        //Set zoom level
        if (GameManager.Instance.ZoomLevel == 0.0f)
            targetZoom = (zoomLimits.max + zoomLimits.min) / 2.0f;
        else
            targetZoom = GameManager.Instance.ZoomLevel;
    }

    public void Start()
    {
        if (GameManager.Instance.playCameraAnimation)
            cameraMode = ECameraControllerMode.FollowCatmullRomPath;
        else
            cameraMode = ECameraControllerMode.FollowPlayer;

        //Do in start because points calculation happens in awake
        if (cameraMode == ECameraControllerMode.FollowCatmullRomPath)
        {
            if (GameObject.Find("CameraTarget") != null)
                activeTarget = GameObject.Find("CameraTarget").transform;

            myCamera.transform.position = transform.TransformPoint(followPath.Points[pathCurretIndex]);
            //myCamera.transform.position = new Vector3(0, 0, 0);
        }
    }

    //Updates the camera
    public void FixedUpdate()
    {
        Vector3 cameraOffset = new Vector3(0, 0, 0);
        VisibleTreeUpdate();
        TransparentTreeUpdate();

        if (DebugCamera)
            SetCameraMode(ECameraControllerMode.DebugMove);

        switch (cameraMode)
        {
            case ECameraControllerMode.FollowPlayer:
                RotateAxisY();
                RotateCameraX();
                ZoomCamera();

                //If there's no player, find one or don't bother with the rest
                if (!player)
                {
                    FindPlayer();
                    return;
                }

                //cameraOffset += new Vector3(0, playerOffset, 0);


                break;

            case ECameraControllerMode.FollowTarget:
                break;
            case ECameraControllerMode.FollowCatmullRomPath:
                if (GameManager.Instance.sceneLoaded)
                    MoveToNextNode();
                break;
            case ECameraControllerMode.DebugFocusObject:
                break;
            case ECameraControllerMode.DebugMove:
                SetTarget(null);
                break;

            case ECameraControllerMode.None:
                SetTarget(null);
                break;
        }

        if (!activeTarget)
            return;
        if (cameraMode != ECameraControllerMode.FollowCatmullRomPath)
            TrackTarget(cameraOffset);
    }

    //////////////////////////////////////////////////////////
    ///                 Camera Functions                   ///
    //////////////////////////////////////////////////////////

    public void RotateAxisY(float axisIncrement = 0)
    {

        if (cameraMode != ECameraControllerMode.DebugMove)
            if (cameraMode != ECameraControllerMode.FollowPlayer || (targetRotation.y == CameraRig.rotation.eulerAngles.y && axisIncrement == 0))
                return;

        targetRotation.y += axisIncrement * (rotationSpeed * GameManager.Instance.gameSettings.CameraSensitivity) * Time.deltaTime;
        targetRotation.y = Mathf.Repeat(targetRotation.y, 360f);

        Quaternion desiredRotation = Quaternion.Euler(targetRotation);

        CameraRig.rotation = Quaternion.Slerp(CameraRig.rotation, desiredRotation, Time.deltaTime * rotationDamping);


    }

    public void RotateAxisX(float axisIncrement = 0)
    {
        if (cameraMode != ECameraControllerMode.DebugMove)
            if (cameraMode != ECameraControllerMode.FollowPlayer || (targetRotation.x == CameraRig.rotation.eulerAngles.x && axisIncrement == 0))
                return;

        targetRotation.x += axisIncrement * (rotationSpeed * GameManager.Instance.gameSettings.CameraSensitivity) * Time.deltaTime;
        targetRotation.x = Mathf.Repeat(targetRotation.x, 360f);

        Quaternion desiredRotation = Quaternion.Euler(targetRotation);

        CameraRig.rotation = Quaternion.Slerp(CameraRig.rotation, desiredRotation, Time.deltaTime * rotationDamping);
    }

    //public void 

    public void RotateCameraX()
    {
        if (cameraMode != ECameraControllerMode.FollowPlayer)
            return;

        //Use the target zoom to see how zoomed we are
        float zoomPercent = Mathf.InverseLerp(zoomLimits.max, zoomLimits.min, targetZoom);
        float adjustedXRotation = Mathf.Lerp(xRotationLimits.min, xRotationLimits.max, zoomPercent);

        Quaternion GimbalTargetRotation = GimbalArm.rotation;
        Quaternion desiredRotation = Quaternion.Euler(new Vector3(adjustedXRotation, GimbalArm.eulerAngles.y, GimbalArm.eulerAngles.z));

        GimbalArm.rotation = Quaternion.Lerp(GimbalArm.rotation, desiredRotation, Time.deltaTime * movementSpeed);

    }

    public void ZoomCamera(float zoomIncrement = 0)
    {
        if (myCamera == null || cameraMode != ECameraControllerMode.FollowPlayer)// Ver. 0.04
        {
            return;
        }
        targetZoom += zoomIncrement;
        targetZoom = Mathf.Clamp(targetZoom, zoomLimits.min, zoomLimits.max);

        Vector3 targetZoomPosition = new Vector3(myCamera.transform.localPosition.x, myCamera.transform.localPosition.y, targetZoom);

        myCamera.transform.localPosition = Vector3.Lerp(myCamera.transform.localPosition, targetZoomPosition, Time.deltaTime * movementSpeed);

        //Set Zoom Level in GM so it persists through loads
        GameManager.Instance.ZoomLevel = targetZoom;
    }

    public void ControllerZoomCamera()
    {
        if (myCamera == null || cameraMode != ECameraControllerMode.FollowPlayer)// Ver. 0.04
        {
            return;
        }

        float avg = (zoomLimits.min + zoomLimits.max) / 2.0f;

        //If zoom is default -> zoom out
        if (targetZoom == avg)
        {
            targetZoom = zoomLimits.min;
        }
        //If zoom is zoomed out -> zoom in
        else if (targetZoom == zoomLimits.min)
        {
            targetZoom = zoomLimits.max;
        }
        //If zoom is zoomed in -> zoom to default
        else if (targetZoom == zoomLimits.max)
        {
            targetZoom = avg;
        }
        else
        {
            targetZoom = avg;
        }

        Vector3 targetZoomPosition = new Vector3(myCamera.transform.localPosition.x, myCamera.transform.localPosition.y, targetZoom);

        myCamera.transform.localPosition = Vector3.Lerp(myCamera.transform.localPosition, targetZoomPosition, Time.deltaTime * movementSpeed);

        //Set Zoom Level in GM so it persists through loads
        GameManager.Instance.ZoomLevel = targetZoom;
    }

    public void TrackTarget(Vector3 offset = default(Vector3))
    {
        Vector3 targetPosition = activeTarget.position;

        transform.position = Vector3.Slerp(transform.position + offset, targetPosition, Time.fixedDeltaTime * movementSpeed);
    }

    public void LookAtPlayer()
    {
        Quaternion desiredRotation = Quaternion.Euler(new Vector3(xRotationLimits.min, GimbalArm.eulerAngles.y, GimbalArm.eulerAngles.z));
        myCamera.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, 0));
        myCamera.transform.localPosition = Vector3.Lerp(myCamera.transform.localPosition, new Vector3(0, 0, (zoomLimits.max + zoomLimits.min) / 2.0f), 0.001f);
        GimbalArm.rotation = Quaternion.Lerp(GimbalArm.rotation, desiredRotation, Time.deltaTime * movementSpeed);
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
                if (!FindPlayer())
                    return;

                //Reset camera
                LookAtPlayer();
                //Lerp wont work if 
                myCamera.transform.localPosition = new Vector3(0, 0, 0);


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
            case ECameraControllerMode.FollowCatmullRomPath:
                activeTarget = newTarget.transform;

                myCamera.transform.position = transform.TransformPoint(followPath.Points[0]);
                break;
            case ECameraControllerMode.DebugMove:

                break;
        }

        cameraMode = newMode;
    }

    //Function to find the player
    public bool FindPlayer()
    {
        try
        {
            //player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerObject>();
            player = GameManager.Instance.GetPlayer;
            SetTarget(player.transform);
            return true;
        }
        catch
        {
            return false;
        }
    }

    //Function to set the target to something new
    public void SetTarget(Transform newTarget)
    {
        previousTarget = activeTarget;
        activeTarget = newTarget;
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (!collider.CompareTag("Tree") || collider.gameObject == null)
            return;


        if (visibleTrees.Contains(collider.gameObject))
            visibleTrees.Remove(collider.gameObject);

        if (!transparentObjects.Contains(collider.gameObject))
            transparentObjects.Add(collider.gameObject);
    }

    private void OnTriggerExit(Collider collider)
    {
        if (!collider.CompareTag("Tree") || collider.gameObject == null)
            return;

        if (transparentObjects.Contains(collider.gameObject))
            transparentObjects.Remove(collider.gameObject);

        if (!visibleTrees.Contains(collider.gameObject))
            visibleTrees.Add(collider.gameObject);
    }

    public void TransparentTreeUpdate()
    {
        if (transparentObjects.Count == 0)
            return;

        List<GameObject> treesToRemove = new List<GameObject>();

        foreach (GameObject? go in transparentObjects)
        {
            //For some reason some trees dont exist, we dont want those trees
            if (go == null)
            {
                treesToRemove.Add(go);
                continue;
            }

            Material[] mat = go.GetComponent<MeshRenderer>().materials;
            //Get the leaves and the trees
            foreach (Material material in mat)
            {
                if (material.shader.name != "Shader Graphs/DitheredShader" && material.shader.name != "Shader Graphs/Moving Canopy")
                    continue;

                Color colour = material.GetColor("_Base_Colour");
                //Color temp = material.color;
                float a = Mathf.Lerp(colour.a, 0.1f, 0.1f);

                // material.color = new Color(1.0f, 1.0f, 1.0f, a);
                material.SetColor("_Base_Colour", new Color(1.0f, 1.0f, 1.0f, a));
            }
        }
        foreach (GameObject go in treesToRemove)
        {
            transparentObjects.Remove(go);
        }
    }

    public void VisibleTreeUpdate()
    {
        if (visibleTrees.Count == 0)
            return;
        List<GameObject> treesToRemove = new List<GameObject>();
        foreach (GameObject? go in visibleTrees)
        {
            if (go == null)
            {
                treesToRemove.Add(go);
                continue;
            }

            Material[] mat = go.GetComponent<MeshRenderer>().materials;

            foreach (Material material in mat)
            {
                if (material.shader.name != "Shader Graphs/DitheredShader" && material.shader.name != "Shader Graphs/Moving Canopy")
                    continue;

                Color colour = material.GetColor("_Base_Colour");
                //Color temp = material.color;
                float a = Mathf.Lerp(colour.a, 1.0f, 0.1f);

                material.SetColor("_Base_Colour", new Color(1.0f, 1.0f, 1.0f, a));
                //If tree is fully visible add to list for removal
                if (a == 1.0f)
                    treesToRemove.Add(go);
            }
        }
        foreach (GameObject go in treesToRemove)
        {
            visibleTrees.Remove(go);
        }
    }

    //////////////////////////////////////////////////////////
    ///                 Spline Functions                   ///
    //////////////////////////////////////////////////////////

    Vector3 GetNextNode()
    {
        if (pathCurretIndex == followPath.Points.Count)
            cameraMode = ECameraControllerMode.FollowPlayer;

        if (pathCurretIndex >= followPath.Points.Count)
            pathCurretIndex = 0;


        return followPath.Points[pathCurretIndex];
    }

    void MoveToNextNode()
    {
        Vector3 location = myCamera.transform.position;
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


        if (cameraMode == ECameraControllerMode.FollowCatmullRomPath)
        {
            myCamera.transform.position = location;
            myCamera.transform.rotation = Quaternion.LookRotation(activeTarget.position - location);
        }
        else if (cameraMode == ECameraControllerMode.FollowPlayer)
        {
            activeTarget = null;
            LookAtPlayer();
            GameManager.Instance.playCameraAnimation = false;
        }
        else if (cameraMode == ECameraControllerMode.FollowTarget)
        {
            myCamera.transform.position = location;
            myCamera.transform.rotation = Quaternion.LookRotation(activeTarget.position - location);
        }
    }

    public float GetWorldYawRotation(bool radians = false)
    {
        //switch (cameraMode)
        //{
        //    case ECameraControllerMode.FollowPlayer:
        //        {
        float returnValue = cameraRig.transform.rotation.eulerAngles.y;
        if (radians)
        {
            returnValue *= Mathf.Deg2Rad;
        }
        return returnValue;
        //        }
        //    default:
        //        int what = 1;
        //        what++;
        //        break;

        //}


        return 0.0f;
    }
}
