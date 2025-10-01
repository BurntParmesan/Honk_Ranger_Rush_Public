using EditorStyles;
using UnityEditor;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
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

// Ver 0.0.10 23/09/2025: Félix Turgeon
// +reworked movement slightly
// -Reverted changes to picking up items, as it broke the inventory

// Ver 0.0.11 23/09/2025: Daniel Azevedo
// +Changed the get movement vector to recieve movement from the controller

// Ver 0.0.12: 25/09/2025: Michael Vogl
// + Removed the temporary Interact() function, as everything has been switched over to input callbacks
// + Added reference to the player's right hand, which can be set in the inspector

// Ver 0.0.13: 30/09/2025: Michael Vogl
// + Migrated movement stuff from PlayerController.cs
// + Reordered the init function
// + Fixed item interaction

// TODO: Test with controller inputs. Should be fine... but you never know.
// TODO: Propose that we migrate FixedUpdate into its own function and call it so that things are tidy
// TODO: Add way to recognize held weapon on Attack()

public class PlayerScript : MonoBehaviour, HONKInputActions.IPlayerControlsActions
{
    //INPUT
    //Keep track of what controller type we are using
    public enum ControllerType
    {
        MouseKeyboard,
        Controller,
    }

    private ControllerType controllerType;
    public ControllerType CurrentController { get { return controllerType; } }

    //Controls interface setup
    public HONKInputActions Controls { get { return controls; } }
    private HONKInputActions controls;

    //private PlayerInput playerInput;

    //Movement Direction 
    public Vector2 MovementInput { get { return movementInput; } }
    private Vector2 movementInput;

    //Holdable buttons
    private bool holdingShield;
    private bool holdingFireRanged;

    //
    public PlayerInstance myPlayerInstance;
    public CameraControllerII myCameraController;

    //For player movement
    //public PlayerController PlayerController {  get { return playerController; } }
    //private PlayerController playerController;
    private Rigidbody rigidbody;
    private InputAction moveAction;

    [SerializeField][HideInInspector] private float movementSpeed = 10.0f;
    [SerializeField][HideInInspector] private float rotationSpeed = 10.0f;

    private float dashTimer;
    private Vector3 moveVector;

    //Item Interaction
    private InputAction interAction;
    private PlayerInteractionTrigger playerInteractionTrigger;
    public PlayerInteractionTrigger PlayerInteractionTrigger { get { return playerInteractionTrigger; } set { playerInteractionTrigger = value; } }
    public Transform playerHand;
    public WorldItem heldItem;

    //Temporary UI Stuff for Item Interaction
    //This will be replaced with real UI code by the UI people
    public Canvas uiItemPickupCanvas;
    public Text uiItemText;
    public UnityEngine.UI.Image uiItemIcon;

    public Inventory playerInventory { get { return myPlayerInstance.playerInventory; } set { myPlayerInstance.playerInventory = value; } }
    public InventorySlot inventorySlotA { get { return myPlayerInstance.inventorySlotA; } set { myPlayerInstance.inventorySlotA = value; } }
    public InventorySlot inventorySlotB { get { return myPlayerInstance.inventorySlotB; } set { myPlayerInstance.inventorySlotB = value; } }

    void Start()
    {
        // Grabs the rigidbody component
        rigidbody = GetComponent<Rigidbody>();
        myCameraController = GameObject.FindFirstObjectByType<CameraControllerII>();
        playerInventory.Init();
    }

    public void Init(PlayerInstance instance)
    {
        myPlayerInstance = instance;
        myPlayerInstance.playerScript = this;

        //Initialize Controls
        //playerInput = GetComponent<PlayerInput>();
        //if (playerInput != null)

        //TODO make a UI one that disables this one and enables the UI one? Or have all use the same interface

        //var rebinds = PlayerPrefs.GetString("rebinds");
        //if (!string.IsNullOrEmpty(rebinds))
        //controls.LoadBindingOverridesFromJson(rebinds);

        if (controls == null)
        {
            controls = new HONKInputActions();
            controls.PlayerControls.SetCallbacks(this);
        }
        controls.PlayerControls.Enable();
        InputUser.onChange += OnControlsChanged;
    }

    private void Update()
    {
        moveVector = MovementInput;
        CallHoldableButtonActions();
    }

