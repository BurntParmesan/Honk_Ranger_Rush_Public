// File Created: 22/10/2025
// Author: Michael Vogl
// This script stores all runtime information about the enemy

// Ver 0.0.1: 21/10/2025: Michael Vogl
// +Base implementation after refactor

// Ver 0.0.2: 22/10/2025: Michael Vogl
// +Removed Init()
// +Refactored EnemyInstance to mirror other HonkInstance child classes with proper overrides 
// +Inventory is now populated based on how many attacks are in the enemy's definition

// Ver 0.0.3: 06/11/2025: Felix Turgeon
// +Added ApplyDifficultyModifiers function to apply difficulty settings to enemy
using UnityEngine;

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
        ApplyDifficultyModifiers();
    }

    //Initialize the inventory
    public override void InitInventory()
    {
        //Initialize the inventory based on how many attacks we have
        base.inventory = new Inventory(myDefinition.attacks.Count);        
    }

    ///                 Additional Enemy Data           ///
    public Vector3 HomeLocation         { get; set; }
    public int AggressionMeter          { get; set; }
    public float AggressionMeterIncreaseRate      { get; set; }
    public float AggressionMeterDecreaseRate      { get; set; }

    private void ApplyDifficultyModifiers()
    {
        entityStats.healthMax = (int)(((float)entityStats.healthMax) * GameManager.Instance.DifficultyManager.GetValue<float>("CombatDifficultySettings", "EnemyHealth"));
        entityStats.health = entityStats.healthMax;
        AggressionMeterIncreaseRate =  (float)GameManager.Instance.DifficultyManager.GetValue<float>("CombatDifficultySettings", "EnemyAggressionIncrease");
        AggressionMeterDecreaseRate=  (float)GameManager.Instance.DifficultyManager.GetValue<float>("CombatDifficultySettings", "EnemyAggressionDecrease");
    }
}
