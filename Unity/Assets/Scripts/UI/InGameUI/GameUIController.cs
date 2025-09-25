using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Events;
using System.Linq;

// File Created: 12/09/2025
// Author: Félix Turgeon
// Handles events to and from the GameUI UI Document.
//
// Ver. 0.01: 13/09/2025: Félix Turgeon
// +Added support for abilities, using a temporary DummyAbility class
//
// Ver. 0.02: 13/09/2025: Félix Turgeon
// +Added support for Area info, using a temporary DummyArea class
// +Slightly reworked abilities to support more bindings
//
// Ver. 0.03: 14/09/2025: Félix Turgeon
// +Added Inventory, Using a new DummyPlayer class
// +Reworked abilities to use DummyPlayer
// +Updated parts of code to better match provided template
//
// Ver. 0.04: 18/09/2025: Félix Turgeon
// +Reworked inventory to support actual data
//
// Ver. 0.05: 19/09/2025: Félix Turgeon
// +Reworked player status to work with new design
// +removed old logic for abilities as new design is in, just needs to he hooked up to weapon classes
//
// Ver. 0.06: 22/09/2025: Félix Turgeon
// +Connected weapon ui to player slots A and B
// +Added ability to equip items, needs to be restricted to only weapons
// +Connected health bar directly to player health
//
// Ver. 0.07: 25/09/2025: Michael Vogl
// +Added "true" as an argument to RemoveItem() when an item is dropped so that it respawns into the world
// +Changed "RemoveItem()" to "EquipItem()" in the use item function

public class GameUIController : MonoBehaviour
{
    //UIDocument References
    private UIDocument GameUI;

    //Health bar
    private VisualElement HealthBar;
    private VisualElement StaminaBar;

    //private Label HealthBarValueText;
    //private Label StaminaBarValueText;

    //private Label HealthBarMaxValueText;
    //private Label StaminaBarMaxValueText;

    VisualElement StatusBar;

    //UI states
    public bool IsInventoryOpen;
    public InventorySlot SelectedItem;

    //Inventory slot Configuration
    public VisualTreeAsset InventorySlotUXML;

    private VisualElement InventoryScreen;
    public int NumInventoryRows;
    public int NumInventorySlotsPerRow;
    //The physical size a slot should be, this value is generated automatically, and is only public to be exposed to the ui document
    [HideInInspector]
    public Length inventorySlotSize;

    private VisualElement ItemDescriptionContainer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Any UI related setup needs to be done within OnEnable, as the UIDocument isn't ready before then. 
        gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    public void OnPlayerSpawned()
    {

        //configuring health bar
        StatusBar.dataSource = gameManager.PlayerList[0];

        //configuring abilities
        var AbilitiesContainer = GameUI.rootVisualElement.Q("PlayerAbilitiesContainer");

        AbilitiesContainer.Q("MeleeAbility").Q("AbilityContainer").dataSource = gameManager.PlayerList[0].inventorySlotA;
        AbilitiesContainer.Q("RangedAbility").Q("AbilityContainer").dataSource = gameManager.PlayerList[0].inventorySlotB;

    }
    //Binds UI elements to game data and events
    void OnEnable()
    {
        if(TryGetComponent<UIDocument>(out GameUI))
        {
            //configuring health bar
            //HealthBar = (ProgressBar)GameUI.rootVisualElement.Q("HealthBar");
            //HealthBarValueText = (Label)GameUI.rootVisualElement.Q("HealthBarValueText");
            //HealthBarMaxValueText = (Label)GameUI.rootVisualElement.Q("HealthBarMaxValueText");

            //configuring status bar
            StatusBar = GameUI.rootVisualElement.Q("PlayerStatus");
            HealthBar = StatusBar.Q("HealthBarContainer");
            StaminaBar = StatusBar.Q("StaminaBarContainer");

            //OnHealthChanged.AddListener(HandleHealthChangedEvent);
            //OnMaxHealthChanged.AddListener(HandleMaxHealthChangedEvent);
            //OnStaminaChanged.AddListener(HandleStaminaChangedEvent);
            //OnMaxStaminaChanged.AddListener(HandleMaxStaminaChangedEvent);

            ////configuring stamina bar
            //StaminaBar = (ProgressBar)GameUI.rootVisualElement.Q("StaminaBar");
            //StaminaBarValueText = (Label)GameUI.rootVisualElement.Q("StaminaBarValueText");
            //StaminaBarMaxValueText = (Label)GameUI.rootVisualElement.Q("StaminaBarMaxValueText");
            //OnStaminaChanged.AddListener(HandleStaminaChangedEvent);
            //OnMaxStaminaChanged.AddListener(HandleMaxStaminaChangedEvent);

            //Configuring Top info bar and inventory screen
            var AreaLabel = GameUI.rootVisualElement.Q("AreaLabel");
            var LevelLabel = GameUI.rootVisualElement.Q("LevelLabel");

            LevelLabel.dataSource = AreaInfo;
            AreaLabel.dataSource = AreaInfo;

            InventoryScreen = GameUI.rootVisualElement.Q("InventoryScreenContainer").Q("ScaleContainer");

            var InventoryToggleButton = (Button)GameUI.rootVisualElement.Q("InventoryToggleButton");
            InventoryToggleButton.clicked += ToggleInventory;

            ItemDescriptionContainer = GameUI.rootVisualElement.Q("InventoryContainer").Q("ItemDescriptionPanel");
            var UseItemButton = (Button)ItemDescriptionContainer.Q("UseButton");
            UseItemButton.clicked += UseSelectedItem;

            var tossItemButton = (Button)ItemDescriptionContainer.Q("TossButton");
            tossItemButton.clicked += TossSelectedItem;
        }
        else
        {
            Debug.LogError("UI Document component could not be found.");
        }
    }