    // FixedUpdate is used to avoid speed being tied to framerate
    void FixedUpdate()
    {
        // Handle movement
        tempMove();
        //Commented this out and did it through tempMove for the time being (we can undo this after prototype)
        //tempRotate(new Vector3(moveAction.ReadValue<Vector2>().x, moveAction.ReadValue<Vector2>().y, 0)); 
        // Handle interaction

        if (dashTimer > 0.0f)
        {
            dashTimer -= Time.fixedDeltaTime;
        }
    }

    void tempMove()
    {
        if (moveVector != Vector3.zero)
        {
            
            moveVector.z = moveVector.y;
            //Added this for world space movement (movement follows camera look direction
            Vector3 camMoveVector = Camera.main.transform.TransformDirection(moveVector);
            camMoveVector.y = 0;
            transform.position += camMoveVector * movementSpeed * Time.fixedDeltaTime;
            tempRotate(camMoveVector);
        }
    }

    void tempRotate(Vector3 moveVector)
    {
        if (moveVector != Vector3.zero)
        {
            Vector3 rotation = Vector3.RotateTowards(Camera.main.transform.forward, moveVector, rotationSpeed, Time.fixedDeltaTime);
            //float angle = Mathf.Atan2(moveVector.x, moveVector.y) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(rotation), Time.fixedDeltaTime * rotationSpeed);
        }
    }

    //////////////////////////////////////////////////////////
    ///                         Input                      ///
    //////////////////////////////////////////////////////////
    void CallHoldableButtonActions()
    {
        if (holdingShield)
            Debug.Log("HoldingShield");

        if (holdingFireRanged)
            Debug.Log("range weapon");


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

        Debug.Log("melee weapon");

        controls.PlayerControls.SlotB.ChangeBindingWithPath("<Keyboard>/O");

    }

    public void OnSlotB(InputAction.CallbackContext context)
    {
        Debug.Log("ranged weapon");
        holdingFireRanged = context.ReadValueAsButton();
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (!context.ReadValueAsButton())
            return;

        Debug.Log("Dash");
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

        Debug.Log("OpenInventory");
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
        myCameraController.ZoomCamera(context.ReadValue<float>() / 2.0f);
    }

    public void OnCameraRotate(InputAction.CallbackContext context)
    {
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

        //This will start working once the other input devices are removed
        if (device.displayName.Contains("Keyboard") || device.displayName.Contains("Mouse"))
        {
            controllerType = ControllerType.MouseKeyboard;
            //Debug.Log(controllerType + " " + device.name);
        }
        else
        {
            controllerType = ControllerType.Controller;
            //Debug.Log(controllerType + " " + device.name);

        }

    }

    //////////////////////////////////////////////////////////
    ///         Interaction & Inventory Handling           ///
    //////////////////////////////////////////////////////////

    //Item Interaction Input Handling. This will be hooked up later once everything else is rewritten as callbacks
    public void OnInteract(InputAction.CallbackContext context)
    {
        bool hasInteracted = context.ReadValueAsButton();
        if (hasInteracted && playerInteractionTrigger.ItemPresent())
        {
            //Add the item. If it returns true, it was a success. Otherwise, there was no space
            if (playerInventory.Add(playerInteractionTrigger.ActiveObject.MyInstance))
            {
                Debug.Log("Item " + playerInteractionTrigger.ActiveObject.MyInstance.Definition.itemName + " added to player's inventory");
                Destroy(PlayerInteractionTrigger.ActiveObject.gameObject);
                playerInteractionTrigger.ActiveObject.gameObject.SetActive(false);
            }
            else
            {
                Debug.LogWarning("Player's inventory is full!");
            }

            RefreshItemInteraction(true);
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
            uiItemText.text = playerInteractionTrigger.ActiveObject.MyInstance.Definition.itemName;
            uiItemIcon.sprite = playerInteractionTrigger.ActiveObject.MyInstance.Definition.itemIcon;
        }
        else
        {
            Debug.Log("something very bad has happened");
        }
    }

    //////////////////////////////////////////////////////////
    ///                    Combat Functions                ///
    //////////////////////////////////////////////////////////

