using AudioEnums;
using InstanceTools;
using ItemsGeneric;
using NUnit.Framework;
using StatList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.AppUI.UI;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using UnityEngine.UIElements;
using UnityEngine.VFX;
using static PlayerObject;
using static UnityEngine.InputSystem.InputAction;
using static UnityEngine.Rendering.DebugUI.MessageBox;
using Button = UnityEngine.UIElements.Button;

// File Created: 12/09/2025
// Author: F�lix Turgeon
// Handles events to and from the GameUI UI Document.
//
// Ver. 0.01: 13/09/2025: F�lix Turgeon
// +Added support for abilities, using a temporary DummyAbility class
//
// Ver. 0.02: 13/09/2025: F�lix Turgeon
// +Added support for Area info, using a temporary DummyArea class
// +Slightly reworked abilities to support more bindings
//
// Ver. 0.03: 14/09/2025: F�lix Turgeon
// +Added Inventory, Using a new DummyPlayer class
// +Reworked abilities to use DummyPlayer
// +Updated parts of code to better match provided template
//
// Ver. 0.04: 18/09/2025: F�lix Turgeon
// +Reworked inventory to support actual data
//
// Ver. 0.05: 19/09/2025: F�lix Turgeon
// +Reworked player status to work with new design
// +removed old logic for abilities as new design is in, just needs to he hooked up to weapon classes
//
// Ver. 0.06: 22/09/2025: F�lix Turgeon
// +Connected weapon ui to player slots A and B
// +Added ability to equip items, needs to be restricted to only weapons
// +Connected health bar directly to player health
//
// Ver. 0.07: 25/09/2025: Michael Vogl
// +Added "true" as an argument to RemoveItem() when an item is dropped so that it respawns into the world
// +Changed "RemoveItem()" to "EquipItem()" in the use item function
//
// Ver. 0.08 27/09/2025: F�lix Turgeon
// +Reworked ui logic to fit new format
// +Added function to equip items
// +Added RemoveItem(), to fix duplication issue
// +Restricted equipping to weapons only.
//
//Ver. 0.09 28/09/2025: F�lix Turgeon
//+Added proper support for equipping and unequipping weapons
//+Added drag and drop support for inventory items
//
//Ver. 0.10 30/09/2025: F�lix Turgeon
//+Added calls to rebuild UI in EquipDraggedItem
//
//ver. 0.11 04/10/2025: F�lix Turgeon
//+UI now displays keybinds for abilities
//
//Ver 0.12 05/10/2025: F�lix Turgeon
//+UI now supports controller based navigation
//
//Ver 0.13 07/10/2025: F�lix Turgeon
//+Added a few null checks to prevent errors when switching levels

//Ver 0.14 07/10/2025: F�lix Turgeon
//+Added consumables to status bar
//+moved initialization of some elements to avoid bugs when player respawns
//
// Ver. 0.15: 11/10/2025: Felix Turgeon
// +Updated EquipToItemSlot function to add temporary Init call for WeaponBase, please remove once attack system is moved over to weapons
//
//Ver 0.16 14/10/2025: F�lix Turgeon
//+updated consumable keybinds to new inputactions
//
//Ver 0.17 16/10/2025: F�lix Turgeon
//+fixed typo in in a debug log message
// Ver. 0.15: 17/10/2025: Aimee Shields
// +Added call in EquipWeapons to set the primary or secondary equipped weapon in the playerScript
//
// Ver. 0.18: 20/10/2025: Aimee Shields
// +Fixed refactor errors and set primary/secondary equipped item in PlayerInstance.
//
// Ver. 0.19: 20/10/2025: Michael Vogl
// +Rewrote item swapping code to support the rewritten StoreItem() and StoredItem() function
// +Swapped all instances of StoredItem with StoredItem()
//
// Ver 0.20: 22/10.2025: Felix Turgeon
// + Minor change to item swapping logic to avoid calling StoreItem() when you have nothing to store
//
// Ver 0.21: 26/10.2025: Michael Vogl
// + Changed all .playerInstance calls to .PlayerInstance due to a change in protection level
//
// Ver 0.22: 27/10.2025: Michael Vogl
// + Rewrote EquipItemSlot
//
// Ver 0.23: 02/11/2025: Felix Turgeon
// + Restricted inventory management when inventory isnt open
// + changes to how inventory slots are scaled
//
// Ver 0.24: 03/11/2025: Felix Turgeon
// + Swapping out an equipped weapon now unequips it.
//
// Ver 0.25: 04/11/2025: Felix Turgeon
// + Replaced legacy inventory +stats page with a new SideMenu system
//
//Ver 0.26 05/11/2025: Daniel Azevedo
//+Changed name 'Dash' to 'Ability'
//
// Ver 0.27: 08/11/2025: Felix Turgeon
// + Updated styling and animations, added support for pausing the game
//
// Ver 0.28: 10/11/2025: Felix Turgeon
// + Added functionality to manage Options UI
//
// Ver 0.29: 12/11/2025: Felix Turgeon
// + Added call to unpause game when quitting to menu
//
// Ver 0.30: 13/11/2025: Felix Turgeon
// + Added ability to swap pages using controller bumpers
//
// Ver 0.31: 20/11/2025: Felix Turgeon
// - Removed all references to AreaInfo

//Ver 0.26 24/11/2025: Michael Vogl
//+Removed references to primary equipped and secondary equipped

//
// Ver 0.31: 27/11/2025: Felix Turgeon
// + expanded pausing to include pause in inventory accessiblity check
//
// Ver 0.32: 28/11/2025: Felix Turgeon
// - Removed GameManager variable, now refrences instance directly
// +Added health and stamina text, toggled through difficulty
//
// Ver 0.33: 29/11/2025: Felix Turgeon
// + Moved accessibility settings to game settings
//
// Ver 0.34: 29/11/2025: Felix Turgeon
// + Moved accessibility settings to game settings
//
// Ver 0.35: 4/12/2025: Felix Turgeon
// + Added buffs to buffs page

// Ver. 1.1.2: 19/01/2026: Aimee Shields
// + Added basic support for a Tasks menu page, including show/hide tasks page functions
//
// Ver. 1.1.3: 26/01/2026: Samuel Hogan
// + Added Unequip item call to Toss item in case it is equipped
// + Changed BuildAbilitySlots() from private to public
//
//Ver.  1.1.4  27/01/2026: Felix Turgeon
// + Replaced calls to player object with player input manager
//
//Ver.  1.1.5  08/02/2026: Felix Turgeon
// + Updated ui to display weapon info, and setup for ability swap keybind
//
//Ver.  1.1.6  09/02/2026: Felix Turgeon
// + Updated bindings for inventory page
//
//Ver.  1.1.7  07/02/2026: Filipe Botelho
// + added reward screen and logic
//
// Ver 1.1.8: 12/02/2026: Felix Turgeon
// + Updated names of bindings for keybinds and new status bar

// Ver 1.1.9: 16/02/2026: Felix Turgeon
// + several changes to accomodate new UI elements

//  Ver.  1.1.5  15/02/2026: Filipe Botelho
// + added weapon compactor and recycle bin logic

//  Ver.  1.1.6  11/03/2026: Daniel Azevedo
// + added logic for ability upgrades

// Ver. 1.1.7 05/03/2026: Aimee Shields
// + Configured scale containers to register player cursor input

// Ver. 1.1.8  09/03/2026: Aimee Shields
// + Added functions for showing or hiding correct format of pull tab based on completion.
// + Task reward generation call added when pull tab is clicked.

// Ver. 1.1.9  19/03/2026: Patrick McLaren
// + Added function call to dobule swap weapons to prevent weapons from not being initialized properly
//
// Ver 1.1.10: 23/03/2026: Felix Turgeon
// + Backend for Hud task element
// + Inventory full message backend
// + Weapon swap keybind
//
// Ver 1.1.11: 24/03/2026: Felix Turgeon
// + Task list hud rounding

// Ver 1.1.12: 30/03/2026: Patrick McLaren
// + Added support for dropping weapons when dragging items out of inventory
//
// Ver 1.1.13: 06/04/2026: Thomas Rozon
// + Felix did some wizadry to get the task UI to work again
public class GameUIController : MonoBehaviour
{


    //UIDocument References
    [HideInInspector] public UIDocument GameUI;

    //Status bar
    private VisualElement StatusBar;
    private VisualElement HealthBar;
    private VisualElement StaminaBar;
    private VisualElement XPBar;

    private VisualElement ConsumableHealth;
    private VisualElement ConsumableStamina;

    //Player Ability slots
    VisualElement AbilitiesContainer;
    VisualElement SlotA;
    VisualElement SlotB;

    public bool IsInventoryOpen;
    public InventorySlot SelectedItem;
    private bool IsSelectedItemFromEquipmentSlot;

    //Inventory screen
    //private VisualElement InventoryScreen;
    private VisualElement ItemDescriptionContainer;
    private Button UseItemButton;
    private Button UnequipItemButton;
    private Button EquipSlotAButton;
    private Button EquipSlotBButton;
    private Button TossItemButton;

    //SideMenu
    private VisualElement SideMenu;
    private VisualElement SideMenuTabs;
    private VisualElement InventoryPageLeft;
    private VisualElement InventoryPageRight;
    private VisualElement StatusPageLeft;
    private VisualElement StatusPageRight;
    private VisualElement PausePageLeft;
    private VisualElement PausePageRight;
    private VisualElement TasksPageLeft;
    private VisualElement TasksPageRight;

    //Tasks Menu
    private VisualElement TaskOne;
    private VisualElement TaskTwo;
    private VisualElement TaskThree;

    public VisualTreeAsset HudTaskUIDocument;
    protected VisualElement HudTaskListElement;

    //Inventory Configuration
    public VisualTreeAsset InventorySlotUXML;
    public VisualTreeAsset InventoryItemUXML;
    public int NumInventoryRows;
    public int NumInventorySlotsPerRow;

    //Reward Screen
    struct SItemRarityDefinition
    {
        public VisualElement itemDetailContainer;
        public ItemDefinition itemDefinition;
        public EItemRarity itemRarity;
        public DamageData itemDamageData;
    }
    VisualElement RewardMenu;
    VisualElement AbilityRewardMenu;
    List<SItemRarityDefinition> RewardButtonList;
    public bool IsRewardScreenOpen;
    const int MAX_REWARDS = 3;

