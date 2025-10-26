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

// Ver 0.0.4: 16/09/2025: Michael Vogl
// + Wrote custom inspector script for debugging

// Ver 0.0.5: 17/09/2025: Michael Vogl
// + Finished implementation of inventory
// + Organized UI and moved rotation and movement sliders to custom inspector

// Ver 0.0.6: 18/09/2025: Michael Vogl
// + Implemented PlayerInstance
// + Added Init() to initialize the PlayerScript with the PlayerInstance
// + Moved the Inventory into the PlayerInstance
// + Added initialization for PlayerInstances

// Ver 0.0.7: 19/09/2025: Patrick McLaren
// + Changed Move() and Rotate() to use callbackContext
// + Added temporary move and rotate functions to use until we get the input hooked up

// Ver 0.0.8: 22/09/2025: Aimee Shields
// + Added combat functions for attacking with a held weapon

// Ver 0.0.9: 22/09/2025: Daniel Azevedo
// + Added rotation and movement in direction of camera

// Ver 0.0.10 23/09/2025: F�lix Turgeon
// +reworked movement slightly
// -Reverted changes to picking up items, as it broke the inventory

// Ver 0.0.11 23/09/2025: Daniel Azevedo
// +Changed the get movement vector to recieve movement from the controller

// Ver 0.0.12: 25/09/2025: Michael Vogl
// + Removed the temporary Interact() function, as everything has been switched over to input callbacks
// + Added reference to the player's right hand, which can be set in the inspector

// Ver 0.0.13 26/09/2025: Patrick McLaren
// + Added Konstantin's Movement Code + Ground Variables
// + Added new Rotation Function
// TODO: Fix the rotation function. Doesn't work.

// Ver 0.0.14 28/09/2025: Patrick McLaren
// + Player now rotates based on the direction of the camera
// - Removed unused functions (the temp functions and OnMove functions)
//
// Ver 0.0.15 29/09/2025: Patrick McLaren
// + The player's forward vector is now based on the camera's forward vector, which gets updated when input is called
// + Changed how the player prefab is structured: the collision triggers and player model are now their own sub-object.
// + Fixed bug where the player would sometimes get stuck on walls due to how the rigidbody calculates rotations.
// + Completed merging Konstantin's code, we now have slope movement and ground/air detection!

// Ver 0.0.16: 30/09/2025: Michael Vogl
// + Migrated movement stuff from PlayerController.cs
// + Reordered the init function
// + Fixed item interaction

// Ver 0.0.17: 02/10/2025: Patrick McLaren
// + Added comments to player movement code

// Ver. 0.0.18: 02/10/2025: Aimee Shields
// + Added AttackState FSM that transitions between states to execute attacks
// + Added CheckWeaponParameters to check if the equipped item has weapon properties
// + Added variables for timing the attack stages
// + Short range melee now uses raycast to check if there is an enemy in range

//Ver. 0.0.19: 04/10/2025: Felix Turgeon
// + Updated OnControlsChanged to handle more specific types of input device changes

//Ver. 0.0.20: 05/10/2025: Felix Turgeon
// + Added calls to UI functions in OnSlotA, OnSlotB, and OnOpenInventory

// Ver. 0.0.21: 06/10/2025: Daniel Azevedo
// + Added player class getter and setter

// Ver. 0.0.22: 06 / 10 / 2025: Filipe Botelho
// + interaction with exit level object
// + overloaded RefreshItemInteraction() so that it can popup the temp interact UI
// + uiPickupPromt to be able to change the text prompt

// Ver. 0.0.23: 06/10/2025: Félix Turgeon
// + Added reference to playerscript in creation of playerClass

// Ver. 0.0.24: 07/10/2025: Daniel Azevedo
// + Commented Code
// + Added safety checks for after the scnene changes, the camera reference goes null sometimes

// Ver. 0.0.25: 07/10/2025: Felix Turgeon
// + Added  call to GameUIController.OnPlayerSpawned() in Init

// Ver. 0.0.26: 08/10/2025: Felix Turgeon
// + Added TriggerParryAttack function for the parryClass to call

// Ver. 0.0.27: 08/10/2025: Michael Vogl
// + Added comment header to divide combat code from other stuff

// Ver. 0.0.28: 09/10/2025: Michael Vogl
// + Re-fixed null check bug in the custom inspector
// + Added getters and setters for the two consumable input slots

// Ver 0.0.29: 06/10/2025: Patrick McLaren
// + Started work on the dash mechanic, added dash variables
// TODO: we should probably discuss when we're gonna switch over to 0.1.x instead of sticking with 0.0.x. Maybe after the first release? Idk

// Ver 0.0.30: 09/10/2025: Patrick McLaren
// + Changed dash to instead be an instant teleport instead of adding force to the player.

