using UnityEngine;
using UnityEngine.InputSystem;

// File Created: 08/09/2025
// Author: Patrick McLaren
// This script handles the movement of the player.

// Ver 0.0.1: 08/09/2025: Patrick
// +Player moves according to the keyboard input.
// +Player rotates forward according to the keyboard input.

// TODO: Test with controller inputs. Should be fine... but you never know.


public class PlayerScript : MonoBehaviour
{
    public Rigidbody rigidbody;
    public InputAction moveAction;

    public float movementSpeed;
    
    void Start()
    {
        // Grabs the rigidbody component
        rigidbody = GetComponent<Rigidbody>();
        // Grabs the "Move" action from the InputSystem
        moveAction = InputSystem.actions.FindAction("Move");
    }

    // FixedUpdate is used to avoid speed being tied to framerate
    void FixedUpdate()
    {
        // Reads the movement value in the InputSystem
        Vector3 tempMoveValue = moveAction.ReadValue<Vector2>();
        if (tempMoveValue != Vector3.zero)
        {
            tempMoveValue.z = tempMoveValue.y;
            tempMoveValue.y = 0;
            // Adds the movement value to the current position and multiplies it by the speed and deltaTime
            rigidbody.MovePosition(transform.position + tempMoveValue * movementSpeed * Time.deltaTime);
            float tempRotation = Mathf.Atan2(tempMoveValue.z, tempMoveValue.x);
            rigidbody.MoveRotation(Quaternion.LookRotation(tempMoveValue));
        }
    }
}
