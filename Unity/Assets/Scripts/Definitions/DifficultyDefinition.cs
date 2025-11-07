using EditorStyles;
using UnityEditor;
using UnityEngine;
// File Created: 05/11/2025
// Author: Felix Turgeon
// A set of structs that make up the difficulty settings
//
// Ver 0.01: 06/11/2025: Felix Turgeon
// + Rewmoved nullable on everything
[System.Serializable]
public struct DifficultyDefinition
{
    public OverworldDifficultyDefinition OverworldDifficultySettings;
    public LevelGenerationDifficultyDefinition LevelGenerationDifficultySettings;
    public CombatDifficultyDefinition CombatDifficultySettings;
    public AccessibilityDifficultyDefinition AccessibilityDifficultySettings;
}
[System.Serializable]
public struct OverworldDifficultyDefinition
{
    public float GooseWallSpeed;
    public float RestLevelFrequency; //done
    public float EliteLevelFrequency; //done
}

[System.Serializable]
public struct LevelGenerationDifficultyDefinition
{
    public float LevelLength; //done
    public float BranchFrequency;//done
    public float BranchLength;//done
    public float EnemiesPerLevel;//done
    public float EnemiesPerRoom;
    public float ConsumableSpawnFrequency; //Not implemented yet
    public float StageHazardFrequency; //Not implemented yet
}

[System.Serializable]
public struct CombatDifficultyDefinition
{
    public float PlayerAttackDamage; //done
    public float EnemyAttackDamage; //done
    public float PlayerHealth;
    public float EnemyHealth; 
    public float EnemyAttackFrequency;//unsure if possible with current implementation, need to inquire
    public float EnemyAggressionIncrease;//done
    public float EnemyAggressionDecrease; //done
    public float HealthConsumableStrength;//odne
    public float StaminaConsumableStrength;//done
    public bool DeathForgiveness; // not implemented yet
    //Missing from list in document:
    //-Parry and block window size
    //Restricting boss and enemy attacks
    //status effect duration and severity
}

//This struct is less about difficulty, and more accessibility focused gameplay changes 
[System.Serializable]
public struct AccessibilityDifficultyDefinition
{
    public bool InventoryPausesGame; //pausing not implemented yet
    public bool AutoAttack; // not implemented yet
    public bool AutoAim; //not implemented yet 
    public bool AutoUseHealthConsumable; 
    public bool AutoUseStaminaConsumable;
}
//It hit me just now, but the entity stats don't actually affect anything at the moment