// Ver 0.0.31: 09/10/2025: Filipe Botelho
// + added context.performed to function OnInteract 

// Ver 0.0.32: 11/10/2025: Felix Turgeon
// +Updated UpdateAttackState, OnAttack, and TriggerParryAttack functions to use DamageData struct

// Ver 0.0.33: 11/10/2025: Patrick McLaren
// + Dash is now in playerClass.cs instead of here

// Ver 0.0.34: 14/10/2025: Michael Vogl
// + Added support for expanded IHealth implementation, with damageData attack management

// File Created: 17/10/2025
// Author: Michael Vogl
// A script for an object in the game world which an instance inhabits. Code migrated from PlayerScript after refactor

// Ver 0.1.0: 17/10/2025: Michael Vogl
// +Base imlpementation after refactor
// +PlayerObject now inherits from HonkObject
// +Fixed capitalization of KeyboardMouse
// +Merged controllerType and CurrentController to a { get; private set; }
// +Merged controls and Controls to a { get; private set; }
// -Removed public Inventory getters and setters from the patchwork solution
// -Removed/merged useless and redundant comments
// +Added TODO's
// 
// Ver 0.0.2: 20/10/2025: Aimee Shields
// +Stripped out outdated combat logic
// +Simplified use item function trigger
// +Added call to update equipped items 

// Ver 0.1.1: 20/10/2025: Michael Vogl
// +Modified Update to override the base class' update
// +Changed Enemy.Damage to Enemy.ReceiveAttack
//
// Ver 0.1.2: 22/10/2025: Michael Vogl
// +Replaced .honkEntity with honkEntity
// +Added base constructor override
//
// Ver 0.1.3: 10/21/2025: Felix Turgeon
// wow, finally 0.1
// +Updated Pickup item logic to work with consumable items
// +Update health consumable use logic to work with rework
// +Added two changes into Init() to prevent crashing and issues, search for 0.1.2 to see them, not sure if they should be permanent or not
//
// Ver 0.1.4: 23/10/2025: Michael Vogl
// 0.1.x because there was a major revision!
// +Removed extraneous code
// +Added comments to clarify automatic casting
//
// Ver 0.1.5: 24/10/2025: Michael Vogl
// +Replaced WorldItem with ItemObject

using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using UnityEngine.UI;
using EditorStyles;
public class PlayerObject : HonkObject, HONKInputActions.IPlayerControlsActions
{
    ///                 Base Class Overrides            ///
    //Automatically cast honkEntity as a PlayerInstance
    public new PlayerInstance honkEntity
    {
        get => (PlayerInstance)base.honkEntity;
        set => base.honkEntity = value;
    }

    ///                 Variables - Input               ///

    //Controller implementation
    public ControllerType controllerType    { get; private set; }
    public HONKInputActions controls        { get; private set; }

    //Holdable buttons
    private bool holdingShield;
    private bool holdingFireRanged;

    //Enum to store current input method
    public enum ControllerType
    {
        KeyboardMouse,
        Controller
    }

    ///             Variables - Movement                ///

    //Movement-adjacent components
    public GameObject ranger;
    public CapsuleCollider CapsuleCollider;

    // Ground Movement Variables
    public Vector3 GroundVelocity { get; private set; }
    public Vector3 GroundAngularVelocity { get; private set; }
    public Vector3 GroundNormal { get; private set; }

    public float GroundMoveAccel = 10.0f;
    public float GroundMaxSpeed = 10.0f;
    public float GroundStopEaseSpeed = 10.0f;

    public float CheckForGroundRad = 0.5f;
    public float MinAllowedSurfaceAngle = 20.0f;
    public float GroundResOverlap = 0.05f;
    public float GroundCheckStartOffsetY = 0.5f;

    // Air Movement Variables
    public float AirMoveAccel = 30.0f;
    public float AirMaxHorizSpeed = 20.0f;
    public float AirMaxVertSpeed = 50.0f;

    private Rigidbody playerRigidbody;
    

    //Movement Direction 
    public Vector2 MovementInput { get { return movementInput; } }
    private Vector2 movementInput;

    //Redundant Movement Variables?
    //TODO: Refactor & Rewrite Movement Code
    private EGroundState groundState;

    [SerializeField][HideInInspector] private float movementSpeed = 10.0f;
    [SerializeField][HideInInspector] private float rotationSpeed = 10.0f;
    public float dashDistance = 50.0f;

    public float dashCooldownDuration = 0.75f;
    private float dashTimer;
    private Vector3 playerForwardVector;
    public Vector3 PlayerForwardVector { get { return playerForwardVector; } }
    private float currentDashingTimer = 0.0f;
    public float dashDuration = 0.5f;

    private Vector3 moveVector;
    private Vector3 playerVelocity;
    private float centerHeight;

