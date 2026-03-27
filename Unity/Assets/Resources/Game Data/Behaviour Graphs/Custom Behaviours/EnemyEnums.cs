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
// 
// Ver 0.04: 06/11/2025: Thomas Rozon
// + Added attacks to EMooseAttacks
// + Created EGooseCaptainAttacks
//
// Ver. 0.1.2: 13/03/2026: Samuel Hogan
// + Added ERabbitGroupState
// + Added ERabbitAttackState
//
// Ver. 0.1.3: 25/03/2026: Samuel Hogan
// + Added Waiting state to EEnemyAggressionState at top of list
// - Removed ERabbitAttackState enum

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
    Waiting,
    Pursuing,
    Attacking,
    Stunned
}

[BlackboardEnum]
public enum EBaseEnemyAttacks
{
    Invalid,
    Attack1,
    Attack2,
    Special
}

[BlackboardEnum]
public enum EMooseAttacks
{
    Invalid,
    Combo,
    Headbutt,
    Buck,
    Charge
}

[BlackboardEnum]
public enum EGooseCaptainAttacks
{
    Invalid,
    FireMushroom,
    CallDroneStrike
}
[BlackboardEnum]
public enum EBossPhase
{
    Phase0,
    Phase1,
    Phase2,
    Phase3
}

[BlackboardEnum]
public enum ERabbitGroupState
{
    Waiting = 0,
    Attacking
}

//[BlackboardEnum]
//public enum ERabbitAttackState
//{ 
//    Waiting = 0,
//    Persuing,
//    Attacking,
//}
