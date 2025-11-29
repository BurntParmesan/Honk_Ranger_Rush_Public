using EditorStyles;
using System.Runtime.ConstrainedExecution;
using UnityEditor;
using UnityEngine;
// File Created: 05/11/2025
// Author: Felix Turgeon
// A set of structs that make up the difficulty settings
//
// Ver 0.01: 06/11/2025: Felix Turgeon
// + Rewmoved nullable on everything
//
// Ver 0.02: 08/11/2025: Felix Turgeon
// + Split combat settings into two structs for combat and entity stats, and then added two entity settings for the player and enemies
//
// Ver 0.03: 28/11/2025: Felix Turgeon
// + Added DisplayHealthBarNumbers option
//
// Ver 0.04: 28/11/2025: Felix Turgeon
// + Applied goose wall speed
[System.Serializable]
public struct DifficultyDefinition
{
    public OverworldDifficultyDefinition OverworldDifficultySettings;
    public LevelGenerationDifficultyDefinition LevelGenerationDifficultySettings;
    public CombatDifficultyDefinition CombatDifficultySettings;
    public EntityStatDifficultyDefinition PlayerEntityStatSettings;
    public EntityStatDifficultyDefinition EnemyEntityStatSettings;
    public AccessibilityDifficultyDefinition AccessibilityDifficultySettings;
}
[System.Serializable]
public struct OverworldDifficultyDefinition
{
    public float GooseWallSpeed;
    public float RestLevelFrequency;
    public float EliteLevelFrequency;
}

[System.Serializable]
public struct LevelGenerationDifficultyDefinition
{
    public float LevelLength;
    public float BranchFrequency;
    public float BranchLength;
    public float EnemiesPerLevel;
    //public float EnemiesPerRoom;//Not implemented / not possible yet
    public float ConsumableSpawnFrequency; //Not implemented yet
    public float StageHazardFrequency; //Not implemented yet
}

[System.Serializable]
public struct EntityStatDifficultyDefinition
{
    public float AttackDamage;
    public float AttackExtraDamage;
    public float AttackSpeed;
    public float AttackCriticalHitChance;
    public float Defence;
    public float HealthMax;
    public float HealthRegenRate;
    public float StaminaMax;
    public float StaminaRegenRate;
}

[System.Serializable]
public struct CombatDifficultyDefinition
{
    public float EnemyAggressionIncreaseRate;
    public float EnemyAggressionDecreaseRate;
    public float HealthConsumableStrength;
    public float StaminaConsumableStrength;
}

//This struct is less about difficulty, and more accessibility focused gameplay changes 
[System.Serializable]
public struct AccessibilityDifficultyDefinition
{
    public bool InventoryPausesGame;
    public bool AutoAttack;
    public bool AutoAim; //not implemented yet 
    public bool AutoUseHealthConsumable; //not implemented yet 
    public bool AutoUseStaminaConsumable;//not implemented yet 
    public bool deathForgiveness;//not implemented yet 
    public bool DisplayHealthBarNumbers;
}