    //used for Interactive props
    public VisualElement ActiveContainer;
    public VisualElement ItemSlot_0;
    public VisualElement ItemSlot_1;
    public StyleColor ItemSlotDefaultColor;

    //weapon compactor
    public VisualElement WeaponCompactorContainer;
    public bool IsWeaponCompactorOpen;

    //Recycling Bin
    public VisualElement RecyclingBinContainer;
    public bool IsRecyclingBinOpen;

    //stats page Configuration
    public VisualTreeAsset BuffEntryUXML;

    //keybind fields
    private VisualElement SlotAKeybind;
    private VisualElement WeaponSwapKeybind;
    private VisualElement DashAbilityKeybind;
    private VisualElement ShieldAbilityKeybind;

    private OptionsMenuController OptionsMenuController;
    protected enum SideMenuPages
    {
        Unknown,
        Pause,
        Inventory,
        Status,
        Tasks
    }
    SideMenuPages ActivePage = SideMenuPages.Unknown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Any UI related setup needs to be done within OnEnable, as the UIDocument isn't ready before then.
        try
        {
            OptionsMenuController = GameObject.FindFirstObjectByType<OptionsMenuController>()?.GetComponent<OptionsMenuController>();
            GameManager.Instance.UI = this;
            GameManager.Instance.DifficultyManager.DifficultyUpdatedEvent.AddListener(OnDifficultyUpdated);
        }
        catch (Exception e)
        {
            Debug.LogError("UI Controller could not find game manager. Details: " + e.Message);
        }

    }

    public void OnPlayerSpawned()
    {
        //configuring health bar
        StatusBar.dataSource = GameManager.Instance.PlayerInstance;
        //gameManager.PlayerInstance.honkObject.playerUI = this;
        var healthBinding = new DataBinding();
        if (ConverterGroups.TryGetConverterGroup("ConvertToHealthPCT", out var healthConverter))
        {
            healthBinding.ApplyConverterGroupToUI(healthConverter);
        }
        healthBinding.dataSource = GameManager.Instance.PlayerInstance;
        HealthBar.Q("mask").SetBinding("style.width", healthBinding);

        var staminaBinding = new DataBinding();
        if (ConverterGroups.TryGetConverterGroup("ConvertToStaminaPCT", out var staminaConverter))
        {
            staminaBinding.ApplyConverterGroupToUI(staminaConverter);
        }
        staminaBinding.dataSource = GameManager.Instance.PlayerInstance;
        StaminaBar.Q("mask").SetBinding("style.width", staminaBinding);

        var xpBinding = new DataBinding();
        if (ConverterGroups.TryGetConverterGroup("ConvertToxpPCT", out var xpConverter))
        {
            xpBinding.ApplyConverterGroupToUI(xpConverter);
        }
        xpBinding.dataSource = GameManager.Instance.PlayerInstance;
        XPBar.Q("mask").SetBinding("style.width", xpBinding);



        //configuring weapons
        SlotA.dataSource = GameManager.Instance.PlayerInstance.playerInventory.slotA;
        SlotB.dataSource = GameManager.Instance.PlayerInstance.playerInventory.slotB;

        //configuring abilities
        ConsumableHealth.dataSource = GameManager.Instance.PlayerInstance.playerInventory.slotHealth;
        ConsumableStamina.dataSource = GameManager.Instance.PlayerInstance.playerInventory.slotStamina;

        //configuring side menu pages
        StatusPageLeft.Q("ScaleContainer").dataSource = GameManager.Instance.PlayerInstance.entityStats;
        StatusPageLeft.Q("ScaleContainer").dataSource = GameManager.Instance.PlayerInstance.entityStats;

        InventoryPageLeft.Q("SlotA").Q("ScaleContainer").dataSource = GameManager.Instance.PlayerInstance.playerInventory.slotA;
        InventoryPageLeft.Q("SlotB").Q("ScaleContainer").dataSource = GameManager.Instance.PlayerInstance.playerInventory.slotB;

        BuildAbilitySlots();

        OnDifficultyUpdated();
        SetKeyBinds();


        // TODO configure TaskList data source
        TasksPageLeft.Q("ScaleContainer").dataSource = GameManager.Instance.PlayerInstance.taskList;
        GameManager.Instance.PlayerInstance.taskList.GenerateAllTasks();
        BuildTasks();


    }

    //Binds UI elements to game data and events
    void OnEnable()
    {
        if (TryGetComponent<UIDocument>(out GameUI))
        {
            //configuring status bar
            StatusBar = GameUI.rootVisualElement.Q("PlayerStatus");
            HealthBar = StatusBar.Q("HealthStatusBar");
            StaminaBar = StatusBar.Q("StaminaStatusBar");
            XPBar = StatusBar.Q("XPStatusBar");

            ConsumableHealth = StatusBar.Q("HealthConsumable");
            ConsumableStamina = StatusBar.Q("StaminaConsumable");

            //configuring abilities
            AbilitiesContainer = GameUI.rootVisualElement.Q("PlayerAbilitiesContainer");
            SlotA = AbilitiesContainer.Q("SlotA").Q("ScaleContainer");
            SlotAKeybind = AbilitiesContainer.Q("SlotAKeybind");

            SlotB = AbilitiesContainer.Q("SlotB").Q("ScaleContainer");

            WeaponSwapKeybind = AbilitiesContainer.Q("WeaponSwapKeybind");

            DashAbilityKeybind = AbilitiesContainer.Q("DashAbilityKeybind");
            ShieldAbilityKeybind = AbilitiesContainer.Q("ShieldAbilityKeybind");

            //Side menu, and related pages
            SideMenu = GameUI.rootVisualElement.Q("SideMenuContainer").Q("ScaleContainer");
            SideMenuTabs = SideMenu.Q("Tabs");
            SideMenuTabs.Q("InventoryTab").RegisterCallback<PointerDownEvent>(delegate
            {
                OnInventoryTabClicked();
            });
            SideMenuTabs.Q("StatusTab").RegisterCallback<PointerDownEvent>(delegate { OnStatusTabClicked(); });
            SideMenuTabs.Q("PauseTab").RegisterCallback<PointerDownEvent>(delegate { OnPauseTabClicked(); });
            SideMenuTabs.Q("TasksTab").RegisterCallback<PointerDownEvent>(delegate { OnTasksTabClicked(); });
            InventoryPageLeft = SideMenu.Q("LeftSide").Q("InventoryPage");
            InventoryPageRight = SideMenu.Q("RightSide").Q("InventoryPage");
            ItemDescriptionContainer = InventoryPageRight;
            StatusPageLeft = SideMenu.Q("LeftSide").Q("StatusPage");
            StatusPageRight = SideMenu.Q("RightSide").Q("StatusPage");
            PausePageLeft = SideMenu.Q("LeftSide").Q("PausePage");
            PausePageRight = SideMenu.Q("RightSide").Q("PausePage");
            TasksPageLeft = SideMenu.Q("LeftSide").Q("TasksPage");
            TasksPageRight = SideMenu.Q("RightSide").Q("TasksPage");

            // Tasks Toggle on Complete 
            TasksPageLeft.Q("ScaleContainer").Q("TaskOneContainer").RegisterCallback<PointerDownEvent>(delegate { OnTaskOneClicked(); });
            TasksPageLeft.Q("ScaleContainer").Q("TaskTwoContainer").RegisterCallback<PointerDownEvent>(delegate { OnTaskTwoClicked(); });
            TasksPageLeft.Q("ScaleContainer").Q("TaskThreeContainer").RegisterCallback<PointerDownEvent>(delegate { OnTaskThreeClicked(); });


            ((Button)PausePageRight.Q("OptionsButton")).clicked += delegate
            {
                OpenOptionsMenu();
            };

            ((Button)PausePageRight.Q("QuitButton")).clicked += delegate
            {
                GameManager.Instance.UnpauseGame();
                GameManager.Instance.LoadScene(HonkSceneTools.HonkScenes.Menu, false);
            };

            UseItemButton = (Button)ItemDescriptionContainer.Q("UseButton");
            UseItemButton.clicked += UseSelectedItem;

            EquipSlotAButton = (Button)ItemDescriptionContainer.Q("EquipSlotAButton");
            EquipSlotAButton.clicked += delegate { EquipItemToSlot(SelectedItem, GameManager.Instance.PlayerInstance.playerInventory.slotA, IsSelectedItemFromEquipmentSlot); ClearSelectedItem(); };

            EquipSlotBButton = (Button)ItemDescriptionContainer.Q("EquipSlotBButton");
            EquipSlotBButton.clicked += delegate { EquipItemToSlot(SelectedItem, GameManager.Instance.PlayerInstance.playerInventory.slotB, IsSelectedItemFromEquipmentSlot); ClearSelectedItem(); };

            TossItemButton = (Button)ItemDescriptionContainer.Q("TossButton");
            TossItemButton.clicked += TossSelectedItem;

            UnequipItemButton = (Button)ItemDescriptionContainer.Q("UnequipButton");
            UnequipItemButton.clicked += UnequipSelectedItem;

            GameUI.rootVisualElement.Q("DraggedElementContainer").dataSource = this;

            ClearSelectedItem();

            //Reward Screen
            RewardMenu = GameUI.rootVisualElement.Q("RewardScreenContainer").Q("RewardArea");
            AbilityRewardMenu = GameUI.rootVisualElement.Q("AbilityScreenContainer").Q("RewardArea");

            WeaponCompactorContainer = GameUI.rootVisualElement.Q("WeaponCompactorContainer").Q("WeaponCompactorUI");

            RecyclingBinContainer = GameUI.rootVisualElement.Q("RecyclingBinContainer").Q("WeaponCompactorUI");

            HudTaskListElement = GameUI.rootVisualElement.Q("TaskListHudElement").Q("TaskListContainer");
        }
        else
        {
            Debug.LogError("UI Document component could not be found.");
        }
    }

    public void OnInventoryTabClicked()
    {
        if (!OptionsMenuController.isActive)
        {
            if (!IsInventoryOpen)
            {
                OpenSideMenu();
                ShowInventoryPage(500);
            }
            else
            {
                if (ActivePage == SideMenuPages.Inventory)
                {
                    HideInventoryPage();
                    CloseSideMenu();
                }
                else
                {
                    ShowInventoryPage();
                    //hide others here;
                    HideStatusPage();
                    HidePausePage();
                    HideTasksPage();
                }
            }
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UIPageflip));
            CheckIfShouldBePaused();
        }
    }
    public void OnStatusTabClicked()
    {
        if (!IsInventoryOpen)
        {
            OpenSideMenu();
            ShowStatusPage(500);
        }
        else
        {
            if (ActivePage == SideMenuPages.Status)
            {
                HideStatusPage();
                CloseSideMenu();
            }
            else
            {
                ShowStatusPage();
                //hide others here;
                HideInventoryPage();
                HidePausePage();
                HideTasksPage();
            }
        }
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UIPageflip));
        CheckIfShouldBePaused();
    }

    //Ver. 0.35: Tasks Tab
    public void OnTasksTabClicked()
    {
        if (!IsInventoryOpen)
        {
            OpenSideMenu();
            ShowTasksPage(500);
        }
        else
        {
            if (ActivePage == SideMenuPages.Tasks)
            {
                HideTasksPage();
                CloseSideMenu();
            }
            else
            {
                ShowTasksPage();
                HideInventoryPage();
                HidePausePage();
                HideStatusPage();

                //Make Tabs Clickable

            }
        }
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UIPageflip));
        CheckIfShouldBePaused();
    }

    public void OnPauseTabClicked()
    {

        if (!IsInventoryOpen)
        {
            OpenSideMenu();
            ShowPausePage(500);
        }
        else
        {
            if (OptionsMenuController.isActive)
            {
                //do something here...
            }
            else
            {
                if (ActivePage == SideMenuPages.Pause)
                {
                    HidePausePage();
                    CloseSideMenu();
                }
                else
                {
                    ShowPausePage();
                    //hide others here;
                    HideInventoryPage();
                    HideStatusPage();
                    HideTasksPage();
                }
            }
        }
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UIPageflip));
        CheckIfShouldBePaused();
    }

    void CheckIfShouldBePaused()
    {
        if (!IsInventoryOpen)
        {
            GameManager.Instance.UnpauseGame();
        }
        else
        {
            if (ActivePage == SideMenuPages.Pause || GameManager.Instance.gameSettings.InventoryPausesGame)
            {
                GameManager.Instance.PauseGame();

            }
            else
            {
                GameManager.Instance.UnpauseGame();
            }
        }
    }

    //Tasks Toggle TODO: HOOK UP TASK REWARD TRIGGER
    void OnTaskOneClicked()
    {
        TaskItem task = GameManager.Instance.PlayerInstance.taskList.TaskOne;

        if (task.TaskComplete && task.RewardCollected == false)
        {
            //Rewards
            task.GenerateTaskReward();
        }
        else
        {
            //do other thing
        }
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UIClick));
    }

    void OnTaskTwoClicked()
    {
        TaskItem task = GameManager.Instance.PlayerInstance.taskList.TaskTwo;

        if (task.TaskComplete && task.RewardCollected == false)
        {
            //Rewards
            task.GenerateTaskReward();
        }
        else
        {
            //do other thing
        }
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UIClick));
    }

    void OnTaskThreeClicked()
    {
        TaskItem task = GameManager.Instance.PlayerInstance.taskList.TaskThree;

        if (task.TaskComplete && task.RewardCollected == false)
        {
            //Rewards
            task.GenerateTaskReward();
        }
        else
        {
            //do other thing
        }
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UIClick));
    }




    private void OnDisable()
    {
        GameManager.Instance.DifficultyManager.DifficultyUpdatedEvent.RemoveListener(OnDifficultyUpdated);

    }
    //sets the UI keybind icons to match the keybind for the provided controller type
    public void SetKeyBinds()
    {
        var controls = PlayerInputManager.Instance.controls;
        var slotAAction = controls.asset["SlotA"];
        var bindingIndex = slotAAction.GetBindingIndex(InputBinding.MaskByGroup(PlayerInputManager.Instance.controllerType.ToString()));
        if (slotAAction != null)
        {
            string deviceLayout = "";
            string controlPath = "";
            var bindingStr = slotAAction.GetBindingDisplayString(bindingIndex, out deviceLayout, out controlPath);
            if (controlPath != null)
            {
                SlotAKeybind.Q<Label>("KeybindText").text = $"<sprite name=\"{controlPath}\" tint=1>";
            }
        }


        //var slotBAction = controls.asset["SlotB"];
        //if (slotBAction != null)
        //{
        //    string deviceLayout = "";
        //    string controlPath = "";
        //    var bindingStr = slotBAction.GetBindingDisplayString(bindingIndex, out deviceLayout, out controlPath);
        //    if (controlPath != null)
        //    {
        //        SlotBKeybind.Q<Label>("KeybindText").text = $"<sprite name=\"{controlPath}\" tint=1>";
        //    }
        //}

        var DashAbilityAction = controls.asset["Dash"];
        if (DashAbilityAction != null)
        {
            string deviceLayout = "";
            string controlPath = "";
            var bindingStr = DashAbilityAction.GetBindingDisplayString(bindingIndex, out deviceLayout, out controlPath);
            if (controlPath != null)
            {
                DashAbilityKeybind.Q<Label>("KeybindText").text = $"<sprite name=\"{controlPath}\" tint=1>";
            }
        }
        var ShieldAbilityAction = controls.asset["Shield"];
        if (ShieldAbilityAction != null)
        {
            string deviceLayout = "";
            string controlPath = "";
            var bindingStr = ShieldAbilityAction.GetBindingDisplayString(bindingIndex, out deviceLayout, out controlPath);
            if (controlPath != null)
            {
                ShieldAbilityKeybind.Q<Label>("KeybindText").text = $"<sprite name=\"{controlPath}\" tint=1>";
            }
        }

        //consumable keybinds
        //both are currently set to dash, please rename to the actual ability name later -FT
        var ConsumableHealthAbilityAction = controls.asset["UseHealthConsumable"];
        if (ConsumableHealthAbilityAction != null)
        {
            string deviceLayout = "";
            string controlPath = "";
            var bindingStr = ConsumableHealthAbilityAction.GetBindingDisplayString(bindingIndex, out deviceLayout, out controlPath);
            if (controlPath != null)
            {
                ConsumableHealth.Q<Label>("KeybindText").text = $"<sprite name=\"{controlPath}\" tint=1>";
            }
        }
        var ConsumableStaminaAbilityAction = controls.asset["UseStaminaConsumable"];
        if (ConsumableStaminaAbilityAction != null)
        {
            string deviceLayout = "";
            string controlPath = "";
            var bindingStr = ConsumableStaminaAbilityAction.GetBindingDisplayString(bindingIndex, out deviceLayout, out controlPath);
            if (controlPath != null)
            {
                ConsumableStamina.Q<Label>("KeybindText").text = $"<sprite name=\"{controlPath}\" tint=1>";
            }
        }

        var SwapWeaponAbilityAction = controls.asset["SwapSlot"];
        if (SwapWeaponAbilityAction != null)
        {
            string deviceLayout = "";
            string controlPath = "";
            var bindingStr = SwapWeaponAbilityAction.GetBindingDisplayString(bindingIndex, out deviceLayout, out controlPath);
            if (controlPath != null)
            {
                WeaponSwapKeybind.Q<Label>("KeybindText").text = $"<sprite name=\"{controlPath}\" tint=1>";
            }
        }
    }
    //creates the inventory ui grid, and assigns the players inventory to it.
    public void BuildInventoryGrid(VisualElement elementWithInventoryGrid)
    {
        ActiveContainer = elementWithInventoryGrid;
        bool slotFocused = false;
        //get container
        var InventoryGrid = elementWithInventoryGrid.Q("InventoryGrid");

        InventoryGrid.Clear();
        //loop to create row
        for (int i = 0; i < NumInventoryRows; i++)
        {
            //loop inside to fill row
            for (int j = 0; j < NumInventorySlotsPerRow; j++)
            {
                int gridPos = i * NumInventorySlotsPerRow + j;
                var slot = InventorySlotUXML.Instantiate().Q("InventorySlot");

                //the slot's data source is set to the controller, but the child of the slot is set to the item
                //this is a small workaround to get the slots to scale properly based on how many you want per row
                //you can't assign them a size at creation, but you can bind that size to a variable, for some reason
                //-Felix Turgeon
                slot.dataSource = this;
                if (GameManager.Instance.PlayerInstance.inventory.InventorySize > gridPos && GameManager.Instance.PlayerInstance.inventory.Contents.Count > gridPos)
                {
                    var inventorySlot = GameManager.Instance.PlayerInstance.inventory.Contents.ElementAt(gridPos);
                    slot.Q("Background").dataSource = inventorySlot;

                    var slotItem = InventoryItemUXML.Instantiate().Q("InventoryItem");
                    slotItem.dataSource = this;
                    slotItem.Q("ItemIcon").dataSource = inventorySlot.StoredItem();
                    slot.Q("Background").Add(slotItem);
                    InventoryGrid.Add(slot);

                    DragAndDropInventoryManipulator manipulator = new(slotItem, this, false);
                    slotItem.RegisterCallback<PointerDownEvent>(delegate { SetSelectedItem(inventorySlot, false); });
                    //handling controller input
                    slot.RegisterCallback<FocusEvent>(delegate { Debug.Log("Slot focused"); SetSelectedItem(inventorySlot, false); });
                    slot.RegisterCallback<NavigationSubmitEvent>(delegate { Debug.Log("Slot selected"); SetSelectedItem(inventorySlot, false); ItemDescriptionContainer.Q("ItemActions").Query(classes: "button").Where(x => x.style.display == DisplayStyle.Flex).First()?.Focus(); });

                    if (IsInventoryOpen && PlayerInputManager.Instance.controllerType == ControllerType.Controller && inventorySlot == SelectedItem)
                    {
                        slot.Focus();
                        slotFocused = true;
                    }
                }
                else
                {
                    InventoryGrid.Add(slot);
                }
            }
        }

        if (IsInventoryOpen && PlayerInputManager.Instance.controllerType == ControllerType.Controller && !slotFocused)
        {
            //focus first slot
            InventoryGrid.Children().First().Focus();
        }
    }
    //Rebuilds the two ability slots
    public void BuildAbilitySlots()
    {
        //Slot A
        if (true)
        {
            var SlotAContainer = SlotA.Q("ItemContainer");
            SlotAContainer.Clear();
            var slotAItem = InventoryItemUXML.Instantiate().Q("InventoryItem");
            slotAItem.dataSource = GameManager.Instance.PlayerInstance.playerInventory.slotA.StoredItem();
            SlotAContainer.Add(slotAItem);
            if (IsInventoryOpen)
            {
                DragAndDropInventoryManipulator manipulatorA = new(slotAItem, this, true);
                slotAItem.RegisterCallback<PointerDownEvent>(delegate { SetSelectedItem(GameManager.Instance.PlayerInstance.playerInventory.slotA, true); });
            }

            //Slot B
            var SlotBContainer = SlotB.Q("ItemContainer");
            SlotBContainer.Clear();
            var slotBItem = InventoryItemUXML.Instantiate().Q("InventoryItem");
            slotBItem.dataSource = GameManager.Instance.PlayerInstance.playerInventory.slotB.StoredItem();
            SlotBContainer.Add(slotBItem);
            if (IsInventoryOpen)
            {
                DragAndDropInventoryManipulator manipulatorB = new(slotBItem, this, true);
                slotBItem.RegisterCallback<PointerDownEvent>(delegate { SetSelectedItem(GameManager.Instance.PlayerInstance.playerInventory.slotB, true); });
            }
        }
        if (IsInventoryOpen)
        {
            var InventorySlotContainer = GameUI.rootVisualElement.Q("LeftSide").Q("PlayerWeapons");
            //Slot A Inventory
            var SlotAContainer = InventorySlotContainer.Q("SlotA").Q("ItemContainer");
            SlotAContainer.Clear();
            var slotAItem = InventoryItemUXML.Instantiate().Q("InventoryItem");
            slotAItem.dataSource = GameManager.Instance.PlayerInstance.playerInventory.slotA.StoredItem();
            SlotAContainer.Add(slotAItem);
            if (IsInventoryOpen)
            {
                DragAndDropInventoryManipulator manipulatorA = new(slotAItem, this, true);
                slotAItem.RegisterCallback<PointerDownEvent>(delegate { SetSelectedItem(GameManager.Instance.PlayerInstance.playerInventory.slotA, true); });
            }

            //Slot B Inventory
            var SlotBContainer = InventorySlotContainer.Q("SlotB").Q("ItemContainer");
            SlotBContainer.Clear();
            var slotBItem = InventoryItemUXML.Instantiate().Q("InventoryItem");
            slotBItem.dataSource = GameManager.Instance.PlayerInstance.playerInventory.slotB.StoredItem();
            SlotBContainer.Add(slotBItem);
            if (IsInventoryOpen)
            {
                DragAndDropInventoryManipulator manipulatorB = new(slotBItem, this, true);
                slotBItem.RegisterCallback<PointerDownEvent>(delegate { SetSelectedItem(GameManager.Instance.PlayerInstance.playerInventory.slotB, true); });
            }
        }
    }

    public void BuildTasks()
    {
        //  todo: set data source as player instance tasklist
        // assign taskone -> tasktwo -> taskthree
        TaskOne = TasksPageLeft.Q("ScaleContainer").Q("TaskOneContainer");
        TaskTwo = TasksPageLeft.Q("ScaleContainer").Q("TaskTwoContainer");
        TaskThree = TasksPageLeft.Q("ScaleContainer").Q("TaskThreeContainer");

        TaskOne.dataSource = GameManager.Instance.PlayerInstance.taskList.TaskOne;
        TaskTwo.dataSource = GameManager.Instance.PlayerInstance.taskList.TaskTwo;
        TaskThree.dataSource = GameManager.Instance.PlayerInstance.taskList.TaskThree;

        // gets difficulty, may need to convert difficulty into string
        TaskOne.Q("DifficultyTitle").dataSource = GameManager.Instance.PlayerInstance.taskList.TaskOne.taskTitle;
        TaskTwo.Q("DifficultyTitle").dataSource = GameManager.Instance.PlayerInstance.taskList.TaskTwo.taskTitle;
        TaskThree.Q("DifficultyTitle").dataSource = GameManager.Instance.PlayerInstance.taskList.TaskThree.taskTitle;

        // Task instructive text
        TaskOne.Q("HorizContainer").Q("QuotaTitle").dataSource = GameManager.Instance.PlayerInstance.taskList.TaskOne.taskText;
        TaskTwo.Q("HorizContainer").Q("QuotaTitle").dataSource = GameManager.Instance.PlayerInstance.taskList.TaskTwo.taskText;
        TaskThree.Q("HorizContainer").Q("QuotaTitle").dataSource = GameManager.Instance.PlayerInstance.taskList.TaskThree.taskText;

        // Quota Counter
        TaskOne.Q("HorizContainer").Q("QuotaValue").dataSource = GameManager.Instance.PlayerInstance.taskList.TaskOne;
        TaskTwo.Q("HorizContainer").Q("QuotaValue").dataSource = GameManager.Instance.PlayerInstance.taskList.TaskTwo;
        TaskThree.Q("HorizContainer").Q("QuotaValue").dataSource = GameManager.Instance.PlayerInstance.taskList.TaskThree;

        //Complete Tab Texture
        //TaskOne.Q("PullTab").style.backgroundImage = new StyleBackground(AssetDatabase.LoadAssetAtPath()

        // Task Converter Binding
        //var taskOneBGBinding = new DataBinding();
        //var taskTwoBGBinding = new DataBinding();
        //var taskThreeBGBinding = new DataBinding();
        //if (ConverterGroups.TryGetConverterGroup("TaskBackgroundOnCompleteConverter", out var bgConverter))
        //{
        //    taskOneBGBinding.ApplyConverterGroupToUI(bgConverter);
        //    taskTwoBGBinding.ApplyConverterGroupToUI(bgConverter);
        //    taskThreeBGBinding.ApplyConverterGroupToUI(bgConverter);
        //}
        //taskOneBGBinding.dataSource = GameManager.Instance.PlayerInstance.taskList.TaskOne.TaskComplete;
        //TaskOne.Q("PullTab").SetBinding("style.backgroundImage", taskOneBGBinding);

        //taskTwoBGBinding.dataSource = GameManager.Instance.PlayerInstance.taskList.TaskTwo.TaskComplete;
        //TaskTwo.Q("PullTab").SetBinding("style.backgroundImage", taskTwoBGBinding);

        //taskThreeBGBinding.dataSource = GameManager.Instance.PlayerInstance.taskList.TaskThree.TaskComplete;
        //TaskThree.Q("PullTab").SetBinding("style.backgroundImage", taskThreeBGBinding);

        ShowPullTab(1);
        ShowPullTab(2);
        ShowPullTab(3);
        HideCheckedPullTab(1);
        HideCheckedPullTab(2);
        HideCheckedPullTab(3);

    }

    //Show the checked pull tab element, called when task is complete
    public void ShowCheckedPullTab(int taskNum)
    {
        TaskOne = TasksPageLeft.Q("ScaleContainer").Q("TaskOneContainer");
        TaskTwo = TasksPageLeft.Q("ScaleContainer").Q("TaskTwoContainer");
        TaskThree = TasksPageLeft.Q("ScaleContainer").Q("TaskThreeContainer");

        if (taskNum == 1)
        {

            TaskOne.Q("CheckedPullTab").schedule.Execute(() =>
            {
                TaskOne.Q("CheckedPullTab").RemoveFromClassList("PageInactive");
                TaskOne.Q("CheckedPullTab").AddToClassList("PageActive");
                TaskOne.Q("CheckedPullTab").Focus();
            }).ExecuteLater(0);
        }
        else if (taskNum == 2)
        {
            TaskTwo.Q("CheckedPullTab").schedule.Execute(() =>
            {
                TaskTwo.Q("CheckedPullTab").RemoveFromClassList("PageInactive");
                TaskTwo.Q("CheckedPullTab").AddToClassList("PageActive");
                TaskTwo.Q("CheckedPullTab").Focus();
            }).ExecuteLater(0);
        }
        else if (taskNum == 3)
        {
            TaskThree.Q("CheckedPullTab").schedule.Execute(() =>
            {
                TaskThree.Q("CheckedPullTab").RemoveFromClassList("PageInactive");
                TaskThree.Q("CheckedPullTab").AddToClassList("PageActive");
                TaskThree.Q("CheckedPullTab").Focus();
            }).ExecuteLater(0);
        }
    }

    public void HideCheckedPullTab(int taskNum)
    {
        TaskOne = TasksPageLeft.Q("ScaleContainer").Q("TaskOneContainer");
        TaskTwo = TasksPageLeft.Q("ScaleContainer").Q("TaskTwoContainer");
        TaskThree = TasksPageLeft.Q("ScaleContainer").Q("TaskThreeContainer");

        if (taskNum == 1)
        {
            TaskOne.Q("CheckedPullTab").RemoveFromClassList("PageActive");
            TaskOne.Q("CheckedPullTab").AddToClassList("PageInactive");
        }
        else if (taskNum == 2)
        {
            TaskTwo.Q("CheckedPullTab").RemoveFromClassList("PageActive");
            TaskTwo.Q("CheckedPullTab").AddToClassList("PageInactive");
        }
        else if (taskNum == 3)
        {
            TaskThree.Q("CheckedPullTab").RemoveFromClassList("PageActive");
            TaskThree.Q("CheckedPullTab").AddToClassList("PageInactive");
        }
    }

    public void ShowPullTab(int taskNum)
    {
        TaskOne = TasksPageLeft.Q("ScaleContainer").Q("TaskOneContainer");
        TaskTwo = TasksPageLeft.Q("ScaleContainer").Q("TaskTwoContainer");
        TaskThree = TasksPageLeft.Q("ScaleContainer").Q("TaskThreeContainer");

        if (taskNum == 1)
        {

            TaskOne.Q("PullTab").schedule.Execute(() =>
            {
                TaskOne.Q("PullTab").RemoveFromClassList("PageInactive");
                TaskOne.Q("PullTab").AddToClassList("PageActive");
                TaskOne.Q("PullTab").Focus();
            }).ExecuteLater(0);
        }
        else if (taskNum == 2)
        {
            TaskTwo.Q("PullTab").schedule.Execute(() =>
            {
                TaskTwo.Q("PullTab").RemoveFromClassList("PageInactive");
                TaskTwo.Q("PullTab").AddToClassList("PageActive");
                TaskTwo.Q("PullTab").Focus();
            }).ExecuteLater(0);
        }
        else if (taskNum == 3)
        {
            TaskThree.Q("PullTab").schedule.Execute(() =>
            {
                TaskThree.Q("PullTab").RemoveFromClassList("PageInactive");
                TaskThree.Q("PullTab").AddToClassList("PageActive");
                TaskThree.Q("PullTab").Focus();
            }).ExecuteLater(0);
        }
    }

    public void HidePullTab(int taskNum)
    {
        TaskOne = TasksPageLeft.Q("ScaleContainer").Q("TaskOneContainer");
        TaskTwo = TasksPageLeft.Q("ScaleContainer").Q("TaskTwoContainer");
        TaskThree = TasksPageLeft.Q("ScaleContainer").Q("TaskThreeContainer");

        if (taskNum == 1)
        {
            TaskOne.Q("PullTab").RemoveFromClassList("PageActive");
            TaskOne.Q("PullTab").AddToClassList("PageInactive");
        }
        else if (taskNum == 2)
        {
            TaskTwo.Q("PullTab").RemoveFromClassList("PageActive");
            TaskTwo.Q("PullTab").AddToClassList("PageInactive");
        }
        else if (taskNum == 3)
        {
            TaskThree.Q("PullTab").RemoveFromClassList("PageActive");
            TaskThree.Q("PullTab").AddToClassList("PageInactive");
        }
    }


    public void BuildWeaponCompactorSlots(VisualElement elementWithSlots,InventorySlot Slot_0, InventorySlot Slot_1 = null)
    {
        ItemSlot_0 = elementWithSlots.Q("Slot_0");

        ItemSlotDefaultColor = ItemSlot_0.style.backgroundColor;
        //Slot A
        var SlotAContainer = this.ItemSlot_0.Q("Slot_0");
        SlotAContainer.Clear();
        var slotAItem = InventoryItemUXML.Instantiate().Q("InventoryItem");
        slotAItem.dataSource = Slot_0.StoredItem();
        this.ItemSlot_0.dataSource = Slot_0;
        SlotAContainer.Add(slotAItem);
        DragAndDropInventoryManipulator manipulatorA = new(slotAItem, this, true);
        slotAItem.RegisterCallback<PointerDownEvent>(delegate { SetSelectedItem(Slot_0, true); });

        if (Slot_1 != null)//check if only one slot
        {
            ItemSlot_1 = elementWithSlots.Q("Slot_1");
            //Slot B
            var SlotBContainer = this.ItemSlot_1.Q("Slot_1");
            SlotBContainer.Clear();
            var slotBItem = InventoryItemUXML.Instantiate().Q("InventoryItem");
            slotBItem.dataSource = Slot_1.StoredItem();
            this.ItemSlot_1.dataSource = Slot_1;
            SlotBContainer.Add(slotBItem);
            DragAndDropInventoryManipulator manipulatorB = new(slotBItem, this, true);
            slotBItem.RegisterCallback<PointerDownEvent>(delegate { SetSelectedItem(Slot_1, true); });
        }
    }

    public void ShowInventoryPage(long delayTime = 0)
    {
        SideMenuTabs.Q("InventoryTab").RemoveFromClassList("TabInactive");
        SideMenuTabs.Q("InventoryTab").AddToClassList("TabActive");
        InventoryPageLeft.schedule.Execute(() =>
        {
            InventoryPageLeft.RemoveFromClassList("PageInactive");
            InventoryPageLeft.AddToClassList("PageActive");
            InventoryPageLeft.Focus();
        }).ExecuteLater(delayTime);
        InventoryPageRight.schedule.Execute(() =>
        {
            InventoryPageRight.RemoveFromClassList("PageInactive");
            InventoryPageRight.AddToClassList("PageActive");
        }).ExecuteLater(delayTime / 2);

        BuildInventoryGrid(GameUI.rootVisualElement.Q("LeftSide"));
        BuildAbilitySlots();
        ActivePage = SideMenuPages.Inventory;

        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UIPageflip));
    }
    public void HideInventoryPage()
    {
        SideMenuTabs.Q("InventoryTab").RemoveFromClassList("TabActive");
        SideMenuTabs.Q("InventoryTab").AddToClassList("TabInactive");
        InventoryPageLeft.RemoveFromClassList("PageActive");
        InventoryPageLeft.AddToClassList("PageInactive");
        InventoryPageRight.RemoveFromClassList("PageActive");
        InventoryPageRight.AddToClassList("PageInactive");
        BuildAbilitySlots();
    }


    public void ShowStatusPage(long delayTime = 0)
    {
        SideMenuTabs.Q("StatusTab").RemoveFromClassList("TabInactive");
        SideMenuTabs.Q("StatusTab").AddToClassList("TabActive");
        StatusPageLeft.schedule.Execute(() =>
        {
            StatusPageLeft.RemoveFromClassList("PageInactive");
            StatusPageLeft.AddToClassList("PageActive");
            StatusPageLeft.Focus();
        }).ExecuteLater(delayTime);

        StatusPageRight.schedule.Execute(() =>
        {
            StatusPageRight.RemoveFromClassList("PageInactive");
            StatusPageRight.AddToClassList("PageActive");
        }).ExecuteLater(delayTime / 2);

        ActivePage = SideMenuPages.Status;
        BuildBuffsList();

        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UIPageflip));
    }
    public void HideStatusPage()
    {
        SideMenuTabs.Q("StatusTab").RemoveFromClassList("TabActive");
        SideMenuTabs.Q("StatusTab").AddToClassList("TabInactive");
        StatusPageLeft.RemoveFromClassList("PageActive");
        StatusPageLeft.AddToClassList("PageInactive");
        StatusPageRight.RemoveFromClassList("PageActive");
        StatusPageRight.AddToClassList("PageInactive");
    }

    public void ShowPausePage(long delayTime = 0)
    {
        SideMenuTabs.Q("PauseTab").RemoveFromClassList("TabInactive");
        SideMenuTabs.Q("PauseTab").AddToClassList("TabActive");
        PausePageLeft.schedule.Execute(() =>
        {
            PausePageLeft.RemoveFromClassList("PageInactive");
            PausePageLeft.AddToClassList("PageActive");
        }).ExecuteLater(delayTime);
        PausePageRight.schedule.Execute(() =>
        {
            PausePageRight.RemoveFromClassList("PageInactive");
            PausePageRight.AddToClassList("PageActive");
        }).ExecuteLater(delayTime / 2);
        PausePageRight.schedule.Execute(() =>
        {
            PausePageRight.Q("OptionsButton").Focus();
        }).ExecuteLater((delayTime) + 1);
        ActivePage = SideMenuPages.Pause;

        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UIPageflip));
    }
    public void HidePausePage()
    {
        SideMenuTabs.Q("PauseTab").RemoveFromClassList("TabActive");
        SideMenuTabs.Q("PauseTab").AddToClassList("TabInactive");
        PausePageLeft.RemoveFromClassList("PageActive");
        PausePageLeft.AddToClassList("PageInactive");
        PausePageRight.RemoveFromClassList("PageActive");
        PausePageRight.AddToClassList("PageInactive");
    }

    public void ShowTasksPage(long delayTime = 0)
    {
        SideMenuTabs.Q("TasksTab").RemoveFromClassList("TabInactive");
        SideMenuTabs.Q("TasksTab").AddToClassList("TabActive");
        TasksPageLeft.schedule.Execute(() =>
        {
            TasksPageLeft.RemoveFromClassList("PageInactive");
            TasksPageLeft.AddToClassList("PageActive");
        }).ExecuteLater(delayTime);
        TasksPageRight.schedule.Execute(() =>
        {
            TasksPageRight.RemoveFromClassList("PageInactive");
            TasksPageRight.AddToClassList("PageActive");
        }).ExecuteLater(delayTime / 2);

        ActivePage = SideMenuPages.Tasks;

        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UIPageflip));
    }

    public void HideTasksPage()
    {
        SideMenuTabs.Q("TasksTab").RemoveFromClassList("TabActive");
        SideMenuTabs.Q("TasksTab").AddToClassList("TabInactive");
        TasksPageLeft.RemoveFromClassList("PageActive");
        TasksPageLeft.AddToClassList("PageInactive");
        TasksPageRight.RemoveFromClassList("PageActive");
        TasksPageRight.AddToClassList("PageInactive");
    }

    void OpenSideMenu()
    {
        IsInventoryOpen = true;
        SideMenu.AddToClassList("Active");
        SideMenu.RemoveFromClassList("Inactive");
    }

    void CloseSideMenu()
    {
        IsInventoryOpen = false;
        SideMenu.AddToClassList("Inactive");
        SideMenu.RemoveFromClassList("Active");
    }

    //Sets the selected item in the inventory screen
    void SetSelectedItem(InventorySlot slot, bool FromEquipmentSlot)
    {
        if (slot.isOccupied())
        {
            SelectedItem = slot;
            ItemDescriptionContainer.dataSource = slot;
            ItemDescriptionContainer.Q("ItemDesc").dataSource = slot.StoredItem().myDefinition;
            ItemDescriptionContainer.Q("TopPanelContainer").dataSource = SelectedItem.StoredItem();

            if (SelectedItem.StoredItem().myDefinition is WeaponDefinition wd)
            {
                ItemDescriptionContainer.Q("TopPanelContainer").Q("Type").dataSource = wd;
                ItemDescriptionContainer.Q("TopPanelContainer").Q("WeaponStatContainer").dataSource = SelectedItem.StoredItem() as WeaponInstance;
                ItemDescriptionContainer.Q("TopPanelContainer").Q("Cooldown").dataSource = wd;

                UseItemButton.style.display = DisplayStyle.None;
                if (FromEquipmentSlot)
                {
                    ItemDescriptionContainer.Q("EquipLabel").style.display = DisplayStyle.None;
                    EquipSlotAButton.style.display = DisplayStyle.None;
                    EquipSlotBButton.style.display = DisplayStyle.None;
                    UnequipItemButton.style.display = DisplayStyle.Flex;
                }
                else
                {
                    ItemDescriptionContainer.Q("EquipLabel").style.display = DisplayStyle.Flex;
                    EquipSlotAButton.style.display = DisplayStyle.Flex;
                    EquipSlotBButton.style.display = DisplayStyle.Flex;
                    UnequipItemButton.style.display = DisplayStyle.None;
                }

                //show weapon specific info here
                ItemDescriptionContainer.Q("Type").style.visibility = Visibility.Visible;
                ItemDescriptionContainer.Q("Rarity").style.visibility = Visibility.Visible;
                ItemDescriptionContainer.Q("WeaponStatContainer").style.visibility = Visibility.Visible;
            }
            else
            {
                UseItemButton.style.display = DisplayStyle.Flex;
                ItemDescriptionContainer.Q("EquipLabel").style.display = DisplayStyle.None;
                EquipSlotAButton.style.display = DisplayStyle.None;
                EquipSlotBButton.style.display = DisplayStyle.None;

                ItemDescriptionContainer.Q("Type").style.visibility = Visibility.Hidden;
                ItemDescriptionContainer.Q("Rarity").style.visibility = Visibility.Hidden;
                ItemDescriptionContainer.Q("WeaponStatContainer").style.visibility = Visibility.Hidden;
            }
            TossItemButton.style.display = DisplayStyle.Flex;
            ItemDescriptionContainer.style.display = DisplayStyle.Flex;
            IsSelectedItemFromEquipmentSlot = FromEquipmentSlot;

            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UISelect));
        }
        else
        {
            ClearSelectedItem();
        }
    }

    //hides all selected item interactions
    void ClearSelectedItem()
    {
        SelectedItem = null;
        IsSelectedItemFromEquipmentSlot = false;
        ItemDescriptionContainer.style.display = DisplayStyle.None;
        UseItemButton.style.display = DisplayStyle.None;
        EquipSlotAButton.style.display = DisplayStyle.None;
        EquipSlotBButton.style.display = DisplayStyle.None;
        TossItemButton.style.display = DisplayStyle.None;
        UnequipItemButton.style.display = DisplayStyle.None;
    }
    void UseSelectedItem()
    {
        //use the item
        //not implemented yet!
    }

    //Unequips the selected item, if there's room in the inventory
    void UnequipSelectedItem()
    {
        if (SelectedItem != null && SelectedItem.isOccupied() && IsSelectedItemFromEquipmentSlot)
        {
            if (GameManager.Instance.PlayerInstance.inventory.Add(SelectedItem.StoredItem()))
            {
                SelectedItem.UnequipItem(GameManager.Instance.PlayerInstance.honkObject.playerHand);
                SelectedItem.RemoveItem(false);
                ClearSelectedItem();
                BuildInventoryGrid(GameUI.rootVisualElement.Q("LeftSide"));
                BuildAbilitySlots();
                ReinitializeWeaponSlots();
            }
        }
    }

    //Equips an item to another slot, equipmentSlot should only be slotA or slotB
    void EquipItemToSlot(InventorySlot originSlot, InventorySlot destinationSlot, bool FromAbilitySlot)
    {
        int bp = 1;
        //We can't equip a nothing
        if (!originSlot.isOccupied())
            return;

        ItemInstance? destinationSlotItem = null;
        bool isSlotB = destinationSlot == GameManager.Instance.PlayerInstance.playerInventory.slotB;
        bool isFromSlotB = originSlot == GameManager.Instance.PlayerInstance.playerInventory.slotB;
        //Remove the item from the destination slot
        if (destinationSlot.isOccupied())
        {
            destinationSlotItem = destinationSlot.StoredItem();
            if (originSlot != ItemSlot_0?.dataSource && originSlot != ItemSlot_1?.dataSource)//Ver.  1.1.5 check if slot is the player equip slot
                destinationSlot.UnequipItem(GameManager.Instance.PlayerInstance.honkObject.playerHand);
            destinationSlot.RemoveItem();
        }
        if (originSlot != ItemSlot_0?.dataSource && originSlot != ItemSlot_1?.dataSource)//Ver.  1.1.5
        {
            originSlot.UnequipItem(GameManager.Instance.PlayerInstance.honkObject.playerHand);
        }
        //Store the origin item in the destination and remove it from where it came from
        destinationSlot.StoreItem(originSlot.StoredItem());
        originSlot.RemoveItem();
        if (destinationSlot != ItemSlot_0?.dataSource && destinationSlot != ItemSlot_1?.dataSource)//Ver.  1.1.5
        {
            destinationSlot.EquipItem(GameManager.Instance.PlayerInstance.honkObject.playerHand, false, GameManager.Instance.PlayerInstance.honkObject.playerOffhand);
            if (GameManager.Instance.PlayerInstance.playerInventory.slotA.StoredItem() != null)
                GameManager.Instance.PlayerInstance.playerInventory.slotA.EquipItem(GameManager.Instance.PlayerInstance.honkObject.playerHand, false, GameManager.Instance.PlayerInstance.honkObject.playerOffhand);

            ReinitializeWeaponSlots();
        }

        //If the destination slot was occupied, store the item here
        if (destinationSlotItem != null)
        {
            originSlot.StoreItem(destinationSlotItem);
        }

        //Re-Initialize UI
        BuildInventoryGrid(GameUI.rootVisualElement.Q("LeftSide"));
        BuildAbilitySlots();
        SetSelectedItem(destinationSlot, FromAbilitySlot);

        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.UIEquip));
    }

    //removes item from inventory
    public void TossSelectedItem()
    {
        if (SelectedItem != null)
        {
            if (SelectedItem.isOccupied() && IsSelectedItemFromEquipmentSlot)
            {
                SelectedItem.UnequipItem(GameManager.Instance.PlayerInstance.honkObject.playerHand);
            }
            SelectedItem.RemoveItem(true);
            ClearSelectedItem();
            BuildInventoryGrid(GameUI.rootVisualElement.Q("LeftSide"));
            BuildAbilitySlots();

            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.EquipItem));
        }
    }

    //Swaps the data of two item slots
    public void SwapItemSlots(VisualElement SlotA, VisualElement SlotB, bool FromAbilitySlot, bool fromOther = false)
    {
        int bp = 1;
        try
        {
            InventorySlot A = null;
            if (SlotA != null)
            {
                if (FromAbilitySlot)
                {
                    A = (InventorySlot)SlotA.parent.parent.Q("ScaleContainer")?.dataSource;
                    A.UnequipItem(GameManager.Instance.PlayerInstance.honkObject.playerHand);
                }
                else if (fromOther)//Ver.  1.1.5
                {
                    if (SlotA == ItemSlot_0)
                    {
                        A = (InventorySlot)ItemSlot_0?.dataSource;
                    }
                    else if (SlotA == ItemSlot_1)
                    {
                        A = (InventorySlot)ItemSlot_1?.dataSource;
                    }
                }
                else
                {
                    A = (InventorySlot)SlotA.Q("Background")?.dataSource;
                }
            }
            if (A != null && A.isOccupied())
            {
                InventorySlot B = (InventorySlot)SlotB.Q("Background").dataSource;
                if (FromAbilitySlot)
                {
                    if (!B.isOccupied() || (B.isOccupied() && B.StoredItem().myDefinition.IsConvertibleTo<WeaponDefinition>(true)))
                    {
                        A.UnequipItem(GameManager.Instance.PlayerInstance.honkObject.playerHand);
                        ItemInstance temp = A.StoredItem();

                        A.RemoveItem();
                        if (B.StoredItem() != null)
                        {
                            A.StoreItem(B.StoredItem());
                            B.RemoveItem();
                        }
                        B.StoreItem(temp);
                    }
                }
                else
                {
                    ItemInstance temp = A.StoredItem();
                    A.RemoveItem();
                    if (B.StoredItem() != null)
                    {
                        A.StoreItem(B.StoredItem());
                        B.RemoveItem();
                    }

                    B.StoreItem(temp);
                }
                SetSelectedItem(B, FromAbilitySlot);

            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Could not swap dragged item! Details:" + ex.Message);

        }
        VisualElement visualElement = null;
        if (IsInventoryOpen)
        {
            visualElement = GameUI.rootVisualElement.Q("LeftSide");
        }
        else if (WeaponCompactorContainer.ClassListContains("Active"))//Ver.  1.1.5
        {
            visualElement = WeaponCompactorContainer;
            BuildWeaponCompactorSlots(visualElement, (InventorySlot)ItemSlot_0.dataSource, (InventorySlot)ItemSlot_1.dataSource);
        }
        else if (RecyclingBinContainer.ClassListContains("Active"))//Ver.  1.1.5
        {
            visualElement = RecyclingBinContainer;
            Label xpLabel = RecyclingBinContainer.Q<Label>("XPAmountText");
            for (int i = 0; i < 2; i++)
            {
                xpLabel.RemoveFromClassList("XPAnim_" + i);
            }
            BuildWeaponCompactorSlots(visualElement, (InventorySlot)ItemSlot_0.dataSource);
        }
        BuildInventoryGrid(visualElement);
        BuildAbilitySlots();
        ReinitializeWeaponSlots();

        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.SwapItem));
    }

    //handles dragging an item onto Slot A or Slot B
    public void EquipDraggedItem(VisualElement ItemSlot, VisualElement EquipmentSlot, bool FromAbilitySlot)
    {
        try
        {
            InventorySlot A = null;
            if (ItemSlot != null)
            {

                if (FromAbilitySlot)
                {
                    A = (InventorySlot)ItemSlot.parent.parent.Q("ScaleContainer")?.dataSource;
                    //Ver.  1.1.5 check if slot is the player equip slot
                    if (ItemSlot == ItemSlot_0)
                    {
                        A = (InventorySlot)ItemSlot_0?.dataSource;
                    }
                    if (ItemSlot == ItemSlot_1)
                    {
                        A = (InventorySlot)ItemSlot_1?.dataSource;
                    }

                }
                else
                {
                    A = (InventorySlot)ItemSlot.Q("Background")?.dataSource;
                }
            }
            if (EquipmentSlot != null)
            {
                InventorySlot B = (InventorySlot)EquipmentSlot.Q("ScaleContainer")?.dataSource;
                //Ver.  1.1.5 check if slot is the player equip slot
                if (EquipmentSlot == ItemSlot_0)
                {
                    B = (InventorySlot)ItemSlot_0?.dataSource;
                }
                if (EquipmentSlot == ItemSlot_1)
                {
                    B = (InventorySlot)ItemSlot_1?.dataSource;
                }


                if (A != null && B != null && A != B)
                {
                    EquipItemToSlot(A, B, FromAbilitySlot);
                }

            }
            else
            {
                Debug.LogError("Could not find target slot.");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Could not equip dragged item! Details:" + ex.Message);
        }
        VisualElement visualElement = null;
        if (IsInventoryOpen)
        {
            visualElement = GameUI.rootVisualElement.Q("LeftSide");
        }
        else if (WeaponCompactorContainer.ClassListContains("Active"))//Ver.  1.1.5
        {
            visualElement = WeaponCompactorContainer;
            if ((ItemSlot_0?.dataSource as InventorySlot).isOccupied())
                ItemSlot_0.style.backgroundColor = ItemSlotDefaultColor;
            if ((ItemSlot_1?.dataSource as InventorySlot).isOccupied())
                ItemSlot_1.style.backgroundColor = ItemSlotDefaultColor;
            BuildWeaponCompactorSlots(visualElement, (InventorySlot)ItemSlot_0.dataSource, (InventorySlot)ItemSlot_1.dataSource);
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.EquipItem));
        }
        else if (RecyclingBinContainer.ClassListContains("Active"))//Ver.  1.1.5
        {
            visualElement = RecyclingBinContainer;
            if ((ItemSlot_0?.dataSource as InventorySlot).isOccupied())
                ItemSlot_0.style.backgroundColor = ItemSlotDefaultColor;
            Label xpLabel = RecyclingBinContainer.Q<Label>("XPAmountText");
            for (int i = 0; i < 2; i++)
            {
                xpLabel.RemoveFromClassList("XPAnim_" + i);
            }
            BuildWeaponCompactorSlots(visualElement, (InventorySlot)ItemSlot_0.dataSource);
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.UI, EAudioAction.EquipItem));
        }
        BuildInventoryGrid(visualElement);
        BuildAbilitySlots();
    }

    //handles slot A being pressed while the inventory is opened,allowing the player to select the equipment slot while using a controller
    public void OnSlotA(CallbackContext context)
    {
        if (context.performed)
        {
            if (IsInventoryOpen && PlayerInputManager.Instance.controllerType == ControllerType.Controller)
            {
                if (GameManager.Instance.PlayerInstance.playerInventory.slotA.isOccupied())
                {
                    SetSelectedItem(GameManager.Instance.PlayerInstance.playerInventory.slotA, true);
                    ItemDescriptionContainer.Q("ItemActions").Query(classes: "button").Where(x => x.style.display == DisplayStyle.Flex).First()?.Focus();
                }
            }
        }
    }
    //handles slot B being pressed while the inventory is opened,allowing the player to select the equipment slot while using a controller

    public void OnSlotB(CallbackContext context)
    {
        if (context.performed)
        {
            if (IsInventoryOpen && PlayerInputManager.Instance.controllerType == ControllerType.Controller)
            {
                if (GameManager.Instance.PlayerInstance.playerInventory.slotB.isOccupied())
                {
                    SetSelectedItem(GameManager.Instance.PlayerInstance.playerInventory.slotB, true);
                    ItemDescriptionContainer.Q("ItemActions").Query(classes: "button").Where(x => x.style.display == DisplayStyle.Flex).First()?.Focus();
                }

            }
        }
    }

    public void OpenOptionsMenu()
    {
        OptionsMenuController?.SetActive(true);
    }


    public void SwapTab(float direction)
    {
        Debug.Log(direction);
        if (PlayerInputManager.Instance.controllerType == ControllerType.Controller)
        {
            if (IsInventoryOpen)
            {
                if (direction < 0.0f)
                {
                    switch (ActivePage)
                    {
                        case SideMenuPages.Pause:
                            OnStatusTabClicked();
                            break;
                        case SideMenuPages.Inventory:
                            OnPauseTabClicked();
                            break;
                        case SideMenuPages.Status:
                            OnInventoryTabClicked();
                            break;
                        case SideMenuPages.Tasks:
                            OnTasksTabClicked();
                            break;
                    }
                }
                else if (direction > 0.0f)
                {
                    switch (ActivePage)
                    {
                        case SideMenuPages.Pause:
                            OnInventoryTabClicked();
                            break;
                        case SideMenuPages.Inventory:
                            OnStatusTabClicked();
                            break;
                        case SideMenuPages.Status:
                            OnPauseTabClicked();
                            break;
                        case SideMenuPages.Tasks:
                            OnTasksTabClicked();
                            break;
                    }
                }
            }
        }
    }

    void OnDifficultyUpdated()
    {
        StatusBar.Query(className: "AccessibilityBarNumbers").ForEach(x => x.visible = GameManager.Instance.gameSettings.DisplayHealthBarNumbers);
    }

    public void ShowAblilityRewardScreen()
    {
        IsRewardScreenOpen = true;
        UpgradeAbility();
        AbilityRewardMenu.AddToClassList("Active");
        AbilityRewardMenu.RemoveFromClassList("Inactive");
        Camera.main.GetComponent<VisualEffect>().SendEvent("PlayRewardBurst");
        GameManager.Instance.PauseGame();
    }
    public void UpgradeAbility()
    {
        PlayerClass playerClass = GameManager.Instance.PlayerInstance.playerClass;

        //Setup currentLevel
        PlayerClass.EClassLevel currentLevel = PlayerClass.EClassLevel.Bronze;
        PlayerClassDefinition.RarityInfo abilityInfo;

        for (int i = 0; i < 2; i++)
        {
            if (i == (int)PlayerClass.EAbilities.Dash)
            {
                currentLevel = playerClass.DashLevel;
            }
            else if (i == (int)PlayerClass.EAbilities.Shield)
            {
                currentLevel = playerClass.ShieldLevel;
            }
            //Show next level
            if (currentLevel != PlayerClass.EClassLevel.Max)
                currentLevel++;
            //Get info on class level
            abilityInfo = GameManager.Instance.GetPlayer.classScript.GetRarityInfo(currentLevel, (PlayerClass.EAbilities)i);

            VisualElement rewardContainer = AbilityRewardMenu.Q("RewardContainer_" + i);
            rewardContainer.SetEnabled(true);
            //Set info
            rewardContainer.Q<VisualElement>("WeaponIcon").style.backgroundImage = abilityInfo.sprite.texture;
            rewardContainer.Q<Label>("Rarity").text = currentLevel.ToString();
            rewardContainer.Q<Label>("abilityDesc").text = abilityInfo.levelText;
            //Register button click
            rewardContainer.RegisterCallback<ClickEvent, PlayerClass.EAbilities>(AbilityUpgradeButton, (PlayerClass.EAbilities)i);
        }
    }

    public void AbilityUpgradeButton(ClickEvent evnt, PlayerClass.EAbilities abilityUpgrade)
    {
        GameManager.Instance.PlayerInstance.playerClass.UpgradeAbility(abilityUpgrade);
        HideAbilityRewardScreen();
    }

    public void HideAbilityRewardScreen()//Ver.  1.1.4
    {
        IsRewardScreenOpen = false;
        AbilityRewardMenu.AddToClassList("Inactive");
        AbilityRewardMenu.RemoveFromClassList("Active");
        GameManager.Instance.UnpauseGame();
    }

    public void ShowRewardScreen(List<ItemDefinition> itemsToDisplay, ItemsGeneric.EItemRarity forcedRarity = ItemsGeneric.EItemRarity.None)//Ver.  1.1.4
    {
        IsRewardScreenOpen = true;
        GenerateNewRewards(itemsToDisplay, forcedRarity);
        RewardMenu.AddToClassList("Active");
        RewardMenu.RemoveFromClassList("Inactive");
        Camera.main.GetComponent<VisualEffect>().SendEvent("PlayRewardBurst");
        GameManager.Instance.PauseGame();
    }
    public void HideRewardScreen()//Ver.  1.1.4
    {
        IsRewardScreenOpen = false;
        RewardMenu.AddToClassList("Inactive");
        RewardMenu.RemoveFromClassList("Active");
        GameManager.Instance.UnpauseGame();
    }
    private void GenerateNewRewards(List<ItemDefinition> itemsToDisplay, ItemsGeneric.EItemRarity forcedRarity = ItemsGeneric.EItemRarity.None)//Ver.  1.1.4
    {
        if (RewardButtonList == null)
        {
            RewardButtonList = new List<SItemRarityDefinition>();
        }
        RewardButtonList.Clear();

        //Setup rewards to display
        for (int i = 0; i < MAX_REWARDS; i++)
        {
            if (itemsToDisplay.Count < i)
            {
                break;
            }
            VisualElement rewardContainer = RewardMenu.Q("BodyContainer_" + i);
            rewardContainer.SetEnabled(true);
            DamageData? dd = null;
            rewardContainer.dataSource = itemsToDisplay[i];
            if (itemsToDisplay[i] is WeaponDefinition wD)
            {
                WeaponInstance wI = new WeaponInstance(wD);
                dd = new DamageData(wI);
                dd = WeaponInstance.StaticAdjustParametersByRarity(forcedRarity, dd.Value);
                rewardContainer.dataSource = dd;
            }
            rewardContainer.Q<VisualElement>("WeaponIcon").style.backgroundImage = itemsToDisplay[i].icon.texture;
            rewardContainer.Q<Label>("Rarity").text = forcedRarity.ToString();
            rewardContainer.Q<Label>("Cooldown").dataSource = itemsToDisplay[i];
            rewardContainer.Q<Label>("ItemDesc").dataSource = itemsToDisplay[i];
            rewardContainer.Q<Label>("Type").dataSource = itemsToDisplay[i];
            rewardContainer.Q<Label>("TitleText").dataSource = itemsToDisplay[i];
            SItemRarityDefinition itemRarityDefinition = new SItemRarityDefinition();
            itemRarityDefinition.itemDetailContainer = rewardContainer;
            itemRarityDefinition.itemDefinition = itemsToDisplay[i];
            itemRarityDefinition.itemRarity = forcedRarity;
            if(dd != null)
            {
                itemRarityDefinition.itemDamageData = dd.Value;
            }
            RewardButtonList.Add(itemRarityDefinition);
            rewardContainer.RegisterCallback<ClickEvent, SItemRarityDefinition>(GiveChoosenReward, itemRarityDefinition);
        }
    }
    private void GiveChoosenReward(ClickEvent evnt, SItemRarityDefinition itemRarityDefinition)//Ver.  1.1.4
    {
        foreach (var rewardContainer in RewardButtonList)
        {
            rewardContainer.itemDetailContainer.UnregisterCallback<ClickEvent, SItemRarityDefinition>(GiveChoosenReward);
        }
        //give chosen item to the players inventory
        switch (itemRarityDefinition.itemDefinition.itemType)
        {
            case ItemsGeneric.EItemType.None:
                break;
            case ItemsGeneric.EItemType.Consumable:
            case ItemsGeneric.EItemType.Generic:
                ItemInstance itemIns = SharedTools.CreateItemInstance(itemRarityDefinition.itemDefinition);
                itemIns.itemRarity = itemRarityDefinition.itemRarity;
                if (!GameManager.Instance.PlayerInstance.inventory.Add(itemIns))
                {
                    //TODO maybe add this to inventory logic
                    //Spawn item on ground if inventory is full
                    ProgressionManager.Instance.ItemSpawner.Spawn(itemRarityDefinition.itemDefinition, 1, playerObjectInstance.transform.position, playerObjectInstance.transform.rotation, true, itemRarityDefinition.itemRarity);
                }
                break;
            case ItemsGeneric.EItemType.Weapon:
                WeaponInstance weaponIns = SharedTools.CreateWeaponInstance((WeaponDefinition)itemRarityDefinition.itemDefinition);
                weaponIns.itemRarity = itemRarityDefinition.itemRarity;
                weaponIns.DamageData = itemRarityDefinition.itemDamageData;
                if (!GameManager.Instance.PlayerInstance.inventory.Add(weaponIns))
                {
                    //Spawn item on ground if inventory is full
                    ProgressionManager.Instance.ItemSpawner.Spawn((WeaponDefinition)itemRarityDefinition.itemDefinition, 1, playerObjectInstance.transform.position, playerObjectInstance.transform.rotation, true, itemRarityDefinition.itemRarity);
                }
                break;
            case ItemsGeneric.EItemType.Buff:
                BuffInstance buffIns = SharedTools.CreateBuffInstance((BuffDefinition)itemRarityDefinition.itemDefinition);
                buffIns.itemRarity = itemRarityDefinition.itemRarity;
                if (!GameManager.Instance.PlayerInstance.inventory.Add(buffIns))
                {
                    //Spawn item on ground if inventory is full
                    ProgressionManager.Instance.ItemSpawner.Spawn(itemRarityDefinition.itemDefinition, 1, playerObjectInstance.transform.position, playerObjectInstance.transform.rotation, true, itemRarityDefinition.itemRarity);
                }
                break;
            default:
                break;
        }
        HideRewardScreen();
        RegenHudTaskList();
    }

    public void ShowItemAddedMessage(ItemDefinition def)
    {
        if (!IsInventoryOpen)
        {
            SideMenu.Q("InventoryTab").AddToClassList("TabMessage");
            SideMenu.Q("InventoryTab").Q("ItemAddedMessageContainer").dataSource = def;
            SideMenu.Q("InventoryTab").Q("ItemIcon").style.display = DisplayStyle.Flex;
            SideMenu.Q("InventoryTab").Q("ItemName").style.display = DisplayStyle.Flex;
            (SideMenu.Q("InventoryTab").Q("ItemAddedMessage") as Label).text = "Added to inventory.";

            SideMenu.Q("InventoryTab").schedule.Execute(() =>
            {
                SideMenu.Q("InventoryTab").RemoveFromClassList("TabMessage");

            }).ExecuteLater(1500);

        }
    }
    public void ShowInventoryFullMessage()
    {
        if (!IsInventoryOpen)
        {
            SideMenu.Q("InventoryTab").AddToClassList("TabMessage");
            (SideMenu.Q("InventoryTab").Q("ItemAddedMessage") as Label).text = "Inventory Full!";
            SideMenu.Q("InventoryTab").Q("ItemIcon").style.display = DisplayStyle.None;
            SideMenu.Q("InventoryTab").Q("ItemName").style.display = DisplayStyle.None;

            SideMenu.Q("InventoryTab").schedule.Execute(() =>
            {
                SideMenu.Q("InventoryTab").RemoveFromClassList("TabMessage");

            }).ExecuteLater(1500);

        }
    }

    void BuildBuffsList()
    {
        StatusPageRight.Q("BuffsList").Clear();
        //so stat buffs is a list of statbuffs structs,
        //that struct contains a dictionary that holds each type and value that this buff changes
        //with this current implementation, we don't actually know what these buffs are from.
        //for now, they'll be aggregated by their values, and presented as a summarry,
        //but later on I'd like to make this menu closer to a risk of rain style thing
        //where it's a list of icons w/ names and then a list of what they do
        //-FT

        Dictionary<EStats, int> aggregatedBuffs = new();

        foreach(StatBuffs sb in GameManager.Instance.PlayerInstance.statBuffs)
        {
            foreach(var buffKvp in sb.buffList)
            {
                if (aggregatedBuffs.ContainsKey(buffKvp.Key))
                {
                    aggregatedBuffs[buffKvp.Key] += buffKvp.Value;
                }
                else
                {
                    aggregatedBuffs.Add(buffKvp.Key,buffKvp.Value);
                }
            }
        }
        foreach(var buffKvp in aggregatedBuffs)
        {
            var buffElement = BuffEntryUXML.Instantiate();
            (buffElement.Q("BuffName") as Label).text = buffKvp.Key.ToString();
            (buffElement.Q("BuffAmount") as Label).text = buffKvp.Value.ToString();

            StatusPageRight.Q("BuffsList").Add(buffElement);
        }
    }

    // Prevents the weapons in the weapon slots from be uninitialized (purely to fix the weapon swap bug)
    private void ReinitializeWeaponSlots()
    {
        GameManager.Instance.PlayerInstance.honkObject.SwapSlots();
        GameManager.Instance.PlayerInstance.honkObject.SwapSlots();
    }

    public void RegenHudTaskList()
    {
        HudTaskListElement.Clear();
        if (OverworldMapManager.Instance.currentNodeType == ENodeType.Rest || GameManager.Instance.inTutorial ||
            ((GameManager.Instance.PlayerInstance.taskList.TaskOne == null || GameManager.Instance.PlayerInstance.taskList.TaskOne.Type == TaskType.Unknown) &&
            (GameManager.Instance.PlayerInstance.taskList.TaskTwo == null || GameManager.Instance.PlayerInstance.taskList.TaskTwo.Type == TaskType.Unknown) &&
            (GameManager.Instance.PlayerInstance.taskList.TaskThree == null || GameManager.Instance.PlayerInstance.taskList.TaskThree.Type == TaskType.Unknown)))
        {
            HudTaskListElement.parent.style.display = DisplayStyle.None;
            return;
        }
        else
        {
            HudTaskListElement.parent.style.display = DisplayStyle.Flex;

        }
        if (GameManager.Instance.PlayerInstance.taskList.TaskOne != null && GameManager.Instance.PlayerInstance.taskList.TaskOne.Type != TaskType.Unknown && !GameManager.Instance.PlayerInstance.taskList.TaskOne.RewardCollected)
        {
            VisualElement taskEntry = HudTaskUIDocument.Instantiate();

            (taskEntry.Q("ProgressText") as Label).text = ((int)GameManager.Instance.PlayerInstance.taskList.TaskOne.goalTracker).ToString();
            (taskEntry.Q("TotalText") as Label).text = GameManager.Instance.PlayerInstance.taskList.TaskOne.goalQuota.ToString();
            (taskEntry.Q("ObjectiveText") as Label).text = GameManager.Instance.PlayerInstance.taskList.TaskOne.taskText;

            if (GameManager.Instance.PlayerInstance.taskList.TaskOne.TaskComplete && GameManager.Instance.PlayerInstance.taskList.TaskOne.taskHasReward)
            {
                taskEntry.Q("RewardText").style.visibility = Visibility.Visible;
            }
            HudTaskListElement.Add(taskEntry);
        }
        if (GameManager.Instance.PlayerInstance.taskList.TaskTwo != null && GameManager.Instance.PlayerInstance.taskList.TaskTwo.Type != TaskType.Unknown && !GameManager.Instance.PlayerInstance.taskList.TaskTwo.RewardCollected)
        {
            VisualElement taskEntry = HudTaskUIDocument.Instantiate();

            (taskEntry.Q("ProgressText") as Label).text = ((int)GameManager.Instance.PlayerInstance.taskList.TaskTwo.goalTracker).ToString();
            (taskEntry.Q("TotalText") as Label).text = GameManager.Instance.PlayerInstance.taskList.TaskTwo.goalQuota.ToString();
            (taskEntry.Q("ObjectiveText") as Label).text = GameManager.Instance.PlayerInstance.taskList.TaskTwo.taskText;

            if (GameManager.Instance.PlayerInstance.taskList.TaskTwo.TaskComplete && GameManager.Instance.PlayerInstance.taskList.TaskTwo.taskHasReward)
            {
                taskEntry.Q("RewardText").style.visibility = Visibility.Visible;
            }
            HudTaskListElement.Add(taskEntry);
        }
        if (GameManager.Instance.PlayerInstance.taskList.TaskThree != null && GameManager.Instance.PlayerInstance.taskList.TaskThree.Type != TaskType.Unknown && !GameManager.Instance.PlayerInstance.taskList.TaskThree.RewardCollected)
        {
            VisualElement taskEntry = HudTaskUIDocument.Instantiate();

            (taskEntry.Q("ProgressText") as Label).text = ((int)GameManager.Instance.PlayerInstance.taskList.TaskThree.goalTracker).ToString();
            (taskEntry.Q("TotalText") as Label).text = GameManager.Instance.PlayerInstance.taskList.TaskThree.goalQuota.ToString();
            (taskEntry.Q("ObjectiveText") as Label).text = GameManager.Instance.PlayerInstance.taskList.TaskThree.taskText;
            if (GameManager.Instance.PlayerInstance.taskList.TaskThree.TaskComplete && GameManager.Instance.PlayerInstance.taskList.TaskThree.taskHasReward)
            {
                taskEntry.Q("RewardText").style.visibility = Visibility.Visible;
            }
            HudTaskListElement.Add(taskEntry);
        }

        TasksPageLeft.Q("ScaleContainer").dataSource = GameManager.Instance.PlayerInstance.taskList;
    }
}