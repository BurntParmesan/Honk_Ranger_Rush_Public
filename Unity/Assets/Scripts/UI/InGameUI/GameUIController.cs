using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Events;
using System.Linq;
using System;
using System.Collections.Generic;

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

public class GameUIController : MonoBehaviour
{
    //UIDocument References
    private UIDocument GameUI;

    private ProgressBar HealthBar;
    private ProgressBar StaminaBar;

    private Label HealthBarValueText;
    private Label StaminaBarValueText;

    private Label HealthBarMaxValueText;
    private Label StaminaBarMaxValueText;

    //UI states
    public bool IsInventoryOpen;
    public InventorySlot SelectedItem;

    //Inventory slot Configuration
    public VisualTreeAsset InventorySlotUXML;

    public int NumInventoryRows;
    public int NumInventorySlotsPerRow;
    //The physical size a slot should be, this value is generated automatically, and is only public to be exposed to the ui document
    public float inventorySlotSize;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Any UI related setup needs to be done within OnEnable, as the UIDocument isn't ready before then. 
    }


    //Binds UI elements to game data and events
    void OnEnable()
    {
        if(TryGetComponent<UIDocument>(out GameUI))
        {
            //configuring health bar
            HealthBar = (ProgressBar)GameUI.rootVisualElement.Q("HealthBar");
            HealthBarValueText = (Label)GameUI.rootVisualElement.Q("HealthBarValueText");
            HealthBarMaxValueText = (Label)GameUI.rootVisualElement.Q("HealthBarMaxValueText");
            OnHealthChanged.AddListener(HandleHealthChangedEvent);
            OnMaxHealthChanged.AddListener(HandleMaxHealthChangedEvent);
            OnHealthChanged.AddListener(HandleHealthChangedEvent);
            OnMaxHealthChanged.AddListener(HandleMaxHealthChangedEvent);

            //configuring stamina bar
            StaminaBar = (ProgressBar)GameUI.rootVisualElement.Q("StaminaBar");
            StaminaBarValueText = (Label)GameUI.rootVisualElement.Q("StaminaBarValueText");
            StaminaBarMaxValueText = (Label)GameUI.rootVisualElement.Q("StaminaBarMaxValueText");
            OnStaminaChanged.AddListener(HandleStaminaChangedEvent);
            OnMaxStaminaChanged.AddListener(HandleMaxStaminaChangedEvent);

            //Configuring Abilities
            var AbilitiesContainer = GameUI.rootVisualElement.Q("AbilitiesStatusContainer");

            ////this is temporary, will be replaced when I know more about how the player's abilities are detailed - FT
            ////currently only a binding for the keybind, and if the ability can be used is set
            AbilitiesContainer.Q("SpecialAbility").dataSource = PlayerData.Abilities[0];
            AbilitiesContainer.Q("PhysicalAbility").dataSource = PlayerData.Abilities[1];
            AbilitiesContainer.Q("RangedAbility").dataSource = PlayerData.Abilities[2];
            AbilitiesContainer.Q("OtherAbility").dataSource = PlayerData.Abilities[3];

            //Configuring Top info bar
            var AreaLabel = GameUI.rootVisualElement.Q("AreaLabel");
            var LevelLabel = GameUI.rootVisualElement.Q("LevelLabel");

            LevelLabel.dataSource = AreaInfo;
            AreaLabel.dataSource = AreaInfo;

            var InventoryOpenButton = (Button)GameUI.rootVisualElement.Q("InventoryButton");
            InventoryOpenButton.clicked += ToggleInventory;

            //Configuring Inventory screen
            var InventoryCloseButton = (Button)GameUI.rootVisualElement.Q("InventoryContainer").Q("CloseButton");
            InventoryCloseButton.clicked += ToggleInventory;

            GameUI.rootVisualElement.Q("InventoryContainer").Q("ItemDescriptionPanel").dataSource = this;

            var UseItemButton = (Button)GameUI.rootVisualElement.Q("InventoryContainer").Q("UseButton");
            UseItemButton.clicked += UseSelectedItem;

            var tossItemButton = (Button)GameUI.rootVisualElement.Q("InventoryContainer").Q("TossButton");
            tossItemButton.clicked += TossSelectedItem;
        }
        else
        {
            Debug.LogError("UI Document component could not be found.");
        }
    }

    //creates the inventory ui grid, and assigns the players inventory to it.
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
                var slot = InventorySlotUXML.Instantiate();

                //the slot's data source is set to the controller, but the child of the slot is set to the item
                //this is a small workaround to get the slots to scale properly based on how many you want per row
                //you can't assign them a size at creation, but you can bind that size to a variable, for some reason
                //-Felix Turgeon
                slot.dataSource = this;
                if(PlayerInstance.PlayerInventory.Count() > i + j)
                {
                    var inventorySlot = PlayerInstance.PlayerInventory.ElementAt(i + j);
                    slot.Q("Background").dataSource = inventorySlot;
                    ((Button)slot.Q("ItemSelectorButton")).clicked += delegate { SetSelectedItem(inventorySlot); };
                }

                InventoryGrid.Add(slot);
               
            }
        }
        inventorySlotSize = (int)(InventoryGrid.contentRect.size.x / NumInventorySlotsPerRow); //conversion loses float perision, intentional to scale slots properly
    }

    // Update is called once per frame
    void Update()
    {
        //The following is temporary, just here so events can be fired for testing
        if (Time.fixedTime > 1 && !Sent)
        {
            OnMaxHealthChanged.Invoke(HealthBar.highValue);
            OnMaxStaminaChanged.Invoke(StaminaBar.highValue);
            OnHealthChanged.Invoke(HealthBar.value, HealthBar.value - 5);
            OnStaminaChanged.Invoke(StaminaBar.value, StaminaBar.value - 10);
            Sent = true;
        }

    }
    
    void HandleHealthChangedEvent(float oldValue, float newValue)
    {
        HealthBar.value = newValue;
        HealthBarValueText.text = newValue.ToString();
    }
    void HandleMaxHealthChangedEvent(float newValue)
    {
        HealthBar.highValue = newValue;
        HealthBarMaxValueText.text = newValue.ToString();
    }

    void HandleStaminaChangedEvent(float oldValue, float newValue)
    {
        StaminaBar.value = newValue;
        StaminaBarValueText.text = newValue.ToString();
    }

    void HandleMaxStaminaChangedEvent(float newValue)
    {
        StaminaBar.highValue = newValue;
        StaminaBarMaxValueText.text = newValue.ToString();

    }

    //Opens the inventory if it's closed, and closes it if it's open
    void ToggleInventory()
    {
        IsInventoryOpen = !IsInventoryOpen;
        GameUI.rootVisualElement.Q("InventoryContainer").visible = IsInventoryOpen;
        //IsInventoryDirty = IsInventoryOpen;
        if (IsInventoryOpen)
        {
            BuildInventoryGrid();
        }
    }


    //Sets the selected item in the inventory
    void SetSelectedItem(InventorySlot slot)
    {
        SelectedItem = slot;
        //SelectedItem = item;
    }
    
    void UseSelectedItem()
    {
       //???
    }

    void TossSelectedItem()
    {
        SelectedItem.RemoveItem();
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

    public DummyPlayerData PlayerData;
    public DummyAreaInfo AreaInfo;

    public PlayerInstance PlayerInstance;
    public bool Sent = false;
    public bool CreateDummyPlayerInstance = true;
    public bool IsInventoryDirty { get; private set; }
    public ItemDefinition testItemDefinition;
    void Awake()
    {
        OnHealthChanged = new UnityEvent<float, float>();
        OnStaminaChanged = new UnityEvent<float, float>();
        OnMaxHealthChanged = new UnityEvent<float>();
        OnMaxStaminaChanged = new UnityEvent<float>();

        AreaInfo = GetComponent<DummyAreaInfo>();
        PlayerData = GetComponent<DummyPlayerData>();

        if (CreateDummyPlayerInstance)
        {
            PlayerInstance = GetComponent<PlayerInstance>();
            //PlayerInstance.PlayerInventory = new List<InventorySlot>();
            InventorySlot item = new InventorySlot();
            //item.StoreItem();
            PlayerInstance.PlayerInventory.Add(item);

        }
    }

}
