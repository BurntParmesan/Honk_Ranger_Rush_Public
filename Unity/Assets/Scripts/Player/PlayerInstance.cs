using ItemInterfaces;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class PlayerInstance : MonoBehaviour, IHealth
{
    //Item Storage
    private InventorySlot itemSlotA;
    private InventorySlot itemSlotB;
    private List<InventorySlot> playerInventory = new List<InventorySlot>();

    public List<InventorySlot> PlayerInventory { get { return playerInventory; } }

    //Player Health and Damage 
    private int playerMaxHealth = 100;

    private int playerLives;
    private int playerHealth;
    private bool shouldRespawn;
    public bool ShouldRespawn { get { return shouldRespawn; } set { shouldRespawn = value; } }

    //IHEALTH Implementation

    //Damage the player by the set amount, clamped between 0 and Max Health
    public void Damage(int amount)
    {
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
}