    public void onAttack(InputAction.CallbackContext context)
    {
        if ((WeaponBase)inventorySlotA.StoredItem != null)
        {
            WeaponBase activeWeapon = (WeaponBase)inventorySlotA.StoredItem;
            if (activeWeapon.RangeType == WeaponBase.E_WeaponRangeType.CloseRangeMelee)
            {
                //Raycast x amt forward, hit if valid target
            }
            else if (activeWeapon.RangeType == WeaponBase.E_WeaponRangeType.ConeAOEMelee)
            {
                // generate hit cone from vectors 30deg to either side of fwd
            }
            else if (activeWeapon.RangeType == WeaponBase.E_WeaponRangeType.RangedProjectiles)
            {
                // spawn and shoot projectile from player.fwd
            }
        }
    }

#if UNITY_EDITOR
    //////////////////////////////////////////////////////////
    ///                    Custom Inspector                ///
    //////////////////////////////////////////////////////////
    [CustomEditor(typeof(PlayerScript))]
    public class PlayerScriptInspector : Editor
    {
        private SerializedProperty serializedPlayerInventory;
        private void OnEnable()
        {
            serializedPlayerInventory = serializedObject.FindProperty("playerInventory");
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            PlayerScript myPlayerInstance = target as PlayerScript;

            serializedObject.Update();

            //Variable reused as the label for each GUI element
            string label = "";

            //Player configuration stuff which gets drawn whenever
            EditorGUILayout.LabelField("Player Configuration", editorStyles.headerTwo);

            //Set the player's movement speed by inspector
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Movement Speed: ");
            myPlayerInstance.movementSpeed = EditorGUILayout.Slider(myPlayerInstance.movementSpeed, 0.0f, 25.0f);
            EditorGUILayout.EndHorizontal();

            //Set the player's rotation speed by inspector
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Rotation Speed: ");
            myPlayerInstance.rotationSpeed = EditorGUILayout.Slider(myPlayerInstance.rotationSpeed, 0.0f, 25.0f);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            EditorGUILayout.LabelField("Runtime Info", editorStyles.headerTwo);

            //Only bother drawing the debug stuff when the editor is running
            if (EditorApplication.isPlaying || EditorApplication.isPaused)
            {
                EditorGUILayout.LabelField("The Debugginator", EditorStyles.editorStyles.headerOne);

                //Show the active object in the Inspector at runtime
                EditorGUILayout.LabelField("Item Interaction", EditorStyles.editorStyles.headerTwo);

                if (myPlayerInstance.PlayerInteractionTrigger.ItemPresent())
                {
                    label = "Active Object: " + myPlayerInstance.PlayerInteractionTrigger.ActiveObject.MyInstance.Definition.itemName;
                    EditorGUILayout.LabelField(label);

                    Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(100));
                    GUI.DrawTexture(rect, AssetPreview.GetAssetPreview(myPlayerInstance.playerInteractionTrigger.ActiveObject.MyInstance.Definition.itemIcon), ScaleMode.ScaleToFit);
                }
                else
                {
                    EditorGUILayout.LabelField("No active object", EditorStyles.editorStyles.italic);
                }

                EditorGUILayout.LabelField("Inventory", EditorStyles.editorStyles.headerTwo);

                for (int x = 0; x < myPlayerInstance.playerInventory.Contents.Count; x++)
                {
                    if (myPlayerInstance.playerInventory.Contents[x].StoredItem != null)
                    {
                        GUILayout.Label("Inventory Slot " + x.ToString() + ": " + myPlayerInstance.playerInventory.Contents[x].StoredItem.Definition.itemName);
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
                if (myPlayerInstance.inventorySlotA.itemInstance != null)
                {
                    GUILayout.Label(myPlayerInstance.inventorySlotA.StoredItem.Definition.itemName);
                    Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(100));
                    GUI.DrawTexture(rect, AssetPreview.GetAssetPreview(myPlayerInstance.inventorySlotA.StoredItem.Definition.itemIcon), ScaleMode.ScaleToFit);
                }
                else
                {
                    EditorGUILayout.LabelField("Nada!", editorStyles.italic, GUILayout.Width(200));
                }
                EditorGUILayout.EndVertical();

                //Item Slot B
                EditorGUILayout.BeginVertical();

                EditorGUILayout.LabelField("Slot B", editorStyles.bold, GUILayout.Width(50));
                if (myPlayerInstance.inventorySlotB.itemInstance != null)
                {
                    EditorGUILayout.LabelField(myPlayerInstance.inventorySlotB.StoredItem.Definition.itemName, GUILayout.Width(200));
                    Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(100));
                    GUI.DrawTexture(rect, AssetPreview.GetAssetPreview(myPlayerInstance.inventorySlotB.StoredItem.Definition.itemIcon), ScaleMode.ScaleToFit);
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