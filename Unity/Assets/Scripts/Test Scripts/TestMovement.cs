using UnityEngine;
using UnityEngine.InputSystem;

// File Created: 09/12/2025
// Author: Michael Vogl
// A script providing basic movement inputs for testing
//
// Ver. 0.01: DD/MM/YYYY: AuthorName
// +Features present in the initial version are listed here.

public class TestMovement : MonoBehaviour
{
    private Rigidbody rigidbody;
    private InputAction actionMove;
    private InputAction actionInteract;

    [Header("Finagling")]
    [Range(0.5f, 5.0f)]
    public float speedScalar;
    [Range(0.5f, 5.0f)]
    public float accelerationScalar;

    [Header("Debugging")]
    public Vector2 moveInput;

    public void Start()
    {
        actionMove = InputSystem.actions.FindAction("Move");
        actionInteract = InputSystem.actions.FindAction("Jump");

        rigidbody = gameObject.GetComponent<Rigidbody>();
    }

    public void FixedUpdate()
    {
        moveInput = actionMove.ReadValue<Vector2>();
        moveInput *= speedScalar;
        transform.position = Vector3.Lerp(transform.position, new Vector3(transform.position.x + moveInput.x, transform.position.y, transform.position.z + moveInput.y), Time.deltaTime * accelerationScalar);
    }
}