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



using ItemInterfaces;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

[System.Serializable]
public class PlayerInstance : IHealth
{
    [SerializeField] public PlayerScript? playerScript;

    //Item Storage
    [SerializeField] public Inventory playerInventory;
    [SerializeField][HideInInspector] public InventorySlot inventorySlotA;
    [SerializeField][HideInInspector] public InventorySlot inventorySlotB;

    //Player Health and Damage 
    [SerializeField] private int playerMaxHealth = 100;

    [SerializeField] private int playerLives = 0;
    [SerializeField] private int playerHealth = 0;
    [SerializeField] private int id = 0;
    
    private bool shouldRespawn = false;
    public bool ShouldRespawn { get { return shouldRespawn; } set { shouldRespawn = value; } }
    public int PlayerLives { get { return playerLives; } set { playerLives = value; } }

    //Player Class
    public PlayerClass PlayerClass { get { return playerClass; } set { playerClass = value; } }
    private PlayerClass playerClass;
    public PlayerClassScriptableObject ClassScript { get { return classScript; } set { classScript = value; } }
    private PlayerClassScriptableObject classScript;


    //Moved This code to Init()
    //Constructor for this PlayerInstance
    //public PlayerInstance()
    //{
    //    Debug.Log("i've been BIRTHED. i haven't a name");
    //}

    public void Init()
    {
        this.playerInventory = new Inventory();
        this.inventorySlotA = new InventorySlot();
        this.inventorySlotB = new InventorySlot();

        this.playerLives = 3;
        this.playerHealth = playerMaxHealth;
        this.shouldRespawn = true;
    }

    public void Awake()
    {
        Debug.Log("i AM AWAKE");
    }

    //IHEALTH Implementation

    //Damage the player by the set amount, clamped between 0 and Max Health
    public void Damage(int amount)
    {
        if (PlayerClass.IsConvertibleTo<ParryClass>(false))
        {
            ParryClass parryClass = PlayerClass as ParryClass;
            if (parryClass.isParryActive)
            {
                playerScript.TriggerParryAttack((int)(amount * parryClass.parryDamageModifier));
                return;
            }
        }
        playerHealth = Mathf.Clamp(playerHealth - amount, 0, playerMaxHealth);

    }

    //Heal the player by the set amount, clamped between 0 and Max Health
    public void Heal(int amount)
    {
        playerHealth = Mathf.Clamp(playerHealth + amount, 0, playerMaxHealth);
    }

    //Directly set the player's health, clamped between 0 and 10Max Health
    public void SetHealth(int amount)
    {
        playerHealth = Mathf.Clamp(amount, 0, playerMaxHealth);
    }

    //Get the player's health
    public int GetHealth()
    {
        return playerHealth;
    }

    //Get the player's max health
    public int GetMaxHealth()
    {
        return playerMaxHealth;
    }
}