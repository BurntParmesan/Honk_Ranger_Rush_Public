using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


// File Created: 12/09/2025
// Author: Aimee Shields
// A basic camera controller. Follows the player's progression through a level.
//
// Ver. 0.01: 12/09/2025: Aimee Shields
// +Added input event functions to track camera movement to RClick-Drag.
// +Added input event function to control zoom level with scroll wheel.
//
// Ver. 0.02: 17/09/2025: Aimee Shields
// 

public class CameraController : MonoBehaviour
{
    // The target is the player within the level.
    public GameObject target;
    private Vector3 targetPosition;
    private Vector3 targetPrevPosition;

    // Basic camera variables
    private new Camera camera;
    private const float speed = 20.0f;
    private Vector3 currentRotation;

    // Zoom variables
    private float zoomMinimum = 5.0f;
    private float zoomMaximum = 10.0f;
    private float currentZoom;

    // Input Actions
    private InputAction adjustZoom;
    private InputAction rotateAroundTarget; // soon to be deprec.

    private InputAction dragMouse;
    private InputAction rightClick;

    // Composite action input identifiers
    private bool isRClickDown = false;
    private Vector2 mouseDelta;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camera = GetComponent<Camera>();

        // Establish references to the input system for specific actions
        PlayerInput input = GetComponent<PlayerInput>();

        adjustZoom = input.actions["Zoom"];
        rightClick = input.actions["RightClick"];
        dragMouse = input.actions["DragMouse"];

        // Deprecated soon!
        rotateAroundTarget = input.actions["RotateAroundTarget"];        

        // Establish starting position of Camera
        Vector3 startingPosition = targetPosition;
        startingPosition.y += ((zoomMaximum + zoomMinimum) * 0.5f);
        transform.position = startingPosition;
    }

    // Update is called once per frame
    void Update()
    {
        // Move the camera in the same direction as the character
        Vector3 currentLocation = transform.position;
        targetPosition = target.transform.position;
        Vector3 directionToMove = targetPosition - targetPrevPosition;
        currentLocation += directionToMove * speed * Time.deltaTime;

        // Use the current rotation input to rotate around the target
        transform.RotateAround(targetPosition, Vector3.right, currentRotation.y * speed * Time.deltaTime);
        transform.RotateAround(targetPosition, Vector3.up, currentRotation.x * speed * Time.deltaTime);
        camera.transform.rotation = Quaternion.LookRotation(targetPosition - transform.position);
        
        // Establish this tick's current location as next tick's previous location
        targetPrevPosition = targetPosition;
    }


    //Input functions that fire on specific input events
    public void OnRotateAroundObject(InputAction.CallbackContext context)
    {
        // Reads in input values to adjust rotation
        // Mouse/Keyboard: RClick + mouse movement.
        Vector2 xyRotation = context.ReadValue<Vector2>();
        currentRotation.x = xyRotation.x;
        currentRotation.y = xyRotation.y;
    }

    public void OnZoom(InputAction.CallbackContext context)
    {
        //Reads input to adjust zoom
        // Mouse/Keyboard: Scroll Wheel

        
        
    }

}
