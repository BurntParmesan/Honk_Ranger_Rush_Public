// File Created: 06/10/2025
// Author: Daniel Azevedo
// A script that has a abstract default class and child classes.
// Each child class contain its own stats, the class name, and class colour

using UnityEngine;
using StatList;
using Unity.VisualScripting;

public abstract class PlayerClass
{
    public EntityStats myStats;

    public string className;
    public ClassColours classColour;
    public PlayerClassScriptableObject scriptableObject;
    public PlayerClass(PlayerClassScriptableObject scriptableClass)
    {
        Init(scriptableClass);

    }
    public void Init(PlayerClassScriptableObject scriptableClass)
    {
        scriptableObject = scriptableClass;
        myStats = new EntityStats();
        if (scriptableClass != null)
        {
            myStats.health += scriptableClass.healthBoost;
            myStats.attack += scriptableClass.attackBoost;
            myStats.stamina += scriptableClass.staminaBoost;
            myStats.healthRegenRate += scriptableClass.healthRegenRateBoost;
            myStats.staminaRegenRate += scriptableClass.staminaRegenRateBoost;
            myStats.attackSpeed += scriptableClass.attackSpeedBoost;
            myStats.criticalHitChance += scriptableClass.criticalHitChance;
            myStats.movementSpeed += scriptableClass.movementSpeedBoost;
            myStats.defence += scriptableClass.defenceBoost;

            className = scriptableClass.className;
            classColour = scriptableClass.classColour;
        }
    }

    public abstract void UseAbility();
}

public class DashClass : PlayerClass
{
    public DashClass(PlayerClassScriptableObject scriptableClass) : base(scriptableClass)
    {
        Init(scriptableClass);
    }

    public override void UseAbility()
    {
        Debug.Log("Use Dash Ability");
    }
}
public class ShieldClass : PlayerClass
{
    public ShieldClass(PlayerClassScriptableObject scriptableClass) : base(scriptableClass)
    {
        Init(scriptableClass);
    }
    public override void UseAbility()
    {
        Debug.Log("Use Shield Ability" + className);

    }
}
public class StealthClass : PlayerClass
{
    public StealthClass(PlayerClassScriptableObject scriptableClass) : base(scriptableClass)
    {
        Init(scriptableClass);
    }
    public override void UseAbility()
    {
        Debug.Log("Use Stealth Ability");

        GameObject.FindFirstObjectByType<EnemyManager>().ResetAggression();
    }
}
public class ParryClass : PlayerClass
{
    public ParryClass(PlayerClassScriptableObject scriptableClass) : base(scriptableClass)
    {
        Init(scriptableClass);
    }
    public override void UseAbility()
    {
        Debug.Log("Use Parry Ability");
    }
}
