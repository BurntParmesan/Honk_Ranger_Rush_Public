using EditorStyles;
using Unity.Mathematics.Geometry;
using Unity.VisualScripting;
using UnityEditor;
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
// TODO: Test with controller inputs. Should be fine... but you never know.
// TODO: Switch movement code to callback-based movement rather than just reading the input dirty
// TODO: Propose that we migrate FixedUpdate into its own function and call it so that things are tidy
// TODO: Implement data copying for adding items to a player's inventory so they can be destroyed
// TODO: Add way to recognize held weapon on Attack()

// Ver 0.0.10 23/09/2025: F�lix Turgeon
// +reworked movement slightly
// -Reverted changes to picking up items, as it broke the inventory

// Ver 0.0.11 23/09/2025: Daniel Azevedo
// +Changed the get movement vector to recieve movement from the controller

// Vert 0.0.12 26/09/2025: Patrick McLaren
// + Added Konstantin's Movement Code + Ground Variables
// + Added new Rotation Function
// TODO: Fix the rotation function. Doesn't work.

public class PlayerScript : MonoBehaviour
{
    public PlayerInstance myPlayerInstance;

    //For player movement
    public Vector3 GroundVelocity { get; private set; }
    public Vector3 GroundAngularVelocity { get; private set; }
    public Vector3 GroundNormal { get; private set; }

    public float GroundMoveAccel = 10.0f;
    public float GroundMaxSpeed = 10.0f;
    public float GroundStopEaseSpeed = 10.0f;


    public PlayerController PlayerController {  get { return playerController; } }
    private PlayerController playerController;
    private Rigidbody rigidbody;
    private InputAction moveAction;

    [SerializeField][HideInInspector] private float movementSpeed = 10.0f;
    [SerializeField][HideInInspector] private float rotationSpeed = 10.0f;

    private float dashTimer;
    private Vector3 moveVector;
    private Vector3 playerVelocity;

    //Item Interaction
    private InputAction interAction;
    private PlayerInteractionTrigger playerInteractionTrigger;
    public PlayerInteractionTrigger PlayerInteractionTrigger { get { return playerInteractionTrigger; } set { playerInteractionTrigger = value; } }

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
        // Grabs PlayerController component
        playerController = GetComponent<PlayerController>();
        playerController.Init();
        // Grabs the rigidbody component
        rigidbody = GetComponent<Rigidbody>();
        // Grabs the "Move" action from the InputSystem
        moveAction = InputSystem.actions.FindAction("Move");
        interAction = InputSystem.actions.FindAction("Interact");

        //Initialize the player's inventory
        playerInventory.Init();

        playerVelocity = Vector3.zero;
    }

    public void Init(PlayerInstance instance)
    {
        myPlayerInstance = instance;
        myPlayerInstance.playerScript = this;
    }

    private void Update()
    {
        moveVector = playerController.MovementInput;
    }

    // FixedUpdate is used to avoid speed being tied to framerate
    void FixedUpdate()
    {
        playerVelocity = rigidbody.linearVelocity;

        // Handle movement
        MoveRigidbody();
        //Commented this out and did it through tempMove for the time being (we can undo this after prototype)
        //tempRotate(new Vector3(moveAction.ReadValue<Vector2>().x, moveAction.ReadValue<Vector2>().y, 0)); 
        // Handle interaction
        Interact();

        if (dashTimer > 0.0f)
        {
            dashTimer -= Time.fixedDeltaTime;
        }
    }

    void MoveRigidbody()
    {
        if (moveVector.sqrMagnitude > MathUtils.CompareEpsilon)
        {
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

        Vector3 velocityDiff = playerVelocity - rigidbody.linearVelocity;
        rigidbody.AddForce(velocityDiff * 10, ForceMode.VelocityChange);
        RotateRigidbody();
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
        }
    }

    void RotateRigidbody()
    {
        if (moveVector != Vector3.zero)
        {
            Vector3 rotation = moveVector;
            rigidbody.transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(rotation), Time.fixedDeltaTime * rotationSpeed);
            //transform.Rotate(rotation *  Time.fixedDeltaTime * rotationSpeed);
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

    // Adds the movement value to the current position and multiplies it by the speed and fixedDeltaTime
    public void OnMove(InputAction.CallbackContext context)
    {
        if ((context.phase == InputActionPhase.Performed || context.phase == InputActionPhase.Canceled))
        {
            moveVector = new Vector3(context.ReadValue<Vector2>().x, 0, context.ReadValue<Vector2>().y).normalized;
            print("read context: " + moveVector);

            //moveVector = new Vector3(context.ReadValue<Vector2>().x, context.ReadValue<Vector2>().y, 0).normalized;

            /*if (moveVector != Vector3.zero)
            {
                moveVector.z = moveVector.y;
                //Added this for world space movement (movement follows camera look direction
                moveVector = Camera.main.transform.TransformDirection(moveVector);
                moveVector.y = 0;
                transform.position += moveVector * movementSpeed * Time.fixedDeltaTime;
                tempRotate(moveVector);
            }*/
        }
    }

    // Rotates the player according to direction using a Slerp
    public void OnRotate(InputAction.CallbackContext context)
    {
        //if (moveVector != Vector3.zero)
        //{
        //    Vector3 rotation = Vector3.RotateTowards(Camera.main.transform.forward, moveVector, rotationSpeed, Time.fixedDeltaTime);
        //    //float angle = Mathf.Atan2(moveVector.x, moveVector.y) * Mathf.Rad2Deg;
        //    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(rotation), Time.fixedDeltaTime * rotationSpeed);
        //}
    }

    Vector3 CalcMoveAccel(Vector3 moveVector)
    {
        Vector3 moveAccel = moveVector;
        moveAccel = transform.TransformDirection(moveAccel);
        return moveAccel;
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

    //Temporary thing for handling item interaction while we don't have a PlayerInput module anywhere for callbacks
    void Interact()
    {
        //Was the interact key pressed, and is there an item present?
        if (interAction.ReadValue<float>() > 0.1f && playerInteractionTrigger.ItemPresent())
        {
            //Add the item. If it returns true, it was a success. Otherwise, there was no space
            if (playerInventory.Add(playerInteractionTrigger.ActiveObject.MyInstance))
            {
                Debug.Log("Item \"" + playerInteractionTrigger.ActiveObject.MyInstance.Definition.itemName + "\" added to player's inventory");
                Destroy(PlayerInteractionTrigger.ActiveObject.gameObject);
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