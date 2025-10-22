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
//
// Ver 0.01: 17/09/2025: Thomas Rozon
// + Creation and implementation of script
using UnityEngine;

public class EnemyObject : MonoBehaviour
{
    public EnemyInstance enemyInstance { get; set; }

    void Start()
    {
        enemyInstance.HomeLocation = transform.position;
    }
}
