// File Created: 06/10/2025
// Author: Daniel Azevedo
// A script that has a abstract default class and child classes.
// Each child class contain its own stats, the class name, and class colour

using UnityEngine;
using StatList;

public abstract class PlayerClass
{
    public EntityStats myStats;

    public int healthBoost;
    public int attackBoost;
    public int staminaBoost;
    public int healthRegenRateBoost;
    public int staminaRegenRateBoost;
    public int attackSpeedBoost;
    public int movementSpeedBoost;
    public int defenceBoost;

    public string className;
    public ClassColours classColour;

    public void Init() 
    {
        myStats = new EntityStats();

        myStats.health += healthBoost;
        myStats.attack += attackBoost;
        myStats.stamina += staminaBoost;
        myStats.healthRegenRate += healthRegenRateBoost;
        myStats.staminaRegenRate += staminaRegenRateBoost;
        myStats.attackSpeed += attackSpeedBoost;
        myStats.movementSpeed += movementSpeedBoost;
        myStats.defence += defenceBoost;
    }

    public abstract void SetIndividualStats();

    public abstract void UseAbility();
}

public class DashClass : PlayerClass
{
    public override void SetIndividualStats()
    {
        //Stat boosts
        healthBoost = 0;
        attackBoost = 0;
        staminaBoost = 0;
        healthRegenRateBoost = 0;
        staminaRegenRateBoost = 0;
        attackSpeedBoost = 0;
        movementSpeedBoost = 0;
        defenceBoost = 0;

        className = "Spring Breeze";
        classColour = ClassColours.red;
    }

    public override void UseAbility()
    {
        Debug.Log("Use Dash Ability");
    }
}
public class ShieldClass : PlayerClass
{
    public override void SetIndividualStats()
    {
        //Stat boosts
        healthBoost = 5;
        attackBoost = 5;
        staminaBoost = -3;
        healthRegenRateBoost = -2;
        staminaRegenRateBoost = -2;
        attackSpeedBoost = -3;
        movementSpeedBoost = -2;
        defenceBoost = 2;

        className = "Formidable Oak";
        classColour = ClassColours.green;
    }

    public override void UseAbility()
    {
        Debug.Log("Use Shield Ability");
    }
}
public class StealthClass : PlayerClass
{
    public override void SetIndividualStats()
    {
        //Stat boosts
        healthBoost = -3;
        attackBoost = -2;
        staminaBoost = 5;
        healthRegenRateBoost = -2;
        staminaRegenRateBoost = 5;
        attackSpeedBoost = 5;
        movementSpeedBoost = 5;
        defenceBoost = -2;

        className = "Shady Brush";
        classColour = ClassColours.blue;
    }

    public override void UseAbility()
    {
        Debug.Log("Use Stealth Ability");

        GameObject.FindFirstObjectByType<EnemyManager>().ResetAggression();
    }
}
public class ParryClass : PlayerClass
{
    public override void SetIndividualStats()
    {
        //Stat boosts
        healthBoost = -3;
        attackBoost = 5;
        staminaBoost = 0;
        healthRegenRateBoost = 5;
        staminaRegenRateBoost = 0;
        attackSpeedBoost = 0;
        movementSpeedBoost = 0;
        defenceBoost = -5;

        className = "Sharp Stone";
        classColour = ClassColours.purple;
    }

    public override void UseAbility()
    {
        Debug.Log("Use Parry Ability");
    }
}