    //Keep track of what the player is standing on
    enum EGroundState
    {
        Disable,
        Ground,
        Air
    }

    ///             Variables - Item Interaction        ///

    //Item Interaction
    private PlayerInteractionTrigger playerInteractionTrigger;
    public PlayerInteractionTrigger PlayerInteractionTrigger { get { return playerInteractionTrigger; } set { playerInteractionTrigger = value; } }
    public Transform playerHand;
    public ItemObject heldItem;

    //Temporary UI Stuff for Item Interaction
    //TODO: Replace this with a real UI
    public Canvas uiItemPickupCanvas;
    public Text uiItemText;
    public Text uiPickupPromt;
    public UnityEngine.UI.Image uiItemIcon;


    ///                 Variables - UI                  ///
    public GameUIController playerUI;

    ///                 Variables - Camera              ///
    public CameraController myCameraController;

    ///////////////////////////////////////////////////////
    ///                 Initialization                  ///
    ///////////////////////////////////////////////////////

    public void Init(PlayerInstance instance)
    {
        base.Init(instance);

        //Connect this PlayerObject to the PlayerInstance and vice versa
        this.honkEntity = instance;
        honkEntity.honkObject = this;
        
        //Initialize Controls
        if (controls == null)
        {
            controls = new HONKInputActions();
            controls.PlayerControls.SetCallbacks(this);
        }
        controls.PlayerControls.Enable();
        InputUser.onChange += OnControlsChanged;

        //Tell the UI that the player has spawned
        playerUI = GameObject.FindFirstObjectByType<GameUIController>();
        playerUI?.OnPlayerSpawned();

        //GetComponents in the world
        playerRigidbody = GetComponent<Rigidbody>();
        CapsuleCollider = GetComponent<CapsuleCollider>();
        myCameraController = GameObject.FindFirstObjectByType<CameraController>();
        playerHand = gameObject.GetComponentInChildren<Hand>().gameObject.transform;
        playerInteractionTrigger = gameObject.GetComponentInChildren<PlayerInteractionTrigger>();

        //Initialize everything
        honkEntity.inventory.Init();
        PlayerInteractionTrigger.myPlayer = this;
        dashTimer = dashCooldownDuration;
        playerForwardVector = transform.forward;		groundState = EGroundState.Ground;
    }

    ///////////////////////////////////////////////////////
    ///             Update (Two Different Kinds)        ///
    ///////////////////////////////////////////////////////

    public override void Update()
    {
        base.Update();

        if (honkEntity.primaryEquipped != null)
        {
            honkEntity.primaryEquipped.UpdateItem();
        }
        if (honkEntity.secondaryEquipped != null)
        {
            honkEntity.secondaryEquipped.UpdateItem();
        }

        CallHoldableButtonActions();
        // This is really stupid, but y has to be 0 otherwise movement doesn't work, and I fear that moving it to the player controller would break something. -Patrick
        moveVector = new Vector3(MovementInput.x, 0, MovementInput.y);
        
        if (playerVelocity != Vector3.zero)
        {
            playerForwardVector = playerVelocity.normalized;
            playerForwardVector.y = 0;
        }

        // Draw debug stuff
        Debug.DrawLine(transform.position, transform.position + playerForwardVector, Color.red);
        RaycastHit hit;
        Vector3 dashPosition = transform.position + playerForwardVector*dashDistance;
        if (Physics.Raycast(transform.position, playerForwardVector, out hit, dashDistance))
        {
            dashPosition = hit.point;
        }
        Debug.DrawLine(transform.position, dashPosition, Color.green);

        honkEntity.playerClass.Update();

        /*
        // Call weapon update for equipped weapons
        try
		{
            WeaponInstance weaponInstance = new WeaponInstance(honkEntity.playerInventory.slotA.StoredItem().myDefinition, honkEntity.playerInventory.slotA.StoredItem().myDefinition as WeaponDefinition);
            weaponInstance.Use();
        }
        catch
        {
			honkEntity.playerInventory.slotA.StoredItem()?.Use();
        }
        */
    }

    // FixedUpdate is used to avoid speed being tied to framerate
    void FixedUpdate()
    {
        if (myCameraController == null)
            myCameraController = GameObject.FindFirstObjectByType<CameraController>();

        playerVelocity = GetComponent<Rigidbody>().linearVelocity;

        // Check Ground Info
        UpdateGroundInfo();

        // Handle movement
        switch (groundState)
        {
            case EGroundState.Ground:
                //Debug.Log("on ground");
                MoveRigidbodyOnGround();
                break;
            case EGroundState.Air:
                //Debug.Log("on air");
                MoveRigidbodyInAir();
                break;
            case EGroundState.Disable:
                break;
        }
        //Commented this out and did it through tempMove for the time being (we can undo this after prototype)
        //tempRotate(new Vector3(moveAction.ReadValue<Vector2>().x, moveAction.ReadValue<Vector2>().y, 0)); 
        // Handle interaction

        if (dashTimer > 0.0f)
        {
            dashTimer -= Time.fixedDeltaTime;
        }
        if (currentDashingTimer > 0.0f)
        {
            currentDashingTimer -= Time.fixedDeltaTime;
        }
        else if (GetComponent<Rigidbody>().isKinematic == true)
        {
            GetComponent<Rigidbody>().isKinematic = false;
        }

        honkEntity.playerClass.FixedUpdate();
    }

