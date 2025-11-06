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
    public float EnemiesPerRoom;
    public float ConsumableSpawnFrequency;
    public float StageHazardFrequency;
}

//This struct can def be expanded and maybe split up into smaller structs later on
//but for a first pass it's this, womp womp.
[System.Serializable]
public struct CombatDifficultyDefinition
{
    public float AttackDamage;
    public float EntityHealth;
    public float AttackFrequency;
    public float Aggression;
    public float ChaseTime;
    public float ConsumableEffect;
    public bool DeathForgiveness;
    //Missing from list in document:
    //-Parry and block window size
    //Restricting boss and enemy attacks
    //status effect duration and severity
}

//This struct is less about difficulty, and more accessibility focused gameplay changes 
[System.Serializable]
public struct AccessibilityDifficultyDefinition
{
    public bool InventoryPausesGame;
    public bool AutoAttack;
    public bool AutoAim;
    public bool AutoUseHealthConsumable;
    public bool AutoUseStaminaConsumable;
}
