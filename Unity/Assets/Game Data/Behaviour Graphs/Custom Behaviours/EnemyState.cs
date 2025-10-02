using System;
using Unity.Behavior;

// File created: 02/10/2025:
// Author: Thomas Rozon
// This script stores an enum for the enemy state
//
// Ver 0.01: 02/10/2025: Thomas Rozon
// + Creation and implementation of script

[BlackboardEnum]
public enum EnemyState
{
    Inactive,
	Active,
    Engaged
}
