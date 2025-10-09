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

// Ver 0.0.5: 08/10/2025: Michael Vogl
// -Removed UnityEditor.Experimental.GraphView as it was not in use
// -Removed commented out code from yesterday's debugging
// -Removed extraneous Awake() function
// +Changed comment header for IHEALTH implementation to be bigger
// +Added health checks to Damage() and SetHealth() to call Die() if health is 0 or lower
// +Wrote Die() function to die properly

using ItemInterfaces;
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
    [SerializeField] private int playerSpeed = 100;
    [SerializeField] private int playerStamina = 100;
    [SerializeField] private int playerLives = 0;
    [SerializeField] private int playerHealth = 0;
    [SerializeField] private int playerAdditionalDamage = 0;
    [SerializeField] private int playerAdditionalDefense = 0;
    [SerializeField] private int playerHealthBuffer = 0;
    [SerializeField] private int id = 0;
    
    private bool shouldRespawn = false;
    public bool ShouldRespawn { get { return shouldRespawn; } set { shouldRespawn = value; } }
    public int PlayerLives { get { return playerLives; } set { playerLives = value; } }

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

        this.playerLives = 3;
        this.playerHealth = playerMaxHealth;
        this.shouldRespawn = true;
    }

    //////////////////////////////////////////////////////////
    ///                IHealth Implementation              ///
    //////////////////////////////////////////////////////////

    //Damage the player by the set amount, clamped between 0 and Max Health
    public void Damage(int amount)
    {
        playerHealth = Mathf.Clamp(playerHealth - amount, 0, playerMaxHealth);

        if (playerHealth <= 0)
            Die();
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

        if (playerHealth <= 0)
            Die();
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

    //////////////////////////////////////////////////////////
    ///               Player-Specific IHEALTH              ///
    //////////////////////////////////////////////////////////

    public void Die()
    {
        Camera.main.GetComponent<CameraControllerII>().SetCameraMode(CameraControllerII.ECameraControllerMode.None);
        GameObject.Destroy(playerScript.gameObject);
    }
}