// File Created: 22/10/2025
// Author: Michael Vogl
// This script stores all runtime information about the enemy

// Ver 0.0.1: 21/10/2025: Michael Vogl
// +Base implementation after refactor

// Ver 0.0.2: 22/10/2025: Michael Vogl
// +Removed Init()
// +Refactored EnemyInstance to mirror other HonkInstance child classes with proper overrides 
// +Inventory is now populated based on how many attacks are in the enemy's definition

using UnityEngine;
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

        honkObject.ReceiveDamage(newAttack.attackDamage);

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
            hitEffect.SendEvent("OnPlay");
    }

    ///                 Additional Enemy Data           ///
    public Vector3 HomeLocation { get; set; }
    public int AggressionMeter { get; set; }

}
