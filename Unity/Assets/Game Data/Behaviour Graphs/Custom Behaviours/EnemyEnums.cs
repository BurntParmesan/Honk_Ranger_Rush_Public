using System;
using Unity.Behavior;

// File created: 02/10/2025:
// Author: Thomas Rozon
// This script stores an enum for the enemy state
//
// Ver 0.01: 02/10/2025: Thomas Rozon
// + Creation and implementation of script
// 
// Ver 0.02: 06/10/2025: Thomas Rozon
// + Renamed to EEnemyState to fit coding best practices
// 
// Ver 0.03: 05/11/2025: Thomas Rozon
// + Renamed Dead to Defeated and added Cleansed state to EEnemyState


[BlackboardEnum]
public enum EEnemyState
{
    Inactive,
    Active,
    Defeated,
    Cleansed
}

[BlackboardEnum]
public enum EEnemyAggressionState
{
    Passive,
    Alert,
    Pursuing,
    Attacking
}

[BlackboardEnum]
public enum EBaseEnemyAttacks
{
    Invalid,
    Attack1,
    Attack2,
    Special
}

public enum EBossAttacks
{
    // TODO: fill in moose attack list
}