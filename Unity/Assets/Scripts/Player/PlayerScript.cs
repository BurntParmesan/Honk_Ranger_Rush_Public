using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

// File Created: 08/09/2025
// Author: Patrick McLaren
// This script handles the movement of the player.

// Ver 0.0.1: 08/09/2025: Patrick
// +Player moves according to the keyboard input.
// +Player rotates forward according to the keyboard input.

// Ver 0.0.2: 08/13/2025: Patrick
// + Replaced Time.deltaTime with Time.fixedDeltaTime
// + Added Quaternion.Slerp to the FixedUpdate function for rotation animations.
// + Added Move() and Rotate()

// TODO: Test with controller inputs. Should be fine... but you never know.


public class PlayerScript : MonoBehaviour
{
    public Rigidbody rigidbody;
    public InputAction moveAction;

    public float movementSpeed = 10.0f;
    public float rotationSpeed = 10.0f;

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
        tempMoveValue.z = tempMoveValue.y;
        tempMoveValue.y = 0;
        float currentAngle = Mathf.Atan2(tempMoveValue.z, tempMoveValue.x) * Mathf.Rad2Deg;
        if (tempMoveValue != Vector3.zero)
        {
            Move(tempMoveValue);
            Rotate(currentAngle);
        }
    }

    // Adds the movement value to the current position and multiplies it by the speed and fixedDeltaTime
    void Move(Vector3 moveValue)
    {
        rigidbody.MovePosition(transform.position + moveValue * movementSpeed * Time.fixedDeltaTime);
    }

    // Rotates the player according to direction using a Slerp
    void Rotate(float angle)
    {
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0.0f, -angle, 0.0f), Time.fixedDeltaTime * rotationSpeed);
    }
}