    //////////////////////////////////////////////////////////
    ///                       Movement                     ///
    //////////////////////////////////////////////////////////

    void UpdateGroundInfo()
    {
        // Sets the ground variables to their default state
        GroundAngularVelocity = Vector3.zero;
        GroundVelocity = Vector3.zero;
        GroundNormal.Set(0.0f, 0.0f, 1.0f);

        // We start creating a raycast
        centerHeight = transform.position.y;

        Vector3 rayStart = transform.position;
        rayStart.y += GroundCheckStartOffsetY;

        Vector3 rayDir = Vector3.down;
        float rayDist = CapsuleCollider.height / 2 + CheckForGroundRad;

        RaycastHit[] hitInfos = Physics.SphereCastAll(rayStart, CheckForGroundRad, rayDir, rayDist);

        RaycastHit groundHitInfo = new RaycastHit();
        bool validGroundFound = false;
        float minGroundDist = float.MaxValue;

        // Checks if any of the hitInfos[] hit the ground. If it finds out it has, return.
        foreach (RaycastHit hitInfo in hitInfos)
        {
            float surfaceAngle = MathUtils.CalcVerticalAngle(hitInfo.normal);
            if (surfaceAngle < MinAllowedSurfaceAngle || hitInfo.distance <= 0.0f)
            {
                continue;
            }
            if (hitInfo.distance < minGroundDist)
            {
                minGroundDist = hitInfo.distance;
                groundHitInfo = hitInfo;
                validGroundFound = true;
            }
        }

        // If hitInfos[] did NOT say we are on the ground
        if (!validGroundFound)
        {
            if (groundState != EGroundState.Disable)
            {
                SetGroundState(EGroundState.Air);
            }
            return;
        }

        Vector3 bottomAtHitPoint = MathUtils.ProjectToBottomOfCapsule(
            groundHitInfo.point,
            transform.position,
            CapsuleCollider.height / 2,
            CheckForGroundRad);
        float stepUpAmount = groundHitInfo.point.y - bottomAtHitPoint.y;
        centerHeight += stepUpAmount - GroundResOverlap;
        GroundNormal = groundHitInfo.normal;

        if (groundState != EGroundState.Disable)
        {
            SetGroundState(EGroundState.Ground);
        }
    }
    void MoveRigidbodyOnGround()
    {
        if (moveVector.sqrMagnitude > MathUtils.CompareEpsilon)
        {
            // Find the angle based on the ground's normal vector, and change velocity accordingly.
            Vector3 localVelocity = playerVelocity - GroundVelocity;
            Vector3 moveAccel = CalcMoveAccel(moveVector);

            Vector3 groundTangent = moveAccel - Vector3.Project(localVelocity, GroundNormal);
            groundTangent.Normalize();
            moveAccel = groundTangent;

            Vector3 velAlongMoveDir = Vector3.Project(localVelocity, moveAccel);

            if (Vector3.Dot(velAlongMoveDir, moveAccel) > 0.0f)
            {
                MathUtils.LerpTo(GroundStopEaseSpeed, localVelocity, velAlongMoveDir, Time.fixedDeltaTime);
            }
            else
            {
                MathUtils.LerpTo(GroundStopEaseSpeed, localVelocity, Vector3.zero, Time.fixedDeltaTime);
            }

            moveAccel *= GroundMoveAccel;
            localVelocity += moveAccel * Time.fixedDeltaTime;
            localVelocity = Vector3.ClampMagnitude(localVelocity, GroundMaxSpeed);
            playerVelocity = localVelocity + GroundVelocity;
        }

        ApplyVelocity();
    }

    void MoveRigidbodyInAir()
    {
        if (moveVector.sqrMagnitude > MathUtils.CompareEpsilon)
        {
            // We're in the air, no need to check for a ground normal.
            Vector3 moveAccel = CalcMoveAccel(moveVector);
            moveAccel *= AirMoveAccel;
            playerVelocity += moveAccel * Time.fixedDeltaTime;

            // Clamp the velocity
            playerVelocity = MathUtils.HorizontalClamp(playerVelocity, AirMaxHorizSpeed);
            playerVelocity.y = Mathf.Clamp(playerVelocity.y, -AirMaxVertSpeed, AirMaxVertSpeed);
        }

        ApplyVelocity();
    }

