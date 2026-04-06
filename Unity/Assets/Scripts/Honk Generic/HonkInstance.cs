// File Created: 10/16/2025
// Author: Michael Vogl
// A script for the most basic instance of a honk entity. Think of this as the soul of something.
// There are things like rocks in the universe, but they're simple things�not creatures.
// This thing�a creature of sorts�is a special kind of entity: it has a soul. This soul is generic
// and actual stats and such will be implemented by enemies and players. What do players
// and enemies�all living things�have in common?

// Ver 0.0.1: 10/16/2025: Michael Vogl
// +Wrote HonkInstance class
//
// Ver 0.0.2: 20/10/2025
// +Added inventory as a generic instance trait so enemies can hold stuff
//
// Ver 0.0.3: 22/10/2025
// +Added myDefinition to mirror the way ItemInstance works
//
// Ver 0.0.4: 22/10/2025
// +Removed myDefinition and migrated it to HonkCore
//
// Ver 0.0.5: 23/10/2025
// +Added constructor which initializes myDefinition
// Ver 0.0.6: 27/10/2025
// +Added initializer to active attacks, as the entity stats constructor never gets called
// Ver 0.0.7: 08/11/2025: Felix Turgeon
// +Changed initialization of myDefinition to use instance of scriptable obj.
// Ver 0.0.8: 24/11/2025: Daniel Azevedo
// + Added stat buff implementation (the add and remove function can be moved to sharedMisc, the jira task just said to put them here)
// Ver 0.0.9: 04/12/2025: Felix Turgeon
// + Made statBuffs public, with a private set, so the UI can access it
// Ver 0.1.0: 30/03/2026: Filipe Botelho
// + added debuffs
// Ver  0.1.1: 03/04/2026: Felix Turgeon
// +Added hit effect support
using StatList;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class HonkInstance : HonkEntity
{
    // HonkObject might be null if this Instance does not inhabit a physical shell (an Object). 
    public HonkObject? honkObject { get; set; } = null;
    public HonkInstance(HonkDefinition newDefinition)
    {
        //creating new instance of definition, to avoid modifying the actual scriptableObject asset -FT
        base.myDefinition = HonkDefinition.Instantiate(newDefinition);
        base.entityStats = myDefinition.defaultStats;
        base.entityStats.Owner = this;
        base.entityStats.activeAttacks = new List<DamageData>();
        hitEffectPrefab = myDefinition.hitEffectPrefab;
    }

    // Inventory
    public Inventory inventory;
    public VisualEffect hitEffect { get; set; }
    public GameObject hitEffectPrefab { get; set; }
    public virtual void InitInventory() { }

    // Buffs
    public List<StatBuffs> statBuffs { get; private set; } = new List<StatBuffs>();
    public Dictionary<string, StatBuffs> statDebuffs { get; private set; } = new Dictionary<string, StatBuffs>();
    public virtual void AddBuff(StatBuffs buffs)
    {
        bool saveBuff = true;

        //Add stat buff
        foreach (var buff in buffs.buffList)
        {
            switch (buff.Key)
            {
                case EStats.AttackDamage:
                    entityStats.attackDamage += buff.Value;
                    break;
                case EStats.AttackExtraDamage:
                    entityStats.attackExtraDamage += buff.Value;
                    break;
                case EStats.AttackSpeed:
                    entityStats.attackSpeed += buff.Value;
                    break;
                case EStats.AttackCriticalHitChance:
                    entityStats.attackCriticalHitChance += buff.Value;
                    break;
                case EStats.Defence:
                    entityStats.defence += buff.Value;
                    break;
                case EStats.Health:
                    entityStats.health += buff.Value;
                    break;
                case EStats.HealthMax:
                    entityStats.healthMax += buff.Value;
                    break;
                case EStats.HealthExtra:
                    entityStats.healthExtra += buff.Value;
                    break;
                case EStats.HealthRegenRate:
                    entityStats.healthRegenRate += buff.Value;
                    break;
                case EStats.MovementSpeed:
                    //Capping movement speed
                    if (entityStats.movementSpeed < 120)
                        entityStats.movementSpeed += buff.Value;
                    else
                    {
                        saveBuff = false;
                        //If speed is too fast, dont 
                        StatBuffs stamina = new StatBuffs();
                        stamina.buffList = new System.Collections.Generic.Dictionary<StatList.EStats, int>();
                        stamina.buffList.Add(StatList.EStats.Stamina, buff.Value);
                        AddBuff(stamina);
                        Debug.Log("move speed" + entityStats.movementSpeed);
                    }
                    break;
                case EStats.Stamina:
                    entityStats.stamina += buff.Value;
                    break;
                case EStats.StaminaMax:
                    entityStats.staminaMax += buff.Value;
                    break;
                case EStats.StaminaRegenRate:
                    entityStats.staminaRegenRate += buff.Value;
                    break;
            }

            //Add to list of stat buffs
            if (saveBuff)
                statBuffs.Add(buffs);
        }

    }
    //used to add debuffs to the player, debuffID is used to not give the same debuff
    public virtual void AddDebuff(string debuffID, StatBuffs buffs, float duration)
    {
        if (statDebuffs.ContainsKey(debuffID))
        {
            return;
        }
        statDebuffs.Add(debuffID, buffs);
        AddBuff(buffs);
        GameManager.Instance.StartCoroutine(DebuffDuration(debuffID, buffs, duration));
    }
    public virtual void RemoveBuff(StatBuffs buffs)
    {
        //Check if player has the buff
        if (!statBuffs.Contains(buffs))
            return;

        //Remove stat buff
        foreach (var buff in buffs.buffList)
        {
            switch (buff.Key)
            {
                case EStats.AttackDamage:
                    entityStats.attackDamage -= buff.Value;
                    break;
                case EStats.AttackExtraDamage:
                    entityStats.attackExtraDamage -= buff.Value;
                    break;
                case EStats.AttackSpeed:
                    entityStats.attackSpeed -= buff.Value;
                    break;
                case EStats.AttackCriticalHitChance:
                    entityStats.attackCriticalHitChance -= buff.Value;
                    break;
                case EStats.Defence:
                    entityStats.defence -= buff.Value;
                    break;
                case EStats.Health:
                    entityStats.health -= buff.Value;
                    break;
                case EStats.HealthMax:
                    entityStats.healthMax -= buff.Value;
                    break;
                case EStats.HealthExtra:
                    entityStats.healthExtra -= buff.Value;
                    break;
                case EStats.HealthRegenRate:
                    entityStats.healthRegenRate -= buff.Value;
                    break;
                case EStats.MovementSpeed:
                    entityStats.movementSpeed -= buff.Value;
                    break;
                case EStats.Stamina:
                    entityStats.stamina -= buff.Value;
                    break;
                case EStats.StaminaMax:
                    entityStats.staminaMax -= buff.Value;
                    break;
                case EStats.StaminaRegenRate:
                    entityStats.staminaRegenRate -= buff.Value;
                    break;
            }
        }
        statBuffs.Remove(buffs);
    }
    private IEnumerator DebuffDuration(string debuffID, StatBuffs buff, float duration)
    {
        yield return new WaitForSeconds(duration);
        RemoveBuff(buff);
        statDebuffs.Remove(debuffID);
    }
}
