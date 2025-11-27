// File Created: 22/10/2025
// Author: Michael Vogl
// This script stores all runtime information about the enemy

// Ver 0.0.1: 21/10/2025: Michael Vogl
// +Base implementation after refactor

// Ver 0.0.2: 22/10/2025: Michael Vogl
// +Removed Init()
// +Refactored EnemyInstance to mirror other HonkInstance child classes with proper overrides 
// +Inventory is now populated based on how many attacks are in the enemy's definition

// Ver 0.0.3: 18/11/2025: Patrick McLaren
// + Added health bar functionality

// Ver 0.0.4: 20/11/2025: Patrick McLaren
// + Moved healthbar code to be above the return statement to prevent desyncs

// Ver 0.0.5: 24/11/2025: Patrick McLaren
// + Instead of doing the healthbar logic here, the logic has been moved to EnemyHealthbar.cs

// Ver 0.0.6: 27/11/2025: Patrick McLaren
// + Fixed bug where the health bar would suddenly appear and disappear when the enemy is hit in its cleansed state.

using System.Net.Http.Headers;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.VFX;

public class EnemyInstance : HonkInstance
{
    ///                 Base Class Overrides            ///
    //Automatically cast myDefinition as an EnemyDefinition
    public new EnemyDefinition myDefinition
    {
        get => (EnemyDefinition)base.myDefinition;
        set => base.myDefinition = value;
    }

    //Automatically cast honkObject as an EnemyObject
    public new EnemyObject honkObject
    {
        get => (EnemyObject)base.honkObject;
        set => base.honkObject = value;
    }

    //Override constructor
    public EnemyInstance(EnemyDefinition newDefinition) : base(newDefinition)
    {
        entityStats = new StatList.EntityStats();
        InitInventory();
    }

    //Initialize the inventory
    public override void InitInventory()
    {
        //Initialize the inventory based on how many attacks we have
        base.inventory = new Inventory(myDefinition.attacks.Count);
    }
    //Play effect on hit
    public override void ReceiveAttack(DamageData newAttack)
    {
        base.ReceiveAttack(newAttack);
        SetHealthBar();

        if (hitEffect == null)
        {
            Debug.Log("Enemy hit Effect was null");
            return;
        }

        if (myDefinition.entityName.Contains("Bear"))
        {
            //The bear particle effect needs to be scaled a bit higher
            hitEffect.SetFloat("BearScale", 0.4f);
            hitEffect.SetFloat("BearHeight", 1.0f);
        }

        if (GetHealth() > 0)
        {
            hitEffect.SendEvent("OnPlay");
        }
    }
    
    public void SetHealthBar()
    {
        EnemyHealthbar healthBar = honkObject.healthBarComponent;
        if (healthBar && !hasSetHealthBar)
        {
            healthBar.SetEntityStats(entityStats);
            healthBar.SetHealthBarVisible(true);
            hasSetHealthBar = true;
        }
    }

    ///                 Additional Enemy Data           ///
    public Vector3 HomeLocation { get; set; }
    public int AggressionMeter { get; set; }

    private bool hasSetHealthBar = false;
}
