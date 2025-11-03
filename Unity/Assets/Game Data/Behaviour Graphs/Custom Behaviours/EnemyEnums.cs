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

[BlackboardEnum]
public enum EEnemyState
{
    Inactive,
    Active,
    Dead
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

public enum EMooseBossAttacks
{
    // TODO: fill in moose attack list
}