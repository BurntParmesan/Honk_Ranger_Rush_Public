// File Created: 10/16/2025
// Author: Michael Vogl
// A script representing a generic, most basic entity in the game. Think of this as the most basic makings of anythiing that exists in the Honk universe

// Ver 0.0.1: 10/16/2025: Michael Vogl
// +Wrote HonkEntity class implementing IHealth and new IStats interfaces

// Ver 0.0.1: 10/20/2025: Michael Vogl
// +Added Start() which initializes EntityStats

// Ver 0.0.2: 10/21/2025: Felix Turgeon
// +Changed references from health to Health, as health is now private

// Ver 0.0.3: 10/22/2025: Felix Turgeon
// -Undid previous change, as it was fixed in parent branch

// Ver 0.0.4: 10/23/2025: Michael Vogl
// -Initialized entity stats with a new EntityStats()

// Ver 0.0.5: 01/31/2026: Felix Turgeon
// +Added call to set owner of entity stats

// Ver 0.0.6: 04/02/2026: Filipe Botelho
// +added LevelUp to adjust the entities level

using PrimordialInterfaces;
using StatList;
using UnityEngine;

//A basic entity in the game which has properties everyone can enjoy
public class HonkEntity : HonkCore, IStats, IHealth
{
    public virtual bool isIndestructible => false;

    ///                 IStats Implementation              ///
    public EntityStats entityStats                          = new EntityStats();
    virtual public EntityStats EntityStats()                { return entityStats;                           } //Is there a need for this if entityStats is public? 

    ///                 IHealth Implementation             ///
    virtual public void SetHealth(int amount)               { entityStats.health = amount;                  }
    virtual public int GetHealth()                          { return entityStats.health;                    }
    virtual public void ReceiveAttack(DamageData newAttack) { entityStats.activeAttacks.Add(newAttack);     }
    virtual public void Die()                               {                                               }
    virtual public void LevelUp(int amount=1)               
    { 
        for (int i = 0; i < amount; i++)
        {
            entityStats.LevelUpEntity();
        }    
    }
    virtual public void Start()                             { entityStats = new EntityStats(); entityStats.Owner = this; }
}