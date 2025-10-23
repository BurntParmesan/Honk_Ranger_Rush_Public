// File created: 17/09/2025:
// Author: Thomas Rozon
// This script holds information about the enemy it is attached to
//
// Ver 0.01: 17/09/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 06/10/2025: Thomas Rozon
// + Added aggression meter
//
// Ver 0.03: 09/10/2025: Thomas Rozon
// + Added home location and modified health variables
//
// Ver 0.04: 11/10/2025: Félix Turgeon
// + Updated Damage function to use new DamageData struct
//
// Ver 0.06: 14/10/2025: Michael Vogl
// + Added support for expanded IHealth implementation, with damageData attack management
//
// File created: 20/09/2025:
// Author: Michael
// A script for an enemy in the game world which an instance inhabits. Code migrated from EnemyInstance after refactor
// When an EnemyObject is instantiated into the world, it'll create it's own instance. We have no need for enemies to respawn and have persistent data so it's done lazily
// Enemy logic is primarily handled within the behavior tree
//
// Ver 0.01: 20/10/2025: Michael Vogl
// + Migrated code from EnemyInstance after refactor
//
// Ver 0.02: 22/10/2025: Michael Vogl
// + Added HonkObject constructor override
// + Added override for honkEntity in base class
using UnityEngine;

public class EnemyObject : HonkObject
{
    ///                 Base Class Overrides            ///
    public new EnemyInstance honkEntity
    {
        get => (EnemyInstance)base.honkEntity;
        set => base.honkEntity = value;
    }

    public EnemyObject(EnemyInstance mySoul) : base(mySoul)
    {
        honkEntity = new EnemyInstance();
        honkEntity.honkObject = this;
    }

    ///                 Unity Functions                 ///
    void Start()
    {
        honkEntity = new EnemyInstance();
        honkEntity.honkObject = this;
        honkEntity.HomeLocation = transform.position;
    }
}