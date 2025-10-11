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

// Ver 0.0.3: 08/10/2025: Félix Turgeon
// +Updated Damage to check if player is parrying

// Ver 0.0.5: 08/10/2025: Michael Vogl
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

// Ver. 0.0.6: 11/10/2025: Felix Turgeon
// +Updated Damage function to use DamageData struct

using ItemInterfaces;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class PlayerInstance : IHealth
{
    [SerializeField] public PlayerScript? playerScript;

    //Item Storage
    [SerializeField] public Inventory playerInventory;
    [SerializeField][HideInInspector] public InventorySlot inventorySlotA;
    [SerializeField][HideInInspector] public InventorySlot inventorySlotB;
    [SerializeField][HideInInspector] public InventorySlot inventorySlotConsumableStamina;
    [SerializeField][HideInInspector] public InventorySlot inventorySlotConsumableHealth;

    //Player Health and Damage 
    [SerializeField] private const int statBaseMaxHealth = 100;                         //Scalar for the player's maximum health at a baseline of 100%
    [SerializeField] private const int statBaseSpeed = 100;                             //Scalar for the player's base speed at a baseline of 100%
    [SerializeField] private const int statBaseMaxStamina = 100;                        //Scalar for the player's base stamina at a baseline of 100%
    [SerializeField] private const int statBaseDamage = 100;                            //Scalar for the player's base damage at a baseline of 100%
    [SerializeField] private const int statBaseDefense = 100;                           //Scalar for the player's base defense at a baseline of 100%
    [SerializeField] private const int statBaseExtraDamage = 0;                         //The player's extra damage on top of base damage as a full number
    [SerializeField] private const int statBaseExtraHealth = 0;                         //The player's extra health on top of base health as a full number

    [SerializeField] public int statMaxHealth { get; set; } = statBaseMaxHealth;        //The player's maximum health at runtime
    [SerializeField] public int statMaxStamina { get; set; } = statBaseMaxStamina;      //The player's maximum stamina at runtime
    [SerializeField] public int statStamina { get; set; } = statBaseMaxStamina;         //The player's current stamina in game
    [SerializeField] public int statHealth { get; private set; } = statBaseMaxHealth;   //The player's current health in game
    [SerializeField] public int statSpeed { get; set; } = statBaseSpeed;                //The player's speed multiplier in game
    [SerializeField] public int statDamage { get; set; } = statBaseDamage;              //The player's damage multiplier in game
    [SerializeField] public int statDefense { get; set; } = statBaseDefense;            //The player's defense multiplier in game
    [SerializeField] public int statExtraDamage { get; set; } = statBaseExtraDamage;    //The player's extra damage on top of base damage at runtime
    [SerializeField] public int statExtraHealth { get; set; } = statBaseExtraHealth;    //The player's extra health on top of base health at runtime

    private bool shouldRespawn = false;
    public bool ShouldRespawn { get { return shouldRespawn; } set { shouldRespawn = value; } }

    //Player Class
    public PlayerClass PlayerClass { get { return playerClass; } set { playerClass = value; } }
    private PlayerClass playerClass;
    public PlayerClassScriptableObject ClassScript { get { return classScript; } set { classScript = value; } }
    private PlayerClassScriptableObject classScript;

    public void Init()
    {
        this.playerInventory = new Inventory();
        this.inventorySlotA = new InventorySlot();
        this.inventorySlotB = new InventorySlot();
        this.inventorySlotConsumableStamina = new InventorySlot(8);
        this.inventorySlotConsumableHealth = new InventorySlot(8);

        this.shouldRespawn = true;

        this.statMaxHealth = statBaseMaxHealth;
        this.statMaxStamina = statBaseMaxStamina;
        this.statStamina = statBaseMaxStamina;
        this.statHealth = statBaseMaxHealth;
        this.statSpeed = statBaseSpeed;
        this.statDamage = statBaseDamage;
        this.statDefense = statBaseDefense;
        this.statExtraDamage = statBaseExtraDamage;
        this.statExtraHealth = statBaseExtraHealth;
    }

    //////////////////////////////////////////////////////////
    ///                IHealth Implementation              ///
    //////////////////////////////////////////////////////////

    //Damage the player by the set amount, clamped between 0 and Max Health
    public void Damage(DamageData data)
    {
        if (PlayerClass.IsConvertibleTo<ParryClass>(false))
        {
            ParryClass parryClass = PlayerClass as ParryClass;
            if (parryClass.isParryActive)
            {
                //playerScript.TriggerParryAttack((int)(data.damage * parryClass.parryDamageModifier));
                return;
            }
        }
        statHealth = Mathf.Clamp(statHealth - data.damagePerHit, 0, statMaxHealth);

        if (statHealth <= 0)
            Die();
    }

    //Heal the player by the set amount, clamped between 0 and Max Health
    public void Heal(int amount)
    {
        statHealth = Mathf.Clamp(statHealth + amount, 0, statMaxHealth);
    }

    //Directly set the player's health, clamped between 0 and 10Max Health
    public void SetHealth(int amount)
    {
        statHealth = Mathf.Clamp(amount, 0, statMaxHealth);

        if (statHealth <= 0)
            Die();
    }

    //Get the player's health
    public int GetHealth()
    {
        return statHealth;
    }

    //Get the player's max health
    public int GetMaxHealth()
    {
        return statMaxHealth;
    }

    //////////////////////////////////////////////////////////
    ///               Player-Specific IHEALTH              ///
    //////////////////////////////////////////////////////////

    public void Die()
    {
        Camera.main.GetComponent<CameraControllerII>().SetCameraMode(CameraControllerII.ECameraControllerMode.None);
        GameObject.Destroy(playerScript.gameObject);
    }
}