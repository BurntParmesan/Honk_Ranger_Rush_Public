using System.Collections.Generic;
using Unity.AppUI.Editor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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

// Ver 0.0.3: 15/09/2025: Michael Vogl
// + Merged contents of PlayerController.cs into this script
// + Made rigidbody, moveAction, movementSpeed and rotationSpeed private
// + Converted movementSpeed and RotationSpeed to Range inspector elements
// + Serialized movementSpeed and rotationSpeed
// + Implemented code for inventory 

// TODO: Test with controller inputs. Should be fine... but you never know.
// TODO: Switch movement code to callback-based movement rather than just reading the input dirty
// TODO: Propose that we migrate FixedUpdate into its own function and call it so that things are tidy
// TODO: Implement data copying for adding items to a player's inventory so they can be destroyed


public class PlayerScript : MonoBehaviour
{
    //For player movement
    private Rigidbody rigidbody;
    private InputAction moveAction;

    [SerializeField] [Range(0.0f,25.0f)] private float movementSpeed = 10.0f;
    [SerializeField] [Range(0.0f,25.0f)] private float rotationSpeed = 10.0f;

    //Item Interaction
    private InputAction interAction;
    private PlayerInteractionTrigger playerInteractionTrigger;
    public PlayerInteractionTrigger PlayerInteractionTrigger { get { return playerInteractionTrigger; } set { playerInteractionTrigger = value; } }

    //Temporary UI Stuff for Item Interaction
    //This will be replaced with real UI code by the UI people
    public Canvas uiItemPickupCanvas;
    public Text uiItemText;
    public Image uiItemIcon;

    //Inventory
    [SerializeField] private List<InventorySlot> playerInventory;
    [SerializeField] private InventorySlot inventorySlotA;
    [SerializeField] private InventorySlot inventorySlotB;

    void Start()
    {
        // Grabs the rigidbody component
        rigidbody = GetComponent<Rigidbody>();
        // Grabs the "Move" action from the InputSystem
        moveAction = InputSystem.actions.FindAction("Move");
        interAction = InputSystem.actions.FindAction("Interact");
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

        //Handle interaction
        Interact();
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

    //////////////////////////////////////////////////////////
    ///         Interaction & Inventory Handling           ///
    //////////////////////////////////////////////////////////

    //Item Interaction Input Handling. This will be hooked up later
    void OnInteract(InputAction.CallbackContext context)
    {
        bool hasInteracted = context.ReadValueAsButton();

        if (hasInteracted && playerInteractionTrigger.ItemPresent())
        {
            inventorySlotA.StoreItem(playerInteractionTrigger.ActiveObject.MyInstance);
            Destroy(PlayerInteractionTrigger.ActiveObject.gameObject);
        }
    }

    //Temporary thing for handling item interaction while we don't have a PlayerInput module anywhere for callbacks
    void Interact()
    {
        if (interAction.ReadValue<float>() > 0.1f && playerInteractionTrigger.ItemPresent())
        {
            if (!inventorySlotA.isOccupied())
            {
                inventorySlotA.StoreItem(playerInteractionTrigger.ActiveObject.MyInstance);
                //Destroy(PlayerInteractionTrigger.ActiveObject.gameObject); 
                playerInteractionTrigger.ActiveObject.gameObject.SetActive(false);
            }
        }
    }

    /* Called by the PlayerInteractionTrigger to tell the player that there is an item to be interacted with
     * -Shows & Hides the UI. This will be replaced by whoever does the UI stuff                            */
    public void RefreshItemInteraction()
    {
        if (playerInteractionTrigger.ItemPresent())
        {
            uiItemPickupCanvas.gameObject.SetActive(true);
            uiItemText.text = playerInteractionTrigger.ActiveObject.MyInstance.Definition.itemName;
            uiItemIcon.sprite = playerInteractionTrigger.ActiveObject.MyInstance.Definition.itemIcon;
        }
        else
        {
            uiItemPickupCanvas.gameObject.SetActive(false);
        }
    }
}