    //////////////////////////////////////////////////////////
    ///                         Input                      ///
    //////////////////////////////////////////////////////////
    void CallHoldableButtonActions()
    {
        //if (holdingShield)
        //    Debug.Log("HoldingShield");

        //if (holdingFireRanged)
        //    Debug.Log("range weapon");
    }

    //This is the Input actions function
    public void OnMovement(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    public void OnSlotA(InputAction.CallbackContext context)
    {
        //If button isn't currently being clicked but function got called (prevents 1 extra frame where this is called) unsure if necessary
        if (!context.ReadValueAsButton())
            return;

        //Debug.Log("melee weapon");
        if (honkEntity.primaryEquipped != null)
        {
            honkEntity.primaryEquipped.Use();
        }

        if (playerUI != null)
        {
            playerUI.OnSlotA(context);
        }
    }

    public void OnSlotB(InputAction.CallbackContext context)
    {
        //Debug.Log("ranged weapon");

        if (honkEntity.secondaryEquipped != null)
        {
            honkEntity.secondaryEquipped.Use();
        }

        holdingFireRanged = context.ReadValueAsButton();
        if (playerUI != null)
        {
            playerUI.OnSlotB(context);
        }
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton() || dashTimer > 0.0f)
            return;

        if (context.performed && dashTimer <= 0.0f)
        {
            honkEntity.playerClass.UseAbility();
            dashTimer = dashCooldownDuration;
        }
    }

    public void OnShield(InputAction.CallbackContext context)
    {
        holdingShield = context.ReadValueAsButton();
    }

    public void OnThrowItem(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton())
            return;

