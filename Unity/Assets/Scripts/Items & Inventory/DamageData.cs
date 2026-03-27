using System.Collections.Generic;
using UnityEngine;

// File created: 11/10/2025:
// Author: F�lix Turgeon
// Holds information about the damage being inflicted to an entity

// Ver 0.0.2: 14/10/2025: Michael Vogl
// +Added attackIntervalTimer to track time between hits
// +Added AttackIntervalTick() to tick the timer

// Ver 0.0.3: 17/10/2025: Aimee Shields
// +Fixed merge errors and removed references to attack cooldown
// +Removed references to weapon state- if it's sending this,
// the state will always be 'attacking'

// Ver 0.0.4: 24/10/2025: Michael Vogl
// +Refactored script with renamed variables
// -Trimmed unused and redundant variables
// -Trimmed unused includes

// Ver 0.0.5: 26/10/2025: Michael
// +Added warning for null attack origin
// + Removed references to AttackID since it was never actually being used to check for duplicate attacks

// Ver 0.0.6: 31/01/2025: Felix Turgeon
// +Added isFirstTick bool

public struct DamageData
{
    //Attack Data
    public int attackDamage;                                    //The amount of damage this weapon does per hit
    public float attackIntervalLength;                          //The amount of time between hits
    public float attackDuration;                                //The amount of time this attack stays alive
    public int attackKnockback;                                 //The amount of knockback this attack does on hit
    public int attackStagger;                                   //The amount of stagger this attack does on hit
    public float StaggerDuration;                               //The duration of the stagger if this attack triggers it

    //Flags
    public bool canBeParried;                                   //Can this attack be parried?
    public bool canBeBlocked;                                   //Can this attack be blocked?

    //Runtime variables
    private float attackIntervalTimer;                          //Runtime timer for the time between damage dealt for this attack
    private float attackDurationTimer;                          //Runtime timer for the time left until this attack dies
    public WeaponInstance attackOrigin;                         //Runtime variable to store the origin of this attack
    public bool isBeforeFirstTick;                              //Runtime bool to check if first interval Tick has begun or not.
    public bool isFirstTick;                                    //Runtime bool to check if attack is on first interval Tick or not.
    public int attackID { get; private set; }

    public DamageData(WeaponInstance origin)
    {
        attackDamage                                            = origin.myDefinition.attackDamage;
        attackIntervalLength                                    = origin.myDefinition.attackIntervalTime;
        attackDuration                                          = origin.myDefinition.attackDuration;
        attackIntervalTimer                                     = origin.myDefinition.attackIntervalTime;
        attackDurationTimer                                     = origin.myDefinition.attackDuration;
        attackKnockback                                         = origin.myDefinition.attackKnockback;
        attackStagger                                           = origin.myDefinition.attackStagger;
        canBeParried                                            = origin.myDefinition.canBeParried;
        canBeBlocked                                            = origin.myDefinition.canBeBlocked;
        StaggerDuration                                         = origin.myDefinition.attackStaggerDuration;
        attackID                                                = Random.Range(0, 32768);
        attackOrigin                                            = origin;
        isBeforeFirstTick = true;
        isFirstTick = true;
    }

    //Function to tick the attack interval timer
    public bool AttackIntervalTick()
    {
        if (isBeforeFirstTick)
        {
            isBeforeFirstTick = false;
        }
        else if (isFirstTick)
        {
            isFirstTick = false;
        }

        attackIntervalTimer -= Time.deltaTime;
        if (attackIntervalTimer <= 0 || attackIntervalLength == 0)
        {
            attackIntervalTimer = attackIntervalLength;
            return true;
        }
        else
        {
            return false;
        }
    }

    //Function to tick the attack duration timer
    public bool AttackDurationTick()
    {
        attackDurationTimer -= Time.deltaTime;
        if (attackDurationTimer <= 0 || attackDuration == 0)
        {
            return true;
        }
        if (attackOrigin == null)
        {
            Debug.LogAssertion("Attack Origin is null");
        }

        return false;
    }

    public static bool operator ==(DamageData c1, DamageData c2)
    {
        return c1.Equals(c2);
    }

    public static bool operator !=(DamageData c1, DamageData c2)
    {
        return !c1.Equals(c2);
    }

    public static DamageData operator +(DamageData c1, DamageData c2)
    {
        DamageData output = new DamageData();
        output.attackDamage                                            = c1.attackDamage + c2.attackDamage;
        output.attackIntervalLength                                    = c1.attackIntervalLength + c2.attackIntervalLength;
        output.attackDuration                                          = c1.attackDuration + c2.attackDuration;
        output.attackIntervalTimer                                     = c1.attackIntervalTimer + c2.attackIntervalTimer;
        output.attackDurationTimer                                     = c1.attackDuration + c2.attackDuration;
        output.attackKnockback                                         = c1.attackKnockback + c2.attackKnockback;
        output.attackStagger                                           = c1.attackStagger + c2.attackStagger;
        output.canBeParried                                            = c1.canBeParried;
        output.canBeBlocked                                            = c1.canBeBlocked;
        output.StaggerDuration                                         = c1.StaggerDuration + c2.StaggerDuration;
        output.attackID                                                = c1.attackID;
        output.attackOrigin                                            = c1.attackOrigin;
        output.isBeforeFirstTick                                       = c1.isBeforeFirstTick;
        output.isFirstTick                                             = c1.isFirstTick;
        return output;
    }
}

public struct DebuffData
{
    public EDbuffType type;
    public float duration;
    public float interval;
    public float intensity;
}

//to be expanded as debuffs are implemented
public enum EDbuffType
{
    Undefined = 0
}
