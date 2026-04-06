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

// Ver 0.1.4: 23/10/2025: Michael Vogl
// +Removed Init()
// +Refactored PlayerInstance to mirror EnemyInstance with proper overrides 

// Ver 0.1.5: 26/10/2025: Michael Vogl
// +Wrote code to initialize player class based on scriptable object

// Ver 0.1.6: 31/10/2025: Felix Turgeon
// +Moved creation of playerInventory to be above the class creation

// Ver 0.1.7: 06/11/2025: Thomas Rozon
// + Removed AssignWeaponHolder

// Ver 0.1.8: 08/11/2025: Felix Turgeon
// +Updated ApplyDifficultyModifiers to apply to more stats
// Ver 0.1.9: 24/11/2025: Michael Vogl
// - Removed references to primary equipped and secondary equipped
//
// Ver 0.1.10: 19/01/2026: Felix Turgeon
// +Expanded class to work with ISavable interface

// Ver 0.1.11: 20/01/2026: Felix Turgeon
// +Added support for saving and loading inventory
//
// Ver 0.1.12: 25/01/2026: Felix Turgeon
// +Added proper error handling when loading data
//
// Ver. 0.1.13: 26/01/26: Aimee Shields
// + Added TaskList Component to Player Instance

// Ver 0.1.14: 31/01/2026: Felix Turgeon
// +Added call to assign instance as owner of entity stats
//
// Ver 0.1.15: 02/02/2026: Felix Turgeon
// +added call to give player a health and  stamina consumable at creation
//
// Ver 0.1.16: 04/02/2026: Filipe Botelho
// +added ReceiveXP to handle player level and xp
// +added call to reset progression when the player dies
//
// Ver 0.1.16: 08/02/2026: Felix Turgeon
// +changed inventory slot amount from 8 to 9
//
// Ver 0.1.17: 11/02/2026: Felix Turgeon
// +added call to scorekeeper death function
//
// Ver 0.1.18: 12/02/2026: Daniel Azevedo
// +added hasBeenInstantiated bool that gets set to true at the end of playerObjects Init for anything that needs to be set only once
//
// Ver 0.1.19: 22/02/2026: Felix Turgeon
// +Added call to play death effect when the player is defeated
//
// Ver 0.1.20: 11/03/2026: Felix Turgeon
// + minor changes to how task list is initialized
// Ver  0.1.21: 03/04/2026: Felix Turgeon
// +Added hit effect support
//
// Ver 0.1.21: 05/04/2026: Aimee Shields
// + Animations for when player is struck now play properly
// + ^^ shield impacts play properly also 

// Ver  0.1.22: 05/04/2026: Felix Turgeon
// +Fixed bug with loading save data
using SavingInterfaces;
using StatList;
using System;
using System.Resources;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.UI.GridLayoutGroup;
using AudioEnums;

[System.Serializable]
public class PlayerInstance : HonkInstance, ISavable
{
    ///                 Player Runtime Data             ///
    public PlayerInventory playerInventory;
    public PlayerClass playerClass;
    public TaskList taskList;

    ///         Player Additional Health Data           ///
    public bool shouldRespawn { get; set; } = true;

    ///                 Base Class Overrides            ///
    //Automatically cast myDefinition as a PlayerDefinition
    public new PlayerDefinition myDefinition
    {
        get => (PlayerDefinition)base.myDefinition;
        set => base.myDefinition = value;
    }

    //Automatically cast honkObject as a PlayerObject
    public new PlayerObject honkObject
    {
        get => (PlayerObject)base.honkObject;
        set => base.honkObject = value;
    }

    //Override constructor & initialize class
    public PlayerInstance(PlayerDefinition newDefinition) : base(newDefinition)
    {
        shouldRespawn = true;
        InitInventory();
        ApplyDifficultyModifiers();
        //InitTaskList();
    }

    //Initialize the inventory
    [System.Serializable]
    public struct PlayerInventory
    {
        public InventorySlot slotA;
        public InventorySlot slotB;
        public InventorySlot slotStamina;
        public InventorySlot slotHealth;
    }

    public override void InitInventory()
    {
        //Initialize the inventory
        base.inventory = new Inventory(9);
        this.playerInventory.slotA = new InventorySlot(this);
        this.playerInventory.slotB = new InventorySlot(this);
        this.playerInventory.slotStamina = new InventorySlot(this, 8);
        this.playerInventory.slotStamina.StoreItem(new ConsumableInstance(myDefinition.StamConsDef));
        this.playerInventory.slotHealth = new InventorySlot(this, 8);
        this.playerInventory.slotHealth.StoreItem(new ConsumableInstance(myDefinition.HealthConsDef));

    }

    public void InitTaskList()
    {
        taskList = honkObject.gameObject.GetComponent<TaskList>();
        taskList.Init();
        taskList.AssignListeners();

    }

    //Override the Die method in base class
    public override void Die()
    {
        base.Die();

        if (honkObject)
        {
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Death));
            