        Debug.Log("Throw Item");
    }

    public void OnOpenInventory(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton())
            return;
        if (context.performed)
        {
            if (playerUI != null)
            {
                Debug.Log("OpenInventory");
                playerUI.ToggleInventory();
            }
        }
    }

    public void OnOpenMenu(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton())
            return;

        Debug.Log("OpenMenu");
    }

    void RemapButtonClicked(InputAction actionToRebind)
    {
        //controls.PlayerControls.SlotB.ChangeBinding(0).WithPath(actionToRebind.ToString());
        //controls.PlayerControls.SlotB.ChangeBindingWithPath
    }

    public void OnCameraZoom(InputAction.CallbackContext context)
    {
        //This is awful sorry
        if (myCameraController == null)
        {
            Debug.Log("Camera was null, not anymore");
            myCameraController = GameObject.FindFirstObjectByType<CameraController>();
        }

        myCameraController.ZoomCamera(context.ReadValue<float>() / 2.0f);
    }

    public void OnCameraRotate(InputAction.CallbackContext context)
    {
        //This is awful sorry
        if (myCameraController == null)
        {
            Debug.Log("Camera was null, not anymore");
            myCameraController = GameObject.FindFirstObjectByType<CameraController>();
        }

        myCameraController.RotateAxisY(context.ReadValue<Vector2>().x);
    }

    public void DisableControls()
    {
        controls.PlayerControls.Disable();
        InputUser.onChange -= OnControlsChanged;
    }

    private void OnControlsChanged(InputUser user, InputUserChange change, InputDevice device)
    {

        if (device == null)
        {
            //Debug.Log("ate shit");
            return;
        }
        Debug.Log("Device:" + device + "- change:" + change.ToString());
        //Expanded this to be more specific, as it was setting the type to controller when the controller was removed - FT
        switch (change)
        {
            case InputUserChange.Added:
            case InputUserChange.DeviceRegained:
            case InputUserChange.ControlsChanged:
            case InputUserChange.ControlSchemeChanged:
                if (device.displayName.Contains("Keyboard") || device.displayName.Contains("Mouse"))
                {
                    controllerType = ControllerType.KeyboardMouse;
                }
                else
                {
                    controllerType = ControllerType.Controller;
                }
                break;
            case InputUserChange.Removed:
            case InputUserChange.DeviceLost:
            case InputUserChange.DeviceUnpaired:
                if (device.displayName.Contains("Keyboard") || device.displayName.Contains("Mouse"))
                {
                    controllerType = ControllerType.Controller;
                }
                else
                {
                    controllerType = ControllerType.KeyboardMouse;
                }
                break;
        }
        //This will start working once the other input devices are removed
        //if (device.displayName.Contains("Keyboard") || device.displayName.Contains("Mouse"))
        //{
        //    controllerType = ControllerType.KeyboardMouse;
        //    //Debug.Log(controllerType + " " + device.name);
        //}
        //else
        //{
        //    controllerType = ControllerType.Controller;
        //    //Debug.Log(controllerType + " " + device.name);

        //}
    }
    void RotateRigidbody()
    {
        if (moveVector != Vector3.zero)
        {
            // Grabs the current camera and finds its y-rotation
            float cameraAngle = Camera.main.transform.rotation.eulerAngles.y;
            // Grabs the directional vector based on the player's input
            float moveVectorAngle = Mathf.Atan2(moveVector.x, moveVector.z) * Mathf.Rad2Deg;
            // When input is detected, we rotate the rigidbody so it's facing the camera's forward vector.
            GetComponent<Rigidbody>().transform.rotation = Quaternion.Slerp(GetComponent<Rigidbody>().transform.rotation, Quaternion.Euler(0, cameraAngle, 0), Time.fixedDeltaTime * rotationSpeed);
            // Then we also adjust the rotation of the ranger object via the moveVector
            ranger.transform.rotation = Quaternion.Slerp(ranger.transform.rotation, Quaternion.Euler(0, moveVectorAngle + cameraAngle, 0), Time.fixedDeltaTime * rotationSpeed);

            //Vector3 rotation = moveVector;
            //rigidbody.transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(rotation), Time.fixedDeltaTime * rotationSpeed);
            //transform.Rotate(rotation *  Time.fixedDeltaTime * rotationSpeed);
        }
    }

    void ApplyVelocity()
    {
        Vector3 velocityDiff = playerVelocity - GetComponent<Rigidbody>().linearVelocity;
        GetComponent<Rigidbody>().AddForce(velocityDiff * movementSpeed, ForceMode.VelocityChange);
        RotateRigidbody();
    }

    Vector3 CalcMoveAccel(Vector3 movementVector)
    {
        Vector3 moveAccel = movementVector;
        moveAccel = transform.TransformDirection(moveAccel);
        return moveAccel;
    }

    void SetGroundState(EGroundState state)
    {
        // TODO: add velocity logic later
        switch (state)
        {
            case EGroundState.Ground:
                break;
            case EGroundState.Air:
                break;
            case EGroundState.Disable:
                playerVelocity = Vector3.zero;
                break;
            default:
                Debug.Log("Error: Invalid Ground State");
                Debug.Assert(false);
                break;
        }
        groundState = state;
    }

    //////////////////////////////////////////////////////////
    ///         Interaction & Inventory Handling           ///
    //////////////////////////////////////////////////////////

    //Item Interaction Input Handling. This will be hooked up later once everything else is rewritten as callbacks
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)// Ver. 0.0.29
        {
            bool hasInteracted = context.ReadValueAsButton();
            if (hasInteracted && playerInteractionTrigger.ItemPresent())
            {
           	if (honkEntity.inventory.Add(playerInteractionTrigger.ActiveObject.honkEntity))
                {
                    //Add the item. If it returns true, it was a success. Otherwise, there was no space
                    if (honkEntity.inventory.Add(playerInteractionTrigger.ActiveObject.honkEntity))
                    {
                        Debug.Log("Item " + playerInteractionTrigger.ActiveObject.honkEntity.myDefinition.name + " added to player's inventory");
                        Destroy(PlayerInteractionTrigger.ActiveObject.gameObject);
                        playerInteractionTrigger.ActiveObject.gameObject.SetActive(false);
                    }
                    else
                    {
                        Debug.LogWarning("Player's inventory is full!");
                    }
                }
                else
                {
                    ConsumableDefinition conDef = playerInteractionTrigger.ActiveObject.honkEntity.myDefinition as ConsumableDefinition;
                    //item is consumable...
                    if (conDef != null)
                    {
                        if (conDef.consumableType == ConsumableInstance.E_ConsumableType.Health)
                        {
                            honkEntity.playerInventory.slotHealth.StoreItem(new ConsumableInstance(conDef));
                            Destroy(PlayerInteractionTrigger.ActiveObject.gameObject);
                            playerInteractionTrigger.ActiveObject.gameObject.SetActive(false);
                        }
                        else if (conDef.consumableType == ConsumableInstance.E_ConsumableType.Stamina)
                        {
                            honkEntity.playerInventory.slotStamina.StoreItem(new ConsumableInstance(conDef));
                            Destroy(PlayerInteractionTrigger.ActiveObject.gameObject);
                            playerInteractionTrigger.ActiveObject.gameObject.SetActive(false);
                        }
                    }
                    }
                
                    RefreshItemInteraction(true);
                
            }
            //Ver. 0.0.22
            if (hasInteracted && playerInteractionTrigger.ExitPresent())
            {
                playerInteractionTrigger.exitObject.TriggerEndLevel();
            }
        }
    }

    /* Called by the PlayerInteractionTrigger to tell the player that there is an item to be interacted with
     * -Shows & Hides the UI. This will be replaced by whoever does the UI stuff                            
     * -If the object has been collected or destroyed and needs a manual refresh, set "collected" to true    */
    public void RefreshItemInteraction(bool collected = false)
    {
        if (collected || !playerInteractionTrigger.ItemPresent())
        {
            uiItemPickupCanvas.gameObject.SetActive(false);
        }
        else if (playerInteractionTrigger.ItemPresent())
        {
            uiItemPickupCanvas.gameObject.SetActive(true);
            uiItemText.text = playerInteractionTrigger.ActiveObject.honkEntity.myDefinition.name;
            uiItemIcon.sprite = playerInteractionTrigger.ActiveObject.honkEntity.myDefinition.icon;
        }
        else
        {
            Debug.Log("something very bad has happened");
        }
    }

    /* Ver. 0.0.22: Called by the PlayerInteractionTrigger to tell the player that there is an object to be interacted with
     * -Shows & Hides the UI. This will be replaced by whoever does the UI stuff */
    public void RefreshItemInteraction()
    {
        if (playerInteractionTrigger.ItemPresent())
        {
            uiItemPickupCanvas.gameObject.SetActive(true);
            uiItemText.text = playerInteractionTrigger.ActiveObject.honkEntity.myDefinition.name;
            uiPickupPromt.text = "Press E to Pick Up";
            uiItemIcon.sprite = playerInteractionTrigger.ActiveObject.honkEntity.myDefinition.icon;
        }
        else if (playerInteractionTrigger.ExitPresent())
        {
            uiItemPickupCanvas.gameObject.SetActive(true);
            uiItemText.text = "Exit Level";
            uiPickupPromt.text = "Press E to Exit Level";
        }
        else
        {
            uiItemPickupCanvas.gameObject.SetActive(false);
        }
    }

    //////////////////////////////////////////////////////////
    ///                    Combat Functions                ///
    //////////////////////////////////////////////////////////


    public void OnAttack(WeaponInstance activeWeapon)
    {
        Vector3 playerForward = Camera.main.transform.TransformDirection(moveVector);
    }

    public bool CheckWeaponParameters()
    {
        try
        {
            //WeaponInstance weaponInstance = new WeaponInstance(instance.Definition as WeaponDefinition, instance.Definition as WeaponDefinition);
            WeaponDefinition attackThing = honkEntity.playerInventory.slotA.StoredItem().myDefinition as WeaponDefinition;
        }
        catch
        {
            Debug.Log("Weapon Param Invalid");
            return false;
        }

        return true;
    }

    public void TriggerParryAttack(DamageData data)
    {
        //So currently, this does a spherecast to push whatever enemy is infront of you away, though once the whole damage log thing is implemented, it should be updated to use that. -FT
        //push enemy back a bit

        Vector3 playerForward = ranger.transform.forward;
        playerForward.y = 0;
        Debug.DrawLine(ranger.transform.position, ranger.transform.position + playerForward, Color.red, 5.0f);
        Ray r = new Ray(transform.position, playerForward);
        foreach (RaycastHit hit in Physics.SphereCastAll(r, 2.0f, 2.0f))
        {
            if (hit.collider != null)
            {
                GameObject hitObject = hit.collider.gameObject;
                EnemyInstance enemy;
                try
                {
                    if (hitObject.TryGetComponent<EnemyInstance>(out enemy))
                    {
                        Debug.Log("Get Parried Bozo");
                        hitObject.GetComponent<Rigidbody>().AddForce(playerForward * 1000.0f);
                        enemy.ReceiveAttack(data.CreateCopy());
                    }
                }
                catch
                {
                    return;
                }
            }
        }
    }

    public void OnUseHealthConsumable(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Attempted to use health consumable");
            if (honkEntity.playerInventory.slotHealth?.stackSize > 0)
            {
                //ConsumableInstance item = (ConsumableInstance) honkEntity.playerInventory.slotHealth?.StoredItem();
                ConsumableInstance item = honkEntity.playerInventory.slotHealth?.StoredItem() as ConsumableInstance;
                item.SetOwner(this.gameObject);
                item.Use(item.Owner);
                honkEntity.playerInventory.slotHealth?.RemoveItem(false);
            }
            else
            {
                Debug.Log("But player has none");
            }
        }
    }

    public void OnUseStaminaConsumable(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Attempted to use stamina consumable");
            if (honkEntity.playerInventory.slotStamina?.stackSize > 0)
            {
                ConsumableInstance con = (ConsumableInstance) honkEntity.playerInventory.slotStamina?.StoredItem();

                con.Use(); 
                honkEntity.playerInventory.slotStamina?.RemoveItem(false);
            }
            else
            {
                Debug.Log("But player has none");
            }
        }
    }
