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

// Ver 0.0.34: 14/10/2025: Patrick McLaren
// + Removed all references to dash and implimented them in PlayerClass.cs
// + Fixed bug with PlayerForwardVector sometimes not facing the direction of the player

// Ver 0.0.35: 14/10/2025: Michael Vogl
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
//
// Ver 0.1.6: 26/10/2025: Michael Vogl
// +Added dashDistance to make the dash class work after merge
// +Removed all sorts of Dash Class stuff that was duplicated or throwing errors
//
// Ver 0.1.6: 27/10/2025: Felix Turgeon
// -Moved TriggerParryAttack to PlayerClass script
// +Added LateUpdate function to handle updating entity stats
//
// Ver 0.1.7: 27/10/2025: Daniel Azevedo
// + Moved all dash stuff into dash class
// - Removed air movement code
// - Removed GetComponents called in Update
//
// Ver 0.1.7: 30/10/2025: Felix Turgeon
// +Replaced temporary interaction UI with a proper system
//
// Ver 0.1.8: 30/10/2025: Daniel Azevedo
// + Added support for aiming and player rotating to click and right stick inputs
//
// Ver 0.1.9: 02/11/2025: Felix Turgeon
// +Restricted controlling player when inventory is open
//
// Ver 0.1.10 02/11/2025 Daniel Azevedo
// + Added right mouse button support for rotating as well
//
// Ver 0.1.11: 03/11/2025: Felix Turgeon
// +Added check to equip what's in slotA at spawn if it's occupied
//
// Ver 0.1.12: 04/11/2025: Patrick McLaren
// + Added audio source and listener for player SFX
//
// Ver 0.1.13: 06/11/2025: Thomas Rozon
// + Now assigning honkEntity
//
// Ver 0.1.13: 30/10/2025: Daniel Azevedo
// +Merged RefreshItemInteraction functions into one
// +Refactored RefreshItemInteraction function so that it's not one nested if statement
// +Removed nested if statements and refactored OnInteract()
// +Fixed item duplication glitch when collecting items
//
// Ver 0.1.14: 03/11/2025: Felix Turgeon
// +Added call to SetPrimaryEquipped if something is in slot A
//
//
// Ver 0.1.15: 04/11/2025: Felix Turgeon
// +Added call to open pause menu when escape is pressed (or exit the game if the ui isn't accessible)
//
// Ver 0.1.16: 08/11/2025: Filipe Botelho
// + moved moveVector from update to fixedupdate to match camera fixedupdate
//
//
// Ver 0.1.17: 23/11/2025: Samuel Hogan
// + added InstantRotateToFacePosition function for auto attack purposes
//
// Ver. 0.1.18: 25/11/2025: Samuel Hogan
// + Moved OnSlotA attack functionality to new UsePrimaryWeapon() public void function, should only have fromButton bool argument set to true if called from player input through OnSlotA()
//
// Ver 0.1.19: 08/11/2025: Felix Turgeon
// +Restricted movement when menu is open
//
// Ver 0.1.20: 13/11/2025: Felix Turgeon
// +Updated ui related input functions
//
// Ver 0.1.19: 20/11/2025: Felix Turgeon
// -Removed call to quit application if ui does not exist, as it's causing issues
//
// Ver 0.1.21: 24/11/2025: Felix Turgeon
// +Added call to disable controls when player is destroyed
//
// Ver 0.1.22: 24/11/2025: Patrick McLaren
// + Updated movement system so that the player does not move in the air
//
// Ver 0.1.22: 24/11/2025: Michael Vogl
// + Removed primaryEquipped and secondaryEquipped since they seemd like redundant references to SlotA and SlotB
//
// Ver 0.1.23: 29/11/2025: Felix Turgeon
// +Updated ui related input functions
// Ver 0.1.24: 27/11/2025: Daniel Azevedo
// + Added player health/stamina regeneration and hooked up the player's stats
//
// Ver 0.1.25: 02/12/2025: Thomas Rozon
// + Added an event call to stop GroundItem effect
//
// Ver 0.1.26: 06/12/2025: Thomas Rozon
// + Changed isLerp to isDropped
//
// Ver 0.1.27: 16/01/2026: Daniel Azevedo
// + Commented out slot B and added a way to zoom camera on controller
//
// Ver. 0.1.28: 26/01/2026: Samuel Hogan
// + Added OnThrowItem() functionality
//
// Ver 0.1.29: 26/01/2026: Michael Vogl
// + Made the PlayerObject a singleton so that it can be used to run coroutines for weapons
//
// Ver 0.1.30: 27/01/2026: Filipe Botelho
// + added animator manager and all required variables and methods for animation

// Ver 0.1.31: 27/01/2026: Filipe Botelho
// + added animator manager and all required variables and methods for animation
//
// Ver 0.1.32: 27/01/2026: Felix Turgeon
// -Moved player input handling to new file named 'PlayerInputManager'
//
// Ver 0.1.33: 01/02/2026: Daniel Azevedo
// + Added skip for cinematic camera 
// + Fixed bug where player rotation was being done twice
//
// Ver 0.1.34: 02/02/2026: Michael Vogl
// + Added variables to store whether or not the fire button was held
// + Weapons now drain by real stamina cost

// Ver 0.1.35: 02/02/2026: Felix Turgeon
// +Refactored logic for picking up consumables
//
// Ver 0.1.36: 04/02/2026: Felix Turgeon
// +Fixed merge conflicts
//
// Ver. 0.1.37: 05/02/2026: Samuel Hogan
// + Implemented and refined player orientation being based on WASD keyboard inputs
// + Balanced orientation priority between keyboard and mouse inputs, still to test
//
// Ver. 0.1.38: 08/02/2026: Samuel Hogan
// + Modified direction facing:
//      + Player will face the direction of their attack for the duration of their attack
//      + Player will return to input direction once attack ends if they are moving
//      + Player will face the mouse if the mouse is moving
//      + When the camera rotates, the player will rotate so that their direciton will match with keyboard input relative to camera angle
//      + Player will use abilities (ie: dash) in the direction of their movement, unless they are stationary, in which case they will go based on the mouse position
//
// Ver 0.1.39: 08/02/2026: Felix Turgeon
// +Updated interaction ui to show weapon information
// Ver 0.1.40: 12/02/2026: Daniel Azevedo
// +Added shield
// - Removed mentions of different classes 
//
// Ver. 0.1.41: 11/02/2026: Filipe Botelho
// + added interaction for ConsumableInstance.E_ConsumableType.GooseScroll
//
// Ver. 0.1.41: 11/02/2026: Filipe Botelho
// + added interaction for GooseShrine
//
// Ver 0.1.42: 13/02/2026: Felix Turgeon
// -removed usings that broke build
//
// Ver 0.1.43: 15/02/2026: Felix Turgeon
// +Added inventory popup when picking up a weapon
//
// Ver 0.1.44: 16/02/2026: Felix Turgeon
//+Moved call to setup player ui to end of init
//
// Ver 0.1.45: 19/02/2026: Daniel Azevedo
//+ Added on swap slot a/b function
//
// Ver 0.1.46: 02/20/2026: Michael Vogl
// + Added call to reset fire hold time when the input is released
// + Removed logic excluding input action phases other than Started so that we can release buttons
// Ver 0.1.46: 22/02/2026: Felix Turgeon
//+Added player picked up item event for when the player picks up an item
//
// Ver. 0.1.47: 26/02/2026: Samuel Hogan
// + Added a check to ensure the held weapon is in the Resting EWeaponState to attack
// + Moved check for if player is holding Shield to before checks for SlotA having a weapon so player can parry even with no weapon equipped
//
// Ver 0.1.48: 27/02/2025: Daniel Azevedo
// + Added tutorial support
// - Removed old tutorial calls
//
// Ver. 0.1.48: 11/03/2026: Samuel Hogan
// + Added true arg to EquipItem() calls in Init()
//
// Ver 0.1.48: 11/03/2026: Felix Turgeon
// + Minor changes to how the task list is initialized