            //Camera.main.GetComponent<CameraController>().SetCameraMode(CameraController.ECameraControllerMode.None);
            GameObject.Destroy(honkObject.gameObject);
            var ResultScreen = GameObject.FindFirstObjectByType<ResultScreenUIController>();
            ResultScreen?.ShowDeathScreen();
            GameManager.Instance.StartDeathEffect();
            ProgressionManager.Instance.ResetProgression();

        }
    }

    //Play hit effect on hit
    public override void ReceiveAttack(DamageData newAttack)
    {
        base.ReceiveAttack(newAttack);

        if (hitEffectPrefab != null && GetHealth() > 0)
        {
            if (!playerClass.ShieldActive)
            {
                Collider c = honkObject.gameObject.GetComponent<Collider>();
                Vector3 attackOriginPos = newAttack.attackOrigin.myHand.gameObject.transform.position;
                Vector3 EffectPos = c.ClosestPoint(attackOriginPos);
                GameObject.Instantiate(hitEffectPrefab, EffectPos, Quaternion.identity);
                honkObject.Play(EAnimation.Death, 0, true, false, 0.2f, 1, 1.0f);
                honkObject.Play(EAnimation.Death, 1, true, false, 0.2f, 1, 1.0f);
            }
            else
            {
                honkObject.Play(EAnimation.ShieldImpact, 0, true, true, 0.2f, 1.0f, 1.0f);
                honkObject.Play(EAnimation.ShieldImpact, 1, true, true, 0.2f, 1.0f, 1.0f);
            }
        }
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Damage));
    }
    private void ApplyDifficultyModifiers()
    {
        entityStats.healthMax = (int)(((float)entityStats.healthMax) * GameManager.Instance.DifficultyManager.GetValue<float>("PlayerEntityStatSettings", "HealthMax"));
        entityStats.health = entityStats.healthMax;
        entityStats.attackDamage = (int)(((float)entityStats.attackDamage) * GameManager.Instance.DifficultyManager.GetValue<float>("PlayerEntityStatSettings", "AttackDamage"));
        entityStats.attackExtraDamage = (int)(((float)entityStats.attackExtraDamage) * GameManager.Instance.DifficultyManager.GetValue<float>("PlayerEntityStatSettings", "AttackExtraDamage"));
        entityStats.attackSpeed = (int)(((float)entityStats.attackSpeed) * GameManager.Instance.DifficultyManager.GetValue<float>("PlayerEntityStatSettings", "AttackSpeed"));
        entityStats.attackCriticalHitChance = (int)(((float)entityStats.attackCriticalHitChance) * GameManager.Instance.DifficultyManager.GetValue<float>("PlayerEntityStatSettings", "AttackCriticalHitChance"));
        entityStats.defence = (int)(((float)entityStats.defence) * GameManager.Instance.DifficultyManager.GetValue<float>("PlayerEntityStatSettings", "Defence"));
        entityStats.healthRegenRate = (int)(((float)entityStats.healthRegenRate) * GameManager.Instance.DifficultyManager.GetValue<float>("PlayerEntityStatSettings", "HealthRegenRate"));
        entityStats.staminaMax = (int)(((float)entityStats.staminaMax) * GameManager.Instance.DifficultyManager.GetValue<float>("PlayerEntityStatSettings", "StaminaMax"));
        entityStats.staminaRegenRate = (int)(((float)entityStats.staminaRegenRate) * GameManager.Instance.DifficultyManager.GetValue<float>("PlayerEntityStatSettings", "StaminaRegenRate"));

    }

    public void SaveAllData()
    {
        SaveManager.Instance.TrySaveData("SaveData.PlayerInstance", "EntityStats", entityStats);
        SaveManager.Instance.TrySaveData("SaveData.PlayerInstance", "PlayerInventory", playerInventory);
        SaveManager.Instance.TrySaveData("SaveData.PlayerInstance", "Inventory", inventory);
    }

    public void LoadAllData()
    {
        if (SaveManager.Instance.TryLoadData("SaveData.PlayerInstance", "EntityStats", out StatList.EntityStats mystats))
        {
            entityStats = mystats;
        }
        else
        {
            Debug.LogError("Could not load EntityStats from save file, defaulting to base player stats");
            entityStats = new StatList.EntityStats();
            entityStats.Owner = this;
        }
        if (SaveManager.Instance.TryLoadData("SaveData.PlayerInstance", "PlayerInventory", out PlayerInventory l_playerInventory))
        {
            l_playerInventory.slotA.owner = this;
            if(l_playerInventory.slotA.StoredItem() is WeaponInstance aW)
            {
                aW.weaponHolder = this;
            }
            l_playerInventory.slotB.owner = this;
            if (l_playerInventory.slotB.StoredItem() is WeaponInstance bW)
            {
                bW.weaponHolder = this;
            }
            l_playerInventory.slotHealth.owner = this;
            l_playerInventory.slotStamina.owner = this;
            playerInventory = l_playerInventory;
        }
        else
        {
            Debug.LogError("Could not load PlayerInventory from save file, creating empty inventory");
            InitInventory();
        }
        if (SaveManager.Instance.TryLoadData("SaveData.PlayerInstance", "Inventory", out Inventory l_inventory))
        {
            foreach(var item in l_inventory.Contents)
            {
                item.owner = this;
                if(item.StoredItem() is WeaponInstance wI)
                {
                    wI.weaponHolder = this;
                }
            }
            inventory = l_inventory;
        }
        else
        {
            Debug.LogError("Could not load PlayerInventory from save file, creating empty inventory");
            inventory = new Inventory();
        }

    }
    public void ReceiveXP(int amount)
    {
        if (entityStats.experiencePoints + amount >= entityStats.experiencePointsMax && entityStats.experiencePointsMax != 0)
        {
            //TODO this needs testing can't brain rn :(
            do
            {
                amount = (entityStats.experiencePoints + amount) - entityStats.experiencePointsMax;
                entityStats.experiencePoints = 0;
                LevelUp();
            } while (amount >= entityStats.experiencePointsMax);
            entityStats.experiencePoints = amount;
        }
        else
        {
            entityStats.experiencePoints += amount;
        }
        //TODO update UI XP bar
    }
}