#if UNITY_EDITOR
    //////////////////////////////////////////////////////////
    ///                    Custom Inspector                ///
    //////////////////////////////////////////////////////////
    [CustomEditor(typeof(PlayerObject))]
    public class PlayerObjectInspector : Editor
    {
        private SerializedProperty serializedPlayerInventory;
        private void OnEnable()
        {
            serializedPlayerInventory = serializedObject.FindProperty("playerInventory");
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            PlayerObject myPlayer = target as PlayerObject;

            serializedObject.Update();

            //Variable reused as the label for each GUI element
            string label = "";

            //Player configuration stuff which gets drawn whenever
            EditorGUILayout.LabelField("Player Configuration", editorStyles.headerTwo);

            //Set the player's movement speed by inspector
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Movement Speed: ");
            myPlayer.movementSpeed = EditorGUILayout.Slider(myPlayer.movementSpeed, 0.0f, 25.0f);
            EditorGUILayout.EndHorizontal();

            //Set the player's rotation speed by inspector
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Rotation Speed: ");
            myPlayer.rotationSpeed = EditorGUILayout.Slider(myPlayer.rotationSpeed, 0.0f, 25.0f);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            EditorGUILayout.LabelField("Runtime Info", editorStyles.headerTwo);

            //Only bother drawing the debug stuff when the editor is running
            if (EditorApplication.isPlaying || EditorApplication.isPaused)
            {
                EditorGUILayout.LabelField("The Debugginator", EditorStyles.editorStyles.headerOne);

                //Show the active object in the Inspector at runtime
                EditorGUILayout.LabelField("Item Interaction", EditorStyles.editorStyles.headerTwo);

                if (myPlayer.PlayerInteractionTrigger.ItemPresent())
                {
                    label = "Active Object: " + myPlayer.PlayerInteractionTrigger.ActiveObject.honkEntity.myDefinition.name;
                    EditorGUILayout.LabelField(label);

                    Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(100));
                    GUI.DrawTexture(rect, AssetPreview.GetAssetPreview(myPlayer.PlayerInteractionTrigger.ActiveObject.honkEntity.myDefinition.icon), ScaleMode.ScaleToFit);
                }
                else
                {
                    EditorGUILayout.LabelField("No active object", EditorStyles.editorStyles.italic);
                }

                EditorGUILayout.LabelField("Inventory", EditorStyles.editorStyles.headerTwo);

                for (int x = 0; x < myPlayer.honkEntity.inventory.Contents.Count; x++)
                {
                    if (myPlayer.honkEntity.inventory.Contents[x].StoredItem() != null)
                    {
                        GUILayout.Label("Inventory Slot " + x.ToString() + ": " + myPlayer.honkEntity.inventory.Contents[x].StoredItem().myDefinition.name);
                    }
                    else
                    {
                        GUILayout.Label("Inventory Slot " + x.ToString() + ": Empty");
                    }
                }

                //Show item slots A and B
                EditorGUILayout.BeginHorizontal();

                //Item Slot A
                EditorGUILayout.BeginVertical();
                EditorGUILayout.LabelField("Slot A", editorStyles.bold, GUILayout.Width(50));
                if (myPlayer.honkEntity.playerInventory.slotA.isOccupied())
                {
                    GUILayout.Label(myPlayer.honkEntity.playerInventory.slotA.StoredItem().myDefinition.name);
                    Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(100));
                    GUI.DrawTexture(rect, AssetPreview.GetAssetPreview(myPlayer.honkEntity.playerInventory.slotA.StoredItem().myDefinition.icon), ScaleMode.ScaleToFit);
                }
                else
                {
                    EditorGUILayout.LabelField("Nada!", editorStyles.italic, GUILayout.Width(200));
                }
                EditorGUILayout.EndVertical();

                //Item Slot B
                EditorGUILayout.BeginVertical();

                EditorGUILayout.LabelField("Slot B", editorStyles.bold, GUILayout.Width(50));
                if (myPlayer.honkEntity.playerInventory.slotB.isOccupied())
                {
                    EditorGUILayout.LabelField(myPlayer.honkEntity.playerInventory.slotB.StoredItem().myDefinition.name, GUILayout.Width(200));
                    Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(100));
                    GUI.DrawTexture(rect, AssetPreview.GetAssetPreview(myPlayer.honkEntity.playerInventory.slotB.StoredItem().myDefinition.icon), ScaleMode.ScaleToFit);
                }
                else
                {
                    EditorGUILayout.LabelField("Nada!", editorStyles.italic, GUILayout.Width(200));
                }
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndHorizontal();
            }
            else
            {
                EditorGUILayout.HelpBox("Debugging info will be displayed here at runtme", MessageType.Info);
            }

            //Redraw the inspector at runtime each frame
            if (EditorApplication.isPlaying)
            {
                Repaint();
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
#endif
}