// Ver 0.1.49: 17/03/2026: Felix Turgeon
// + Updated dash to fix bugs with previous implementation
// + Updated movement to keep player on ground
// + Simplified FixedUpdate to improve performance

//
// Ver 0.1.50: 18/03/2026: Daniel Azevedo
// + UPDATED MOVEMENT -> player will only update on ground for layers tagged ground (this will prevent the player from stepping up on broken fractured objects)
//
// Ver 0.1.51: 19/03/2025: Patrick McLaren
// + Moved item swapping out of the callback function so it can be called by GameUIController.cs

// Ver 0.1.52: 22/03/2026: Felix Turgeon
// + Updated movement to fix issue where player was sliding when they have no velocity
//
// Ver 0.1.53: 23/03/2026: Felix Turgeon
// + Uncommented call to drain stamina on weapon use. (Why was it commented out in the first place?)
// + Added call to show inventory full message when trying to pick up an item with a full inventory
//
// Ver 0.1.54: 30/03/2026: Michael Vogl
// + Added audio calls for player-object interactions
//
// Ver. 0.1.55: 30/03/2026: Samuel Hogan
// + Updated such that the player will face the mouse when it moves, but prioritized the movement input, unless they are attacking or shielding.
// + Added check for if the player is attacking from auto attack to use that direction instead of the mouse position
// + Added autoAimIsOn public bool to prevent self from rotating to mouse position when auto aim is on

//
// Ver  0.1.55: 03/04/2026: Felix Turgeon
// +Added stun effect over player head
//
// Ver. 0.1.56: 06/04/2026: Samuel Hogan
// + Weapons are no longer being equipped as start items
//

using EditorStyles;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;
using static TutorialManager;
using ItemsGeneric;
using AudioEnums;
using Unity.VisualScripting;

public class PlayerObject : HonkObject
{
    // DEBUGGING //
    public WeaponDefinition DEBUG_GoosecaliburDef;


    ///                 Base Class Overrides            ///
    //Automatically cast honkEntity as a PlayerInstance
    public new PlayerInstance honkEntity
    {
        get => (PlayerInstance)base.honkEntity;
        set => base.honkEntity = value;
    }

    public static PlayerObject playerObjectInstance;

    //Holdable buttons
    private bool holdingShield;
    [SerializeField] private bool holdingFire;
    [SerializeField] private bool holdFireReleased;
    public bool HoldFireReleased { get { return holdFireReleased; } }
    public bool HoldingFire { get { return holdingFire; } }
    public float holdFireTime;
    public float heldFireTime;

    public bool autoAimIsOn = false;

    private bool DebugCameraMovement = false;

    //Enum to store current input method
    public enum ControllerType
    {
        KeyboardMouse,
        Controller
    }

    ///             Variables - Movement                ///

    //Movement-adjacent components
    [HideInInspector] public CapsuleCollider CapsuleCollider;

    // Ground Movement Variables
    public Vector3 GroundNormal { get; private set; }
    [System.Serializable]
    public struct MovementVariables
    {
        [SerializeField] public float GroundMoveAccel;//= 10.0f
        [SerializeField] public float GroundMaxSpeed;//= 100.0f
        [SerializeField] public float GroundStopEaseSpeed;// = 10.0f
        [SerializeField] public float CheckForGroundRad;// =  0.5f
        [SerializeField] public float GroundResOverlap;// = 0.05f
        [SerializeField] public float GroundCheckStartOffsetY;// = 0.5f
        [SerializeField] public float MinAllowedSurfaceAngle;// = 45.0f
    }

    public MovementVariables movementVariables = new MovementVariables();
    [SerializeField] private bool IsInAir = false;

    //Rigidbody
    private Rigidbody playerRigidbody;

    //Player Class Definition
    public PlayerClassDefinition classScript;

    //Inputs
    public Vector2 MovementInput { get { return movementInput; } }
    private Vector2 movementInput;

    private Vector3 controllerAim;

    private Vector3 dirToFace = Vector3.zero;
    private bool allowPointFacing = true;
    //public bool reorientAfterAttack = false;

    ///             Variables - Stat Interactions        ///

    //Speed Variables
    private float movementSpeed = 5.0f;
    private float rotationSpeed = 5.0f;

    [SerializeField] public Vector3 moveVector;
    [SerializeField] public Vector3 playerVelocity;
    private float centerHeight;

    //Every x seconds HPRegen function is called
    private const float TimeToRegenHp = 10.0f;
    private const float TimeToRegenStamina = 0.75f;
    private const float TimeAttackCooldown = 0.2f;

    private float hpRegenTimer = TimeToRegenHp;
    private float staminaRegenTimer = TimeToRegenStamina;
    private float attackSpeedTimer = 0.0f;

    ///             Variables - Item Interaction        ///

    //Item Interaction
    private PlayerInteractionTrigger playerInteractionTrigger;
    public PlayerInteractionTrigger PlayerInteractionTrigger { get { return playerInteractionTrigger; } set { playerInteractionTrigger = value; } }
    public Shield shield;
    public WeaponDefinition startingWeapon;
    [HideInInspector] public Hand playerHand;
    [HideInInspector] public Offhand playerOffhand;
    [HideInInspector] public ItemObject heldItem;

    //Visual Effects Player Interaction
    private const int maxNumVFXConectorsPerLevel = 10;
    VFXConnector[] vfxConnectors = new VFXConnector[maxNumVFXConectorsPerLevel];
    VFXConnector vfxConnector;
    private Transform VFXTransform;

    public float Stamina { get { return honkEntity.entityStats.stamina; } }

    private float speedPercentage = 1.0f;

    ///                 Variables - UI                  ///
    [HideInInspector] public GameUIController playerUI;
    [HideInInspector] public InteractionUIController InteractionUI;
    [HideInInspector] public TutorialUI tutorialUI;


    ///                 Variables - Camera              ///
    [HideInInspector] public CameraController myCameraController;

    ///                 Variables - Audio               ///
    [HideInInspector] public AudioSource playerAudioSource;
    private AudioLookupData stepSound;

    ///                 Variables - Animation           ///
    // Ver 0.1.28
    Animator myAnimator;
    const int UPPER_BODY_LAYER = 0;
    const int LOWER_BODY_LAYER = 1;

    ///                 Variables - Dash V2             ///
    protected bool DashActive;
    protected Vector3 DashDirection;
    protected float DashInitialBurstDurationTimer;
    protected float DashInitialBurstDuration = 0.1f;
    protected float DashInitialBurstStrength = 7.0f;
    protected float DashSustainedSprintStrength = 1.75f;
    protected float DashSustainedSprintStaminaUseTimer = 1.0f;
    protected float DashSustainedSprintStaminaUseInterval = 0.25f;

    protected float targetPlayerY;

    public bool IgnoreMovement = false;
    ///////////////////////////////////////////////////////
    ///                 Initialization                  ///
    ///////////////////////////////////////////////////////