    //creates the inventory ui grid, and assigns the players inventory to it. This shouldn't be called while the inventory is open.
    void BuildInventoryGrid()
    {
        //get container
        var InventoryGrid = GameUI.rootVisualElement.Q("InventoryContainer").Q("InventoryGrid");
        InventoryGrid.Clear();
        //loop to create row
        for (int i = 0; i < NumInventoryRows; i++)
        {
            //loop inside to fill row
            for (int j = 0; j < NumInventorySlotsPerRow; j++) {
                int gridPos = i * NumInventorySlotsPerRow + j;
                var slot = InventorySlotUXML.Instantiate().Q("InventorySlot");

                //the slot's data source is set to the controller, but the child of the slot is set to the item
                //this is a small workaround to get the slots to scale properly based on how many you want per row
                //you can't assign them a size at creation, but you can bind that size to a variable, for some reason
                //-Felix Turgeon
                slot.dataSource = this;
                if (gameManager.PlayerList[0].playerInventory.InventorySize > gridPos && gameManager.PlayerList[0].playerInventory.Contents.Count > gridPos)
                {
                    var inventorySlot = gameManager.PlayerList[0].playerInventory.Contents.ElementAt(gridPos);
                    slot.Q("Background").dataSource = inventorySlot;
                    ((Button)slot.Q("ItemSelectorButton")).clicked += delegate { SetSelectedItem(inventorySlot); };
                }

                InventoryGrid.Add(slot);
               
            }
        }
        // inventorySlotSize = (int)(InventoryGrid.contentRect.size.x / NumInventorySlotsPerRow); //conversion loses float perision, intentional to scale slots properly

        float sizeRatio = 1.0f / NumInventorySlotsPerRow; //100 is Temporary, as player has no max health at the moment
        float sizePct = Mathf.Lerp(0, 100, sizeRatio);
        inventorySlotSize = Length.Percent(sizePct);
    }

    // Update is called once per frame
    void Update()
    {
        //The following is temporary, just here so events can be fired for testing
        if (Time.fixedTime > 1 && !Sent)
        {
            //OnMaxHealthChanged.Invoke(HealthBar.highValue);
            //OnMaxStaminaChanged.Invoke(StaminaBar.highValue);
            OnHealthChanged.Invoke(100,56);
            OnStaminaChanged.Invoke(20,20);
            Sent = true;
        }

    }
    
