// File Created: 12/09/2025
// Author: Michael Vogl
// This script stores all information about the player which is persistent between scenes

// Ver 0.0.1: 12/09/2025: Michael Vogl
// +Added basic player data (health, lives, shouldRespawn)
// +Implemented IHealth interface

// Ver 0.0.2: 18/09/2025: Michael Vogl
// +Wrote constructor for PlayerInstance
// +Removed libraries that aren't in use

// Ver 0.0.3: 22/09/2025: Félix Turgeon
// +Made player health and max health serialized for use in ui.

// Ver 0.0.4: 06/10/2025: Daniel Azevedo
// +Added player class getter and setter

// Ver 0.0.5: 08/10/2025: Félix Turgeon
// +Updated Damage to check if player is parrying

// Ver 0.0.6: 08/10/2025: Michael Vogl
// -Removed UnityEditor.Experimental.GraphView as it was not in use
// -Removed commented out code from yesterday's debugging
// -Removed extraneous Awake() function
// +Changed comment header for IHEALTH implementation to be bigger
// +Added health checks to Damage() and SetHealth() to call Die() if health is 0 or lower
// +Wrote Die() function to die properly
// +Re-added proper null check so that the Custom Editor doesn't break when there is no item equipped
// +Removed the player id variable as it was for testing only
// +Removed all references to playerLives
// +Redid all player health variables, renaming them to statX rather than playerStatX
// +Added base const and runtime variables for each player stat
// +Added getters and setters for each stat

// Ver. 0.0.7: 11/10/2025: Felix Turgeon
// +Updated Damage function to use DamageData struct

// Ver 0.0.8: 13/10/2025: Michael Vogl
// +Converted playerClass and classScript to public { get; private set; } 
// +Added EntityStats support via PlayerClass;

// Ver 0.0.9: 14/10/2025: Michael Vogl
// +Added support for expanded IHealth implementation, with damageData attack management

// Ver 0.1.0: 17/10/2025: Michael Vogl
// +Rewrote PlayerInstance to use the newly refactored and rewritten inheritance structure
// +PlayerInstance now inherits from HonkInstance
// +Wrote PlayerInventory struct to neatly package inventory slots
// +playerInventory is now a Get Set
// +Migrated shouldRespawn to the base Instance class
// +IHealth implementation is now taken care of by the base HonkEntity class
// +Shrunk names of slots to be less redndant and verbose

// Ver 0.1.1: 20/10/2025: Aimee Shields
// +Made inventory generic to all instances
// +Added references to actively equipped weapons that
// can be set when one is equipped.

// Ver 0.1.2: 17/10/2025: Michael Vogl
// +Removed PlayerObject? and replaced references to it with honkObject

// Ver 0.1.3: 22/10/2025: Michael Vogl
// +Added atomatic casting from honkObject and myDefinition to Player-specific classes

using UnityEngine;

[System.Serializable]
public class PlayerInstance : HonkInstance
{
    public PlayerInventory playerInventory;
    public PlayerClass playerClass;
    public PlayerClassScriptableObject classScript;

    public ItemInstance primaryEquipped;
    public ItemInstance secondaryEquipped;

    public bool shouldRespawn { get; set; } = false;

    //Base class overrides to convert generic classes to player-specific
    public new PlayerObject honkObject
    {
        get => (PlayerObject)base.honkObject;
        set => base.honkObject = value;
    }

    public new PlayerDefinition myDefinition
    {
        get => (PlayerDefinition)base.myDefinition;
        set => base.myDefinition = value;
    }

    [System.Serializable]
    public struct PlayerInventory
    {
        public InventorySlot slotA;
        public InventorySlot slotB;
        public InventorySlot slotStamina;
        public InventorySlot slotHealth;
    }

    //Called to initialize the Player Instance
    public void Init(PlayerDefinition myDefinition)
    {
        shouldRespawn = true;
        InitInventory();

        //Initialize the base class
        base.entityStats = myDefinition.defaultStats;
    }

    public override void InitInventory()
    {
        //Initialize the inventory
        base.inventory = new Inventory();
        this.playerInventory.slotA = new InventorySlot();
        this.playerInventory.slotB = new InventorySlot();
        this.playerInventory.slotStamina = new InventorySlot(8);
        this.playerInventory.slotHealth = new InventorySlot(8);
    }

    //Override the Die method in base class
    public override void Die()
    {
        base.Die();

        if (honkObject)
        {
            Camera.main.GetComponent<CameraController>().SetCameraMode(CameraController.ECameraControllerMode.None);
            GameObject.Destroy(honkObject.gameObject);
        }
    }

    public void SetPrimaryEquipped(ItemInstance primary)
    {
        primaryEquipped = primary;
    }
    public void SetSecondaryEquipped(ItemInstance secondary)
    {
        secondaryEquipped = secondary;
    }
}