    public void Init(PlayerInstance instance)
    {
        base.Init(instance);
        //get animator and init Animator manager Ver 0.1.28
        if (this.TryGetComponent<Animator>(out myAnimator))
        {
            InitAnimatorManager(EAnimation.Idle1, myAnimator, DefaultAnimation);
            OverrideAnimatorController(honkEntity.myDefinition.AnimatorOverride);
        }

        //Find VFX connectors

        vfxConnectors = FindObjectsByType<VFXConnector>(FindObjectsSortMode.None);

        foreach (VFXConnector connect in vfxConnectors)
        {
            if (connect != null)
            {
                connect.Init(this);
            }
        }

        //Connect this PlayerObject to the PlayerInstance and vice versa
        this.honkEntity = instance;
        honkEntity.honkObject = this;

        //Tell the UI that the player has spawned
        playerUI = GameObject.FindFirstObjectByType<GameUIController>();

        InteractionUI = GameObject.FindFirstObjectByType<InteractionUIController>();

        //GetComponents in the world
        playerRigidbody = GetComponent<Rigidbody>();
        CapsuleCollider = GetComponent<CapsuleCollider>();
        myCameraController = GameObject.FindFirstObjectByType<CameraController>();
        playerHand = gameObject.GetComponentInChildren<Hand>();
        playerOffhand = gameObject.GetComponentInChildren<Offhand>();
        playerInteractionTrigger = gameObject.GetComponentInChildren<PlayerInteractionTrigger>();
        playerAudioSource = GetComponent<AudioSource>();
        honkEntity.hitEffect = GetComponent<VisualEffect>();

        //Initialize everything
        honkEntity.inventory.Init(this.honkEntity);
        playerVelocity = Vector3.zero;
        PlayerInteractionTrigger.myPlayer = this;
        controllerAim = Vector3.zero;
        playerHand.honkEntity = this.honkEntity;


        if (honkEntity.playerClass == null)
            honkEntity.playerClass = new PlayerClass(this);


        honkEntity.playerClass.Init(this);
        //equip weapons if stored
        if (honkEntity.playerInventory.slotA.isOccupied())
        {
            honkEntity.playerInventory.slotA.EquipItem(playerHand, false, playerOffhand);
        }
        else if (honkEntity.playerInventory.slotB.isOccupied())
        {
            honkEntity.playerInventory.slotB.EquipItem(playerHand, false, playerOffhand);
        }

        PlayerObject.playerObjectInstance = this;
        honkEntity.InitTaskList();
        playerUI?.OnPlayerSpawned();
        UpdateGroundInfo();
        transform.position = new Vector3(transform.position.x, targetPlayerY, transform.position.z);
        VFXTransform = transform.Find("OverheadVFXTransform");

        //Get step sound per biome
        stepSound = AudioManager.AudioInstance.GetStepSoundPerBiome(EAudioEntity.Player);
    }

    ///////////////////////////////////////////////////////
    ///           Update (Three Different Kinds)        ///
    ///////////////////////////////////////////////////////

    public override void Update()
    {
        base.Update();
        honkEntity.playerClass.Update();
        CheckUpperBodyAnimation();
        CheckLowerBodyAnimation();
        if (honkEntity.playerInventory.slotA.isOccupied()) honkEntity.playerInventory.slotA.StoredItem().UpdateItem();
        if (honkEntity.playerInventory.slotB.isOccupied()) honkEntity.playerInventory.slotB.StoredItem().UpdateItem();



        CallHoldableButtonActions();

        if (honkEntity?.EntityStats().health <= 0)
        {
            honkEntity.Die();
        }

        UpdatePlayerPosVFX();

        //Regen / Cooldowns

        HealthRegen();
        if (!honkEntity.playerClass.ShieldActive && !DashActive)
            StaminaRegen();

        // if an attack is happening
        if (attackSpeedTimer > 0)
        {
            // tick down the attack
            attackSpeedTimer -= Time.fixedDeltaTime;

            // if an attack has ended
            if (attackSpeedTimer <= 0)
            {
                // get the player character to face the direction they are moving if they are still moving, else face attack direction
                UpdateFacing(false, movementInput);
            }
        }
        else if (honkEntity.playerClass.ShieldActive)
        {
            UpdateFacing(true);
        }

        transform.position = new Vector3(transform.position.x, targetPlayerY, transform.position.z);
        RotateRigidbody();
        if (playerRigidbody.linearVelocity.magnitude < 0.1f)
        {
            playerVelocity = Vector3.zero;
            playerRigidbody.linearVelocity = playerVelocity;
            //INSERT AUDIO MOVEMENT SOUND PLAY SOUND EFFECT PLAY MOVE MOVEMENT SOUND HERE (seo'd)
        }




    }

    // FixedUpdate is used to avoid speed being tied to framerate
    void FixedUpdate()
    {
        //if (myCameraController == null)
        //    myCameraController = GameObject.FindFirstObjectByType<CameraController>();
        playerVelocity = playerRigidbody.linearVelocity;

        //if (DebugCameraMovement)
            

        UpdateGroundInfo();

        // Check Ground Info
        if (!IsStaggered && !DashActive && moveVector.magnitude > MathUtils.CompareEpsilon && !IgnoreMovement)
        {
            MoveRigidbodyOnGround();
        }
        if (DashActive)
        {
            if (DashInitialBurstDurationTimer > 0.0f)
            {
                DashInitialBurstDurationTimer -= Time.fixedDeltaTime;
                DashStartingBurst();
                if (DashInitialBurstDurationTimer <= 0.0f)
                {
                    int playerLayer = LayerMask.NameToLayer("Player");
                    int EnemyLayer = LayerMask.NameToLayer("Enemy");
                    Physics.IgnoreLayerCollision(playerLayer, EnemyLayer, false);
                }
            }
            else
            {
                DashSustainedSprint();
            }
        }


    }

    public override void LateUpdate()
    {
        base.LateUpdate();
        holdFireReleased = false;
    }

    //////////////////////////////////////////////////////////
    ///                       Movement                     ///
    //////////////////////////////////////////////////////////
    void UpdateGroundInfo()
    {
        // Sets the ground variables to their default state
        GroundNormal.Set(0.0f, 0.0f, 1.0f);

        // We start creating a raycast
        centerHeight = transform.position.y;

        Vector3 rayStart = transform.position;
        rayStart.y += movementVariables.GroundCheckStartOffsetY;

        float rayDist = 5.0f;
        RaycastHit groundHitInfo = new RaycastHit();

        int layerMask = LayerMask.GetMask("Ground");

        bool hit = Physics.Raycast(rayStart, Vector3.down, out groundHitInfo, rayDist, layerMask);

        bool validGroundFound = false;

        if (hit)
        {
            float surfaceAngle = MathUtils.CalcVerticalAngle(groundHitInfo.normal);
            //if (surfaceAngle >= movementVariables.MinAllowedSurfaceAngle && groundHitInfo.distance > 0.0f)
            if (groundHitInfo.distance > 0.0f)
            {
                validGroundFound = true;
            }
        }

        IsInAir = !validGroundFound;
        if (validGroundFound)
        {
            Vector3 bottomAtHitPoint = MathUtils.ProjectToBottomOfCapsule(
                groundHitInfo.point,
                transform.position,
                CapsuleCollider.height / 2,
                movementVariables.CheckForGroundRad);


            float stepUpAmount = groundHitInfo.point.y - bottomAtHitPoint.y;
            centerHeight += stepUpAmount - movementVariables.GroundResOverlap;
            GroundNormal = groundHitInfo.normal;

            targetPlayerY = centerHeight + 0.05f;
        }
    }