    void HandleHealthChangedEvent(float oldValue, float newValue)
    {
        float healthRatio = newValue/ 100.0f; //100 is Temporary, as player has no max health at the moment
        float healthPct = Mathf.Lerp(0,100, healthRatio);
        HealthBar.Q("mask").style.width = Length.Percent(healthPct);
    }
    void HandleMaxHealthChangedEvent(float newValue)
    {
        //HealthBar.highValue = newValue;
        //HealthBarMaxValueText.text = newValue.ToString();
    }

    void HandleStaminaChangedEvent(float oldValue, float newValue)
    {
        float stamhRatio = newValue / 100.0f; //100 is Temporary, as player has no max health at the moment
        float stamPct = Mathf.Lerp(0, 100, stamhRatio);
        StaminaBar.Q("mask").style.width = Length.Percent(stamPct);
    }

    void HandleMaxStaminaChangedEvent(float newValue)
    {
        //StaminaBar.highValue = newValue;
        //StaminaBarMaxValueText.text = newValue.ToString();
    }

    void UpdateHealthValues()
    {
    }

    //Opens the inventory if it's closed, and closes it if it's open
    void ToggleInventory()
    {
        IsInventoryOpen = !IsInventoryOpen;
        //GameUI.rootVisualElement.Q("InventoryScreenContainer").visible = IsInventoryOpen;
        //switch between inactive and active position
        if (IsInventoryOpen)
        {
            InventoryScreen.AddToClassList("Active");
            InventoryScreen.RemoveFromClassList("Inactive");
            BuildInventoryGrid();
        }
        else
        {
            InventoryScreen.AddToClassList("Inactive");
            InventoryScreen.RemoveFromClassList("Active");

        }
    }


    //Sets the selected item in the inventory
    void SetSelectedItem(InventorySlot slot)
    {
        if (slot.isOccupied())
        {
            SelectedItem = slot;
            ItemDescriptionContainer.dataSource = slot;

        }
    }
    
    void UseSelectedItem()
    {
        if (SelectedItem != null) {
            if(true){
                //item is a weapon
                var tempStorage = gameManager.PlayerList[0].inventorySlotA.StoredItem;
                gameManager.PlayerList[0].inventorySlotA.StoreItem(SelectedItem.StoredItem);
                SelectedItem.EquipItem(gameManager);
                if (tempStorage != null)
                {
                    SelectedItem.StoreItem(tempStorage);

                }
                BuildInventoryGrid();

            }
        }
    }

    void TossSelectedItem()
    {
        if(SelectedItem != null)
        {
            SelectedItem.RemoveItem(true);
            SelectedItem = null;
            BuildInventoryGrid();
        }

    }

    //THE FOLLOWING IS TEMPORARY I PROMISE
    //Below are events and classes that are required for the user inteface to function.
    //Until we have a good spot / replacements for these, I'm placing them at the end of this file.
    //-Félix Turgeon

    //Event declarations

    /// <summary>
    /// Invoked whenever the player's health changes.
    /// Two parameters, one for the old value, and one for the current value.
    /// </summary>
    public UnityEvent<float, float> OnHealthChanged;

    /// <summary>
    /// Invoked whenever the player's maximum health changes.
    /// One parameter, for the new value.
    /// </summary>
    public UnityEvent<float> OnMaxHealthChanged;

    /// <summary>
    /// Invoked whenever the player's stamina changes.
    /// Two parameters, one for the old value, and one for the current value.
    /// </summary>
    public UnityEvent<float, float> OnStaminaChanged;

    /// <summary>
    /// Invoked whenever the player's maximum Stamina changes.
    /// One parameter, for the new value.
    /// </summary>
    public UnityEvent<float> OnMaxStaminaChanged;

    public DummyAreaInfo AreaInfo;

    public GameManager gameManager;
    public bool Sent = false;
    void Awake()
    {
        OnHealthChanged = new UnityEvent<float, float>();
        OnStaminaChanged = new UnityEvent<float, float>();
        OnMaxHealthChanged = new UnityEvent<float>();
        OnMaxStaminaChanged = new UnityEvent<float>();

        AreaInfo = GetComponent<DummyAreaInfo>();
    }
}