    void MoveRigidbodyOnGround()
    {
        if (moveVector.sqrMagnitude > MathUtils.CompareEpsilon && !IsInAir)
        {
            // Find the angle based on the ground's normal vector, and change velocity accordingly.
            Vector3 localVelocity = playerVelocity;
            Vector3 moveAccel = CalcMoveAccel(moveVector);

            Vector3 groundTangent = moveAccel - Vector3.Project(moveAccel, GroundNormal);
            groundTangent.Normalize();
            moveAccel = groundTangent;

            Vector3 velAlongMoveDir = Vector3.Project(localVelocity, moveAccel);

            if (Vector3.Dot(velAlongMoveDir, moveAccel) > 0.0f)
            {
                localVelocity = MathUtils.LerpTo(movementVariables.GroundStopEaseSpeed, localVelocity, velAlongMoveDir, Time.fixedDeltaTime);
            }
            else
            {
                localVelocity = MathUtils.LerpTo(movementVariables.GroundStopEaseSpeed, localVelocity, Vector3.zero, Time.fixedDeltaTime);
            }

            moveAccel *= movementVariables.GroundMoveAccel;
            localVelocity += moveAccel * speedPercentage * Time.fixedDeltaTime;
            localVelocity = Vector3.ClampMagnitude(localVelocity, movementVariables.GroundMaxSpeed);
            playerVelocity = localVelocity;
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

        if (holdingFire)
        {
            holdFireTime += Time.deltaTime;
        }
    }

    //This is the Input actions function
    public void OnMovement(InputAction.CallbackContext context)
    {
        if (playerUI?.IsInventoryOpen == true || IsInAir || IgnoreMovement)
        {
            movementInput = Vector2.zero;
            return;
        }

        movementInput = context.ReadValue<Vector2>();
        moveVector = new Vector3(MovementInput.x, 0, MovementInput.y);

        // if player is not in an attack or dashing
        if (attackSpeedTimer <= 0 && !DashActive /*&& honkEntity.playerClass.ShieldActive == false*/)
        {
            // if shielding
            if (honkEntity.playerClass.ShieldActive)
            {
                // face the mouse
                UpdateFacing(true);
            }
            else
            {
                // face the direction they are moving
                UpdateFacing(false, movementInput);
            }
        }

        //Skip camera animation
        SetCameraFollowPlayer();
    }

    public void OnSlotA(InputAction.CallbackContext context, bool isAutoAttack = false, Vector3? directionToFace = null)
    {
        if (context.phase == InputActionPhase.Started)
        {
            holdingFire = true;
        }

        if (context.phase == InputActionPhase.Canceled && holdingFire)
        {
            ResetWeaponChargeTimer();
            holdFireReleased = true;
            //return;
        }


        if (context.performed || isAutoAttack)
        {
            //If button isn't currently being clicked but function got called (prevents 1 extra frame where this is called) unsure if necessary
            if (honkEntity.entityStats.stamina <= 10 || attackSpeedTimer > 0.0f) //Replace 10 with weapon stamina
                return;

            //prevent attack if staggered
            if (IsStaggered) return;

            //Use Parry if Shield is up
            if (honkEntity.playerClass.ShieldActive)
            {
                honkEntity.playerClass.UseParry();
                return;
            }
            if (DashActive)
            {
                StopDash();
            }

            //Prevent the player from attacking while the inventory is open
            if (playerUI?.IsInventoryOpen == true) return;

            //Prevent a null item slot from being used
            if (honkEntity.playerInventory.slotA == null) return;

            //Prevent an item that has no honk object from being used
            if (honkEntity.playerInventory.slotA.StoredItem() == null) return;
            // setting a temp object for better debugging
            HonkObject tempObject = honkEntity.playerInventory.slotA.StoredItem().honkObject;
            if (tempObject == null)
            {
                return;
            }


            //We're no longer holding the fire button for button-holding weapons
            //if (context.phase == InputActionPhase.Canceled && holdingFire)
            //{
            //    holdingFire = false;
            //    holdFireReleased = true;
            //    heldFireTime = holdFireTime;
            //    holdFireTime = 0;
            //    //Debug.LogError(heldFireTime + "t" + " | " + holdFireTime);
            //    return;
            //}

            //Rough implementation of held buttons

            switch (honkEntity.playerInventory.slotA.StoredItem().itemType)
            {
                case ItemsGeneric.EItemType.Weapon:

                    //Rough implementation of held buttons

                    // check if weapon is ready to be used
                    EWeaponState state = (honkEntity.playerInventory.slotA.StoredItem() as WeaponInstance).WeaponState();
                    string weaponName = honkEntity.playerInventory.slotA.StoredItem().honkObject.name;
                    if ((honkEntity.playerInventory.slotA.StoredItem() as WeaponInstance).WeaponState() != EWeaponState.Resting) return;

                    if (isAutoAttack == false && autoAimIsOn == false)
                    {
                        InstantRotateToFacePosition(GetMousePointPosition());
                    }
                    else if (isAutoAttack && autoAimIsOn)
                    {
                        InstantRotateToFacePosition(directionToFace.Value);
                    }

                    (honkEntity.playerInventory.slotA.StoredItem() as WeaponInstance).Use();
                    //Stamina Handler - reset regen timer to max so stamina won't regen after using an attack
                    staminaRegenTimer = TimeToRegenStamina;

                    //Removed Attackspeed stat for now
                    attackSpeedTimer = TimeAttackCooldown;   //TimeAttackCooldown * (honkEntity.entityStats.attackSpeed / honkEntity.entityStats.ScalarDivider);
                    DrainStamina((honkEntity.playerInventory.slotA.StoredItem().Definition as WeaponDefinition).attackStaminaCost);
                    break;
                case ItemsGeneric.EItemType.Consumable:
                    (honkEntity.playerInventory.slotA.StoredItem() as ConsumableInstance).Use();
                    break;
                case ItemsGeneric.EItemType.Generic:
                    honkEntity.playerInventory.slotA.StoredItem().Use();
                    break;
                case ItemsGeneric.EItemType.None:
                    break;
            }
        }
        if (playerUI != null && PlayerInputManager.Instance.controllerType != ControllerType.KeyboardMouse)
        {
            playerUI.OnSlotA(context);
        }

        if (!playerUI)
            return;

        playerUI.OnSlotA(context);
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (playerUI?.IsInventoryOpen == true
            || !context.ReadValueAsButton()
            || IsStaggered                  // ensure player can't use ability while staggered
            || attackSpeedTimer > 0         // ensure player isn't attacking while using ability
            || IgnoreMovement)
        {
            //honkEntity.playerClass.EndDash();
            StopDash();
            return;
        }

        if (context.performed && !DashActive)
        {
            InstantRotateToFaceInput();
            StartDash();
        }

        //Skip camera animation
        SetCameraFollowPlayer();
    }
    public void StartDash(float OverrideDashInitialBurstDuration = -1.0f)
    {
        if (honkEntity.entityStats.stamina >= honkEntity.playerClass.dashStaminaDrain)
        {
            DrainStamina(honkEntity.playerClass.dashStaminaDrain);

            DashActive = true;
            DashInitialBurstDurationTimer = DashInitialBurstDuration;
            DashSustainedSprintStaminaUseTimer = DashSustainedSprintStaminaUseInterval;
            if (movementInput.sqrMagnitude > MathUtils.CompareEpsilon)
            {
                DashDirection = new Vector3(movementInput.x, 0, movementInput.y);
                DashDirection = CalcMoveAccel(DashDirection);
                UpdateFacing(false, movementInput);

            }
            else
            {
                DashDirection = transform.forward;
            }

            int playerLayer = LayerMask.NameToLayer("Player");
            int EnemyLayer = LayerMask.NameToLayer("Enemy");
            Physics.IgnoreLayerCollision(playerLayer, EnemyLayer, true);
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Dash));
        }
    }
    public void StopDash()
    {
        DashActive = false;
        int playerLayer = LayerMask.NameToLayer("Player");
        int EnemyLayer = LayerMask.NameToLayer("Enemy");
        Physics.IgnoreLayerCollision(playerLayer, EnemyLayer, false);
    }
    protected void DashStartingBurst()
    {
        if (DashDirection.sqrMagnitude > MathUtils.CompareEpsilon)
        {
            Vector3 localVelocity = playerRigidbody.linearVelocity;
            Vector3 moveAccel = DashDirection;

            Vector3 groundTangent = moveAccel - Vector3.Project(moveAccel, GroundNormal);
            groundTangent.Normalize();
            moveAccel = groundTangent;

            Vector3 velAlongMoveDir = Vector3.Project(localVelocity, moveAccel);

            if (Vector3.Dot(velAlongMoveDir, moveAccel) > 0.0f)
            {
                localVelocity = MathUtils.LerpTo(movementVariables.GroundStopEaseSpeed, localVelocity, velAlongMoveDir, Time.fixedDeltaTime);
            }
            else
            {
                localVelocity = MathUtils.LerpTo(movementVariables.GroundStopEaseSpeed, localVelocity, Vector3.zero, Time.fixedDeltaTime);
            }

            moveAccel *= movementVariables.GroundMoveAccel * DashInitialBurstStrength;
            localVelocity += moveAccel * speedPercentage * Time.fixedDeltaTime;
            localVelocity = Vector3.ClampMagnitude(localVelocity, movementVariables.GroundMaxSpeed * DashInitialBurstStrength);
            playerVelocity = localVelocity;

            Vector3 velocityDiff = playerVelocity - playerRigidbody.linearVelocity;

            float playerMoveSpeed = (float)movementSpeed * ((float)honkEntity.entityStats.movementSpeed / (float)honkEntity.entityStats.ScalarDivider);
            playerRigidbody.AddForce(velocityDiff * playerMoveSpeed, ForceMode.VelocityChange);
            //RotateRigidbody();
        }

    }
    protected void DashSustainedSprint()
    {

        if (honkEntity.entityStats.stamina <= 0)
        {
            StopDash();
            return;
        }
        if ((DashSustainedSprintStaminaUseTimer -= Time.fixedDeltaTime) <= 0.0f)
        {
            DashSustainedSprintStaminaUseTimer = DashSustainedSprintStaminaUseInterval;
            DrainStamina(10);
        }

        var newDashDirection = new Vector3(movementInput.x, 0, movementInput.y);
        if (newDashDirection.sqrMagnitude > MathUtils.CompareEpsilon)
        {
            DashDirection = Vector3.Slerp(DashDirection, CalcMoveAccel(newDashDirection), rotationSpeed * 0.75f * Time.fixedDeltaTime);

        }
        if (DashDirection.sqrMagnitude > MathUtils.CompareEpsilon)
        {
            Vector3 localVelocity = playerRigidbody.linearVelocity;
            Vector3 moveAccel = DashDirection;

            Vector3 groundTangent = moveAccel - Vector3.Project(moveAccel, GroundNormal);
            groundTangent.Normalize();
            moveAccel = groundTangent;

            Vector3 velAlongMoveDir = Vector3.Project(localVelocity, moveAccel);

            if (Vector3.Dot(velAlongMoveDir, moveAccel) > 0.0f)
            {
                localVelocity = MathUtils.LerpTo(movementVariables.GroundStopEaseSpeed, localVelocity, velAlongMoveDir, Time.fixedDeltaTime);
            }
            else
            {
                localVelocity = MathUtils.LerpTo(movementVariables.GroundStopEaseSpeed, localVelocity, Vector3.zero, Time.fixedDeltaTime);
            }

            moveAccel *= movementVariables.GroundMoveAccel * DashSustainedSprintStrength;
            localVelocity += moveAccel * speedPercentage * Time.fixedDeltaTime;
            localVelocity = Vector3.ClampMagnitude(localVelocity, movementVariables.GroundMaxSpeed * DashSustainedSprintStrength);
            playerVelocity = localVelocity;

            Vector3 velocityDiff = playerVelocity - playerRigidbody.linearVelocity;
            float playerMoveSpeed = (float)movementSpeed * ((float)honkEntity.entityStats.movementSpeed / (float)honkEntity.entityStats.ScalarDivider);
            playerRigidbody.AddForce(velocityDiff * playerMoveSpeed, ForceMode.VelocityChange);
            UpdateFacing(false, movementInput);
        }

    }

    public void OnShield(InputAction.CallbackContext context)
    {

        if (playerUI?.IsInventoryOpen == true || !context.ReadValueAsButton() || IsStaggered)
        {
            honkEntity.playerClass.EndShield();
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.ShieldStart));
            if (context.canceled)
            {
                bool TEMP = honkEntity.playerClass.ShieldActive;
                UpdateFacing(false, MovementInput);
            }
            return;
        }

        if (context.performed)
        {
            honkEntity.playerClass.UseShield();
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.ShieldEnd));
        }

        //Skip camera animation
        SetCameraFollowPlayer();
    }

    public void OnThrowItem(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton() || playerUI?.IsInventoryOpen == true || IsStaggered)
            return;
        if (context.performed)
        {
            InventorySlot slotA = honkEntity.playerInventory.slotA;
            if (slotA.StoredItem() != null)
            {
                if (slotA.isOccupied())
                {
                    slotA.UnequipItem(GameManager.Instance.PlayerInstance.honkObject.playerHand);
                }
                slotA.RemoveItem(true);
                playerUI?.BuildAbilitySlots();
                AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Throw));
            }
            Debug.Log("Throw Item");
        }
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
                playerUI.OnInventoryTabClicked();
            }
        }
    }

    public void OnOpenMenu(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton())
            return;
        if (context.performed)
        {
            if (playerUI != null)
            {
                playerUI.OnPauseTabClicked();
            }
        }
    }

    public void OnCameraZoom(InputAction.CallbackContext context)
    {
        if (playerUI?.IsInventoryOpen == true)
        {
            return;
        }
        if (context.performed)
        {
            if (myCameraController == null)
            {
                Debug.Log("Camera was null, not anymore");
                myCameraController = GameObject.FindFirstObjectByType<CameraController>();
            }
            if (myCameraController != null)
            {
                if (PlayerInputManager.Instance.controllerType == ControllerType.KeyboardMouse)
                {
                    myCameraController.ZoomCamera(context.ReadValue<float>() / 2.0f);
                }
                else if (PlayerInputManager.Instance.controllerType == ControllerType.Controller)
                {
                    myCameraController.ControllerZoomCamera();
                }
            }
        }
    }

    public void OnCameraRotate(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (playerUI?.IsInventoryOpen == true)
            {
                if (PlayerInputManager.Instance.controllerType == ControllerType.Controller)
                {
                    playerUI?.SwapTab(context.ReadValue<float>());
                }
                return;
            }
            if (myCameraController == null)
            {
                Debug.Log("Camera was null, not anymore");
                myCameraController = GameObject.FindFirstObjectByType<CameraController>();
            }
            else if (DebugCameraMovement)
            {
                myCameraController.RotateAxisY(context.ReadValue<Vector2>().x);
                myCameraController.RotateAxisX(context.ReadValue<Vector2>().y);
            }
            else //if (myCameraController != null)
            {
                if (PlayerInputManager.Instance.controllerType == ControllerType.Controller)
                {
                    myCameraController.RotateAxisY(context.ReadValue<float>());
                }
                else
                {
                    myCameraController.RotateAxisY(context.ReadValue<Vector2>().x);
                }

                if (attackSpeedTimer <= 0) // if the player is not in an attack
                {
                    // update the direction the player is facing
                    UpdateFacing(false, movementInput);
                }
            }
        }

        //Saw this was here twice, left it in, in case its here for a reason
        if (myCameraController == null)
        {
            Debug.Log("Camera was null, not anymore");
            myCameraController = GameObject.FindFirstObjectByType<CameraController>();
        }
    }
    public void OnSwapSlots(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (playerUI?.IsInventoryOpen == true)
            return;

        SwapSlots();
    }
    public void SwapSlots()
    {
        InventorySlot slotA = honkEntity.playerInventory.slotA;
        InventorySlot slotB = honkEntity.playerInventory.slotB;

        if (slotA.isOccupied() && slotB.isOccupied())
        {
            ItemInstance temp = slotA.StoredItem();
            slotA.UnequipItem(playerHand);
            slotB.UnequipItem(playerHand);

            slotA.RemoveItem();

            slotA.StoreItem(slotB.StoredItem());
            slotB.StoreItem(temp);

            slotA.EquipItem(playerHand, false, playerOffhand);
        }
        else if (slotA.isOccupied() && !slotB.isOccupied())
        {
            slotA.UnequipItem(playerHand);

            slotB.StoreItem(slotA.StoredItem());
            slotA.RemoveItem();
        }
        else if (!slotA.isOccupied() && slotB.isOccupied())
        {
            slotB.UnequipItem(playerHand);

            slotA.StoreItem(slotB.StoredItem());
            slotB.RemoveItem();
            slotA.EquipItem(playerHand, false, playerOffhand);
        }
        else if (!slotA.isOccupied() && !slotB.isOccupied())
        {
            return;
        }

        playerUI.BuildAbilitySlots();
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.SwapItem));
    }
    public void OnAim(InputAction.CallbackContext context)
    {
        if (IsStaggered) return;

        controllerAim = context.ReadValue<Vector2>();
    }
    public void OnDEBUG_EDITOR_BUFF(InputAction.CallbackContext context)
    {
#if UNITY_EDITOR
        Debug.Log("DevBuffAdded");
        StatList.StatBuffs huuuugeHp = new StatList.StatBuffs();
        huuuugeHp.buffList = new System.Collections.Generic.Dictionary<StatList.EStats, int>();
        huuuugeHp.buffList.Add(StatList.EStats.HealthMax, 10000000);
        huuuugeHp.buffList.Add(StatList.EStats.Health, 10000000);
        huuuugeHp.buffList.Add(StatList.EStats.StaminaMax, 10000000);
        huuuugeHp.buffList.Add(StatList.EStats.Stamina, 10000000);
        huuuugeHp.buffList.Add(StatList.EStats.AttackSpeed, 100);
        huuuugeHp.buffList.Add(StatList.EStats.AttackDamage, 1000000);
        honkEntity.AddBuff(huuuugeHp);

        honkEntity.playerClass.dashTimerCooldown = 0;
#endif

        if (!context.ReadValueAsButton()) 
            return;

        if (context.performed)
        {
            DebugCameraMovement = !DebugCameraMovement;
            myCameraController.DebugCamera = DebugCameraMovement;
        }
    }


    public void UpdateFacing(bool pointPosition, Vector2? direction = null)
    {
        //if(direction.Value.sqrMagnitude == 0)
        //{
        //    allowPointFacing = true;
        //}
        if (pointPosition && (movementInput.sqrMagnitude == 0 || honkEntity.playerClass.ShieldActive))
        {
            dirToFace = GetMousePointPosition();
        }
        else
        {
            // face the direction the player's input is moving them
            if (direction != null && direction.Value.sqrMagnitude != 0)
            {
                Vector2 safeDirection = direction.Value;
                // NOTE: safeDirection will currently be very simple, increments of 45 degrees, magnitude of 1

                //Vector3 tempVector = new Vector3(safeDirection.x, 0, safeDirection.y);

                float angle = Mathf.Atan2(safeDirection.y, safeDirection.x);

                float cam = myCameraController.GetWorldYawRotation(true);

                float directionAngle = angle - cam;

                if (directionAngle >= Mathf.PI * 2)
                {
                    directionAngle -= Mathf.PI * 2;
                }
                if (directionAngle < 0)
                {
                    directionAngle += Mathf.PI * 2;
                }

                dirToFace = new Vector3(Mathf.Cos(directionAngle), 0, Mathf.Sin(directionAngle));

                allowPointFacing = false;

            }
        }


        //if (pointPosition == false)
        //{
        //    dirToFace = playerVelocity;

        //    //playerRigidbody.linearVelocity;

        //    if (dirToFace != Vector3.zero)
        //    {
        //        int bp = 0;
        //        bp++;
        //    }
        //}
        //else
        //{
        //    // make player face in the direction of their mouse
        //    Ray ray = myCameraController.MyCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        //    int layerMask = LayerMask.GetMask("Ground");
        //    if (Physics.Raycast(ray, out RaycastHit hit, 1000f, layerMask))
        //    {
        //        //Get the dir from point to player
        //        Vector3 targetPoint = hit.point;
        //        dirToFace = targetPoint - transform.position;
        //    }
        //}

        //// only use the mouse position for facing if the player isn't moving
        //if (playerVelocity.x == 0 && playerVelocity.z == 0)
        //{
        //    allowPointFacing = true;
        //}
        //else
        //{
        //    allowPointFacing = false;
        //}

        //if (pointPosition && allowPointFacing)
        //{
        //    // make player face in the direction of their mouse
        //    Ray ray = myCameraController.MyCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        //    int layerMask = LayerMask.GetMask("Ground");
        //    if (Physics.Raycast(ray, out RaycastHit hit, 1000f, layerMask))
        //    {
        //        //Get the dir from point to player
        //        Vector3 targetPoint = hit.point;
        //        dirToFace = targetPoint - transform.position;
        //    }
        //}
        //else
        //{
        //    // make player face the direction in which they are moving
        //    dirToFace = playerVelocity;
        //}

    }
    void RotateRigidbody()
    {
        Vector3 goalRotateDir = Vector3.zero;

        if (PlayerInputManager.Instance.controllerType == ControllerType.KeyboardMouse)
        {
            goalRotateDir = dirToFace;
        }
        else if (PlayerInputManager.Instance.controllerType == ControllerType.Controller)
        {
            if (controllerAim != Vector3.zero)
            {
                //Get the controllers right stick value
                goalRotateDir = new Vector3(controllerAim.x, 0, controllerAim.y);
                goalRotateDir = CalcMoveAccel(goalRotateDir);
            }
        }
        else
            Debug.Log("Controllern't");

        if (goalRotateDir != Vector3.zero)
        {
            LerpRotation(goalRotateDir);
        }
    }


    private void LerpRotation(Vector3 goalRotateDir)
    {
        if (goalRotateDir != Vector3.zero)
        {
            goalRotateDir.y = 0.0f;
            transform.forward = Vector3.Slerp(transform.forward, goalRotateDir.normalized, Time.deltaTime * rotationSpeed);
            //Set new rotate dir
            Vector3 newRotateDir = MathUtils.SlerpTo(rotationSpeed, transform.forward, goalRotateDir, Time.fixedDeltaTime);
            //Set the player's rotation
            transform.rotation = Quaternion.LookRotation(newRotateDir);
            transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
        }
    }

    public void InstantRotateToFacePosition(Vector3 goalTargetPos)
    {
        if (goalTargetPos != this.transform.position)
        {

            //Vector3 direction = goalTargetPos - this.transform.position;

            goalTargetPos.y = 0.0f;

            transform.rotation = Quaternion.LookRotation(goalTargetPos);
            transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);

            //if(reorientAfterAttack == false)
            //{
            dirToFace = goalTargetPos;
            //}

            /*
            Vector3 direction = this.transform.position - goalTargetPos;

            direction.y = 0.0f;
            transform.forward = direction.normalized;
            //Set new rotate dir
            Vector3 newRotateDir = goalTargetPos;
            //Set the player's rotation
            transform.rotation = Quaternion.LookRotation(newRotateDir);
            transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);

            Debug.DrawLine(transform.position, goalTargetPos);
            */
        }
    }
    public void InstantRotateToFaceInput()
    {
        UpdateFacing(false, movementInput);

        transform.rotation = Quaternion.LookRotation(dirToFace);
        transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
    }

    public void ApplyVelocity()
    {
        Vector3 velocityDiff = playerVelocity - playerRigidbody.linearVelocity;
        float playerMoveSpeed = (float)movementSpeed * ((float)honkEntity.entityStats.movementSpeed / (float)honkEntity.entityStats.ScalarDivider);
        AudioManager.AudioInstance.PlaySoundEffectRecursive(stepSound, 1.0f / (playerMoveSpeed), false);
        playerRigidbody.AddForce(velocityDiff * playerMoveSpeed, ForceMode.VelocityChange);
    }

    public Vector3 CalcMoveAccel(Vector3 movementVector)
    {
        //Taken from Konstantin's Unity player movement - This function aims inputs in direction camera is facing

        //Get the camera rotation
        Vector3 controlRotation = myCameraController.transform.rotation.eulerAngles;
        //Only rotate on the y
        controlRotation.x = 0.0f;
        //Adapt the move accelleration to have the camera's rotation in the direction of player movement
        Vector3 moveAccel = Quaternion.Euler(controlRotation) * movementVector;
        //Return the new direction (and we will add force to the player in that direction)
        return moveAccel;
    }

    void UpdatePlayerPosVFX()
    {
        foreach (VFXConnector connect in vfxConnectors)
        {
            if (connect != null)
            {
                connect.UpdatePos(this);
            }
        }
    }

    public void SetCameraFollowPlayer()
    {
        if (myCameraController != null &&
            myCameraController.cameraMode == CameraController.ECameraControllerMode.FollowCatmullRomPath)
        {
            myCameraController.SetCameraMode(CameraController.ECameraControllerMode.FollowPlayer, this.transform);
            GameManager.Instance.playCameraAnimation = false;
        }
    }

    //////////////////////////////////////////////////////////
    ///         Interaction & Inventory Handling           ///
    //////////////////////////////////////////////////////////

    //Completely resets the held fire timer
    public void ResetWeaponChargeTimer()
    {
        holdingFire = false;
        holdFireReleased = false;
        heldFireTime = holdFireTime;
        holdFireTime = 0;
        holdFireTime = 0;
    }

    //Item Interaction Input Handling. This will be hooked up later once everything else is rewritten as callbacks
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed || !context.ReadValueAsButton() || IsStaggered)
            return;

        //The player leaves the level
        if (playerInteractionTrigger.InteractablePresent())
        {
            InteractionUI.SetActive(false);
            playerInteractionTrigger.ActiveInteractableObject.Interact();
            return;

        }

        //Add the item. If it returns true, it was a success. Otherwise, there was no space
        else if (playerInteractionTrigger.ItemPresent())
        {
            if (playerInteractionTrigger.ActiveItemObject.honkEntity.myDefinition is BuffDefinition bufDef)
            {
                BuffObject buff = playerInteractionTrigger.ActiveItemObject as BuffObject;
                if (buff != null)
                {
                    buff.honkEntity.OnBuffPickUp(this.honkEntity);
                    Destroy(buff.transform.parent.gameObject);
                }
            }    
            else if (playerInteractionTrigger.ActiveItemObject.honkEntity.myDefinition is ConsumableDefinition conDef)
            {
                if (conDef != null)
                {
                    if (conDef.consumableType == ConsumableInstance.E_ConsumableType.Health)
                    {
                        honkEntity.playerInventory.slotHealth.StoreItem(new ConsumableInstance(conDef));
                        Destroy(PlayerInteractionTrigger.ActiveItemObject.gameObject);
                        playerInteractionTrigger.ActiveItemObject.gameObject.SetActive(false);
                        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.PickupItem));
                    }
                    else if (conDef.consumableType == ConsumableInstance.E_ConsumableType.Stamina)
                    {
                        honkEntity.playerInventory.slotStamina.StoreItem(new ConsumableInstance(conDef));
                        Destroy(PlayerInteractionTrigger.ActiveItemObject.gameObject);
                        playerInteractionTrigger.ActiveItemObject.gameObject.SetActive(false);
                        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.PickupItem));
                    }
                    else if (conDef.consumableType == ConsumableInstance.E_ConsumableType.GooseScroll)
                    {
                        playerUI.ShowRewardScreen(conDef.SetupLootReward(), playerInteractionTrigger.ActiveItemObject.honkEntity.itemRarity);
                        Destroy(PlayerInteractionTrigger.ActiveItemObject.gameObject);
                        playerInteractionTrigger.ActiveItemObject.gameObject.SetActive(false);
                        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.PickupItem));
                    }

                    if (playerInteractionTrigger.ActiveItemObject.honkEntity.groundEffect)
                    {
                        playerInteractionTrigger.ActiveItemObject.honkEntity.groundEffect.SendEvent("OnStop");
                        playerInteractionTrigger.ActiveItemObject.GetComponent<GroundItem>().isDropped = false;
                    }
                }
            }
            else if (honkEntity.inventory.Add(playerInteractionTrigger.ActiveItemObject.honkEntity))
            {
                GameManager.Instance.UI?.ShowItemAddedMessage(playerInteractionTrigger.ActiveItemObject.honkEntity.myDefinition);
                {
                    Debug.Log("Item " + playerInteractionTrigger.ActiveItemObject.honkEntity.myDefinition.name + " added to player's inventory");

                    //Don't destroy if in tutorial
                    Destroy(PlayerInteractionTrigger.ActiveItemObject.gameObject);

                    playerInteractionTrigger.ActiveItemObject.gameObject.SetActive(false);

                    if (playerInteractionTrigger.ActiveItemObject.honkEntity.groundEffect)
                    {
                        playerInteractionTrigger.ActiveItemObject.honkEntity.groundEffect.SendEvent("OnStop");
                        playerInteractionTrigger.ActiveItemObject.GetComponent<GroundItem>().isDropped = false;
                    }
                }
                GameManager.Instance.HonkEventManager.playerPickedUpItemEvent.Invoke(HonkEventType.GameEvent, honkEntity.Definition.name, honkEntity, honkEntity);
                AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.PickupItem));
                if (GameManager.Instance.inTutorial)
                {
                    //switch
                    int i = 0;
                    string name = playerInteractionTrigger.ActiveItemObject.honkEntity.Definition.entityName.ToLower();

                    if (name.Contains("rock"))
                        i = 3;
                    if (name.Contains("lacrosse"))
                        i = 0;
                    if (name.Contains("hand"))
                        i = 2;
                    if (name.Contains("hockey"))
                        i = 1;

                    TutorialManager.Instance.itemSpawners[i].DelayedSpawnTrigger(0.5f, playerInteractionTrigger.ActiveItemObject.honkEntity.myDefinition, 1, TutorialManager.Instance.itemSpawners[i].transform.position);
                }
            }
            else
            {
                Debug.LogWarning("Player's inventory is full!");
                GameManager.Instance.UI?.ShowInventoryFullMessage();
                AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UIDecline));
            }
        }
        RefreshItemInteraction(true);
    }

    /* Called by the PlayerInteractionTrigger to tell the player that there is an item to be interacted with
     * -Shows & Hides the Interaction UI.                         
     * -If the object has been collected or destroyed and needs a manual refresh, set "collected" to true    */
    public void RefreshItemInteraction(bool collected = false)
    {
        if (InteractionUI == null)
            return;

        //If the item was collected or there's nothing there, then we hide the screen
        if (collected || (!playerInteractionTrigger.ItemPresent() && !playerInteractionTrigger.InteractablePresent()))
        {
            InteractionUI.ClearTarget();
        }
        else if (playerInteractionTrigger.ItemPresent())
        {
            InteractionUI.SetTarget(PlayerInteractionTrigger.ActiveItemObject.gameObject, true, playerInteractionTrigger.ActiveItemObject.honkEntity.myDefinition.entityName, playerInteractionTrigger.ActiveItemObject.honkEntity.myDefinition.itemDescription);
        }
        else if (playerInteractionTrigger.InteractablePresent())
        {
            InteractionUI.SetTarget
            (
                (PlayerInteractionTrigger.ActiveInteractableObject as MonoBehaviour)?.gameObject,
                PlayerInteractionTrigger.ActiveInteractableObject.DisplayInteractBind(),
                PlayerInteractionTrigger.ActiveInteractableObject.GetTitleAndBodyText().title,
                PlayerInteractionTrigger.ActiveInteractableObject.GetTitleAndBodyText().body
            );
            //InteractionUI.SetText("Exit Level", "Exit this level and move to the next.");
        }

    }



    //////////////////////////////////////////////////////////
    ///                    Combat Functions                ///
    //////////////////////////////////////////////////////////

    public void OnAttack(WeaponInstance activeWeapon)
    {
        Vector3 playerForward = myCameraController.transform.TransformDirection(moveVector);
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
                ScorekeeperManager.AddToScoreHandler("consumablesUsed", 1);
                AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.ConsumeHealth));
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
                ConsumableInstance con = (ConsumableInstance)honkEntity.playerInventory.slotStamina?.StoredItem();
                con.SetOwner(this.gameObject);
                con.Use(con.Owner);
                honkEntity.playerInventory.slotStamina?.RemoveItem(false);
                ScorekeeperManager.AddToScoreHandler("consumablesUsed", 1);
                AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.ConsumeStamina));
            }
            else
            {
                Debug.Log("But player has none");
            }
        }
    }
    public void DrainStamina(int amount)
    {
        honkEntity.entityStats.stamina -= amount;
    }

    public void SlowPlayer(float slowAmount = 1.0f)
    {
        speedPercentage = slowAmount;
    }

    private void OverHeal()
    {
        if (honkEntity.entityStats.healthExtra <= 0)
            return;

        int curHealth = honkEntity.GetHealth();
        honkEntity.SetHealth(curHealth + honkEntity.entityStats.healthExtra);
        honkEntity.entityStats.healthExtra = 0;
    }
    private void HealthRegen()
    {
        //Return if dead
        if (honkEntity.GetHealth() <= 0)
            return;

        if (GameManager.Instance.inTutorial)
        {
            if (!TutorialManager.Instance.tutorials[ETutorialType.Shield].TutorialCompleted)
            {
                //Huge Regen if in tutorial
                honkEntity.SetHealth(honkEntity.GetHealth() + 10);
            }
        }

        //Timer - Decrease only if hp is less than max
        if (honkEntity.GetHealth() != honkEntity.entityStats.healthMax)
            hpRegenTimer -= Time.fixedDeltaTime;

        if (hpRegenTimer <= 0.0f)
        {
            //Reset Timer
            hpRegenTimer = TimeToRegenHp;
            //Regen Hp base * regenRate / scalarDivder (100)
            int healthRegen = honkEntity.entityStats.HealthRegenBase * (honkEntity.entityStats.healthRegenRate / honkEntity.entityStats.ScalarDivider);
            honkEntity.SetHealth(honkEntity.GetHealth() + healthRegen);
        }
    }
    private void StaminaRegen()
    {
        //Return if dead
        if (honkEntity.GetHealth() <= 0)
            return;

        //Timer - Decrease only if stamina is less than max
        if (honkEntity.entityStats.stamina != honkEntity.entityStats.staminaMax)
            staminaRegenTimer -= Time.fixedDeltaTime;

        if (staminaRegenTimer <= 0.0f)
        {
            //Reset Timer
            staminaRegenTimer = TimeToRegenStamina;
            //Regen staminaBase * regenRate / scalarDivder (100)
            float staminaRegen = (float)honkEntity.entityStats.StaminaRegenBase * ((float)honkEntity.entityStats.staminaRegenRate / (float)honkEntity.entityStats.ScalarDivider);
            honkEntity.entityStats.stamina = Mathf.Clamp(honkEntity.entityStats.stamina + (int)staminaRegen, 0, honkEntity.entityStats.staminaMax);
        }
    }

    public void OnPointAim(InputAction.CallbackContext context)
    {
        UpdateFacing(true);
    }
    public Vector3 GetMousePointPosition()
    {
        // face the direction of the mouse cursor
        Vector3 mousePos = new Vector3(0, 0, 0);
        Ray ray = myCameraController.MyCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        int layerMask = LayerMask.GetMask("Ground");
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, layerMask))
        {
            //Get the dir from point to player
            Vector3 targetPoint = hit.point;
            mousePos = targetPoint - transform.position;
        }
        return mousePos;
    }
    void CheckUpperBodyAnimation()
    {
        CheckMovementAnimations(UPPER_BODY_LAYER);
    }
    void CheckLowerBodyAnimation()
    {
        CheckMovementAnimations(LOWER_BODY_LAYER);
    }
    void CheckMovementAnimations(int layer)
    {
        //TODO this is not correct for our current movement system, needs the models forward
        if (moveVector.z > 0)//w
        {
            Play(EAnimation.MoveForward, layer);
        }
        else if (moveVector.z < 0)//s
        {
            Play(EAnimation.MoveBackward, layer);
        }
        else if (moveVector.x > 0)//d
        {
            Play(EAnimation.MoveRight, layer);
        }
        else if (moveVector.x < 0)//a
        {
            Play(EAnimation.MoveLeft, layer);
        }
        else
        {
            int rand = UnityEngine.Random.Range(0, 300);
            if (rand == 5)
            {
                Play(EAnimation.Idle2, layer, false, false, 0.4f);

            }
            else if (myAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.9f)
            {
                Play(EAnimation.Idle1, layer, false, false, 0.5f);
            }
        }
    }
    void DefaultAnimation(int layer)
    {
        if (layer == UPPER_BODY_LAYER)
        {
            CheckUpperBodyAnimation();
        }
        else
        {
            CheckLowerBodyAnimation();
        }
    }
    public Animator GetAnimator()
    {
        return myAnimator;
    }


#if UNITY_EDITOR
    //////////////////////////////////////////////////////////
    ///                    Debugging tool                  ///
    //////////////////////////////////////////////////////////
    public void DEBUG_SpawnGooseCalibur()
    {
        ProgressionManager.Instance.ItemSpawner.Spawn(DEBUG_GoosecaliburDef, 1, transform.position, transform.rotation, true, EItemRarity.Legendary);
    }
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



            if (PrefabUtility.GetPrefabInstanceStatus(target) == PrefabInstanceStatus.NotAPrefab && PrefabUtility.GetPrefabAssetType(target) == PrefabAssetType.Regular)
            {
                EditorGUILayout.HelpBox("Debugging info will be displayed here when this object is placed in the world", MessageType.Info);
            }
            else
            {
                //Only bother drawing the debug stuff when the editor is running
                if ((EditorApplication.isPlaying || EditorApplication.isPaused))
                {
                    EditorGUILayout.LabelField("Runtime Info", editorStyles.headerTwo);
                    EditorGUILayout.LabelField("The Debugginator", EditorStyles.editorStyles.headerOne);

                    //Show the active object in the Inspector at runtime
                    EditorGUILayout.LabelField("Item Interaction", EditorStyles.editorStyles.headerTwo);

                    if (myPlayer.PlayerInteractionTrigger.ItemPresent())
                    {
                        label = "Active Object: " + myPlayer.PlayerInteractionTrigger.ActiveItemObject.honkEntity.myDefinition.name;
                        EditorGUILayout.LabelField(label);

                        Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(100));
                        GUI.DrawTexture(rect, AssetPreview.GetAssetPreview(myPlayer.PlayerInteractionTrigger.ActiveItemObject.honkEntity.myDefinition.icon), ScaleMode.ScaleToFit);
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
    }
#endif
}