// Author: Michael Vogl
// File Created: 16/09/2025
// A script which stores default parameters and things to be reused in custom editor extensions

// Ver 0.0.2: 16/09/2025: Michael Vogl
// +Added EditorStyles namespace, Default class and basic styles

// Ver 0.0.3: 18/09/2025: Michael Vogl
// +Renamed this script to SharedMisc.cs
// +Added InstanceTools namespace

// Ver 0.0.4: 06/10/2025: Daniel Azevedo
// +Added entity stats for player and enemies

// Ver 0.0.5: 13/10/2025: Daniel Azevedo
// +Renamed entity stats and added additional stats covered in group combat meeting
// +Added custom arguments to default constructor
// +Commented the stats so we understand what is and is not a percentage

// Ver 0.0.6: 16/10/2025: Michael Vogl
// +Refactored UpdateDamageData() function and moved it into EntityStats
// +Forced IStats implementations to include an EntityStats
// +Added DamageData to EntityStats class

// Ver 0.0.7: 17/10/2025: Michael Vogl
// +Added enum for Item Types so that it can be accessed and expanded from anywhere

// Ver 0.0.8: 17/10/2025: Michael Vogl
// +Moved setter with Mathf.Clamp for health into it's own function called by the setter

// Ver 0.0.9: 17/10/2025: Michael Vogl
// +Fixed Stack Overflow by making private variables for the getter/setter. It was recursively calling it's own getter to get it's getter

// Ver 0.0.10: 22/10/2025: Michael Vogl
// +Migrated E_WeaponRangeType from WeaponInstance to SharedMisc.cs
// +Removed the underscore in EWeaponType

// Ver 0.0.11: 23/10/2025: Michael Vogl
// +Added CreateEnemyInstance function to SharedTools
// +Updated all SharedTools instance creators to require a definition

// Ver 0.0.12: 24/10/2025: Michael Vogl
// +Added EHonkScene enum for better scene loading
// +Wrote new HonkSceneTools static class to replace old borked scene loading interface

// Ver 0.0.13: 26/10/2025: Michael Vogl
// +Unified ClassColour and EPLayerClassType into one beautiful class
// +Added a spiffy getter for class colours
// +Added an extra spiffy getter for class type scripts
// +Modified player constructor in CreatePlayerInstance to take in a PlayerClassDefinition
// +Migrated settings struct to new namespace, HonkSettings
// +Added WhereAreWe function to HonkScenes namespace (I really love how much fun this file is?it makes me extraordinarily happy)
// +Adjusted the tab stops of the settings getter setters so they're neat
// +Made switch statements really good-looking and neat by adding default and making them inline
// +Relaigned everything

// Ver 0.0.14: 27/10/2025: Michael Vogl
// +Added CreateWeaponInstance function for parity with the other instances

// Ver 0.0.15: 27/10/2025: Felix Turgeon
// +Modified UpdateDamageData function to fix bug where damage datas are never removed once complete

// Ver 0.0.16: 29/10/2025: Thomas Rozon
// + Added public struct EnemySpawningData


// Ver 0.0.17: 05/11/2025: Patrick McLaren
// + Added AudioEnums

// Ver 0.0.18: 05/11/2025: Michael Vogl
// + Added function to remove damage data

// Ver 0.0.18: 08/11/2025: F?lix Turgeon
// + Made private EntityStat members serializable

// Ver 0.0.19: 12/11/2025: Felix Turgeon
// +Added static list of supported resolutions

// Ver 0.0.20: 28/11/2025: Felix Turgeon
// +Added check to see current window mode in settings

// Ver 0.0.21: 24/11/2025: Daniel Azevedo
// +Adding buffs to stats namespace

// Ver 0.0.22: 25/11/2025: Daniel Azevedo
// +Adding buff instance tools

// Ver 0.0.23: 03/12/2025: Michael Vogl
// +Rewrote enums as three separate categories so that they're modular as originally intended
// +Created AudioLookupData struct and wrote switch statement to look up audio data categories

// Ver 0.0.24: 03/12/2025: Daniel Azevedo
// +Adding brightness changes

// Ver 0.0.25: 03/12/2025: Felix Turgeon
// + added camera sensitivity setting

// Ver 0.0.26: 05/12/2025: Felix Turgeon
// + adjusted how damage mitigation is calculated to use floats instead of ints
// +changed logic in DisplayModeBool() to count borderless as a fullscreen display mode

// Ver 0.0.27: 19/01/2026: Felix Turgeon
// +Added JSON properties to Entity stats for serialization


// Ver 0.0.28: 19/01/2026: Filipe Botelho
// + added a spawn POS and ROT to EnemySpawningData

// Ver 0.0.29: 06/02/2026: Michael Vogl
// + Removed attack interval timer since that will only be used by the firing weapon

// Ver 0.0.29: 06/02/2026: Michael Vogl
// + Removed attack interval timer since that will only be used by the firing weapon

// Ver 0.0.28: 31/01/2026: Felix Turgeon
// +added deep copy constructor
// +began adding knockback effect when taking damage

// Ver 0.0.28: 04/02/2026: Felix Turgeon
// +added json specific constructor

// Ver 0.0.29: 01/02/2026: Daniel Azevedo
// + Added shadow settings

// Ver 0.0.30: 03/02/2026: Filipe Botelho
// + added EItemRarity to ItemsGeneric
// + added level, XP and XPMax to entity stats
// + added LevelUpDefaultStats and LevelUpEntity
// Ver 0.0.31: 04/02/2026: Felix Turgeon
// +added calls to death events

// Ver 0.0.31: 20/02/2026: Thomas Rozon
// + Commented out second damage calc. Was duplicating damage

// Ver 0.0.32: 02/27/2025: Daniel Azevedo
// + Added tutorial support


// Ver 0.0.33: 22/02/2026: Felix Turgeon
// +knockback now accounts for the normal of the ground
//

// Ver. 0.0.34: 09/03/2026: Aimee Shields
// + Migrated Loot generation function from the Consumable definition to 
// here so that non-consumables can generate loot for the reward screen
//
// Ver. 0.0.35: 18/03/2026: Samuel Hogan
// + Added GroupTools, including:
//      + EReportToGroupType (type of report)
//      + SReportToGroup (format for reports, including information of what type of report it is and the index of the reporter)

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace EditorStyles
{
    public static class editorStyles
    {
        public static GUIStyle headerOne;               //Style for headers
        public static GUIStyle headerTwo;               //Style for headers
        public static GUIStyle green;                   //Style for green text
        public static GUIStyle greenBold;               //Style for bold, green text
        public static GUIStyle red;                     //Style for red text
        public static GUIStyle redBold;                 //Style for red, bold text
        public static GUIStyle italic;                  //Style for italic text
        public static GUIStyle bold;                    //Style for bold text

        static editorStyles()
        {
            headerOne = new GUIStyle();
            headerOne.fontStyle = FontStyle.Bold;
            headerOne.normal.textColor = Color.white;
            headerOne.alignment = TextAnchor.MiddleCenter;
            headerOne.fontSize = 16;

            headerTwo = new GUIStyle();
            headerTwo.fontStyle = FontStyle.Bold;
            headerTwo.normal.textColor = Color.white;
            headerTwo.alignment = TextAnchor.MiddleCenter;
            headerTwo.fontSize = 13;

            green = new GUIStyle();
            green.normal.textColor = Color.green;

            greenBold = new GUIStyle();
            greenBold.fontStyle = FontStyle.Bold;
            greenBold.normal.textColor = Color.green;

            red = new GUIStyle();
            red.normal.textColor = Color.red;

            redBold = new GUIStyle();
            redBold.fontStyle = FontStyle.Bold;
            redBold.normal.textColor = Color.red;

            italic = new GUIStyle();
            italic.fontStyle = FontStyle.Italic;
            italic.normal.textColor = Color.white;

            bold = new GUIStyle();
            bold.fontStyle = FontStyle.Bold;
            bold.normal.textColor = Color.gray8;
        }
    }
}

//A namespace of shared functions which can be called to create item instances
namespace InstanceTools
{
    public static class SharedTools
    {
        public static ItemInstance CreateItemInstance(ItemDefinition itemDefinition)
        {
            return new ItemInstance(itemDefinition);
        }

        public static BuffInstance CreateBuffInstance(BuffDefinition buffDefinition)
        {
            return new BuffInstance(buffDefinition);
        }
        public static WeaponInstance CreateWeaponInstance(WeaponDefinition weaponDefinition)
        {
            return new WeaponInstance(weaponDefinition);
        }

        public static PlayerInstance CreatePlayerInstance(PlayerDefinition playerDefinition)
        {
            return new PlayerInstance(playerDefinition);
        }

        public static EnemyInstance CreateEnemyInstance(EnemyDefinition enemyDefinition)
        {
            return new EnemyInstance(enemyDefinition);
        }
    }
}

namespace RewardTools 
{ 
    public class LootGeneration
    {
        public EnemyDropTable dropTable;
        public List<ItemDefinition> SetupLootReward(TaskDifficulty taskDifficulty, EnemyDropTable dropTable)
        {
            List<ItemDefinition> loot = new List<ItemDefinition>();
            for (int i = 0; i < 3; i++)//TODO hardcoded to 3 for now
            {
                foreach (EnemyDropSection section in dropTable.enemyDrops)
                {
                    int lootCountCheck = loot.Count;
                    //get loot based on propibility
                    if (UnityEngine.Random.Range(0, 100) <= section.sectionRollChance)
                    {
                        int cumalativeDropChance = 0;
                        int randomNum = UnityEngine.Random.Range(0, 100);

                        foreach (EnemyDrop drop in section.possibleDrops)
                        {
                            ItemDefinition rewardItem = (drop.drop.GetComponent<ItemObject>()._InitDefinition as ItemDefinition);
                            if (randomNum >= cumalativeDropChance && randomNum <= cumalativeDropChance + drop.dropChance && !loot.Contains(rewardItem))
                            {
                                loot.Add(rewardItem);
                                break;
                            }
                            else
                            {
                                cumalativeDropChance += drop.dropChance;
                            }
                        }
                    }
                    //add loot as a failsafe
                    if (lootCountCheck == loot.Count)
                    {
                        //find first new item
                        foreach (EnemyDrop drop in section.possibleDrops)
                        {
                            ItemDefinition rewardItem = (drop.drop.GetComponent<ItemObject>()._InitDefinition as ItemDefinition);
                            if (!loot.Contains(rewardItem))
                            {
                                loot.Add(rewardItem);
                            }
                        }
                        //if the count is still the same just add the first item in the list as a failsafe
                        if (lootCountCheck == loot.Count)
                        {
                            loot.Add(section.possibleDrops[0].drop.GetComponent<ItemObject>()._InitDefinition as ItemDefinition);
                        }
                    }
                }
            }
            return loot;
        }
    }
}


namespace StatList
{

    [System.Serializable]
    public class EntityStats
    {

        //Stat backing fields
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _attackDamage;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _attackExtraDamage;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _attackSpeed;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _attackCriticalHitChance;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _defence;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _health;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _healthMax;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _healthExtra;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _healthRegenRate;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _movementSpeed;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _stamina;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _staminaMax;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _staminaRegenRate;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _knockbackResistance;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _startingStaggerResistance;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _staggerResistance;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _staggerResistanceMax;
        [Newtonsoft.Json.JsonProperty][SerializeField] private float _staggerImmunityTimeMax;
        [Newtonsoft.Json.JsonProperty][SerializeField] private bool _canStagger;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _level;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _experiencePoints;
        [Newtonsoft.Json.JsonProperty][SerializeField] private int _experiencePointsMax;


        //Stats
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int attackDamage { get { return _attackDamage; } set { _attackDamage = value; } }                                           //The player's damage multiplier in game
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int attackExtraDamage { get { return _attackExtraDamage; } set { _attackExtraDamage = value; } }                            //The player's extra damage on top of base damage at runtime
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int attackSpeed { get { return _attackSpeed; } set { _attackSpeed = value; } }                                              //Scalar for how fast the player's attacks happen
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int attackCriticalHitChance { get { return _attackCriticalHitChance; } set { _attackCriticalHitChance = value; } }          //Chance out of 100 the player will score a critical hit
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int defence { get { return _defence; } set { _defence = value; } }                                                          //The player's defense multiplier in game
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int health { get { return _health; } set { _health = Mathf.Clamp(value, 0, healthMax + _healthExtra); } }                   //The player's current health in game
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int healthMax { get { return _healthMax; } set { _healthMax = value; } }                                                    //The player's maximum health at runtime
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int healthExtra { get { return _healthExtra; } set { _healthExtra = value; } }                                              //The player's extra health on top of base health at runtime
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int healthRegenRate { get { return _healthRegenRate; } set { _healthRegenRate = value; } }                                  //How fast the player's health regenerates in game
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int movementSpeed { get { return _movementSpeed; } set { _movementSpeed = value; } }                                        //The player's speed multiplier in game
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int stamina { get { return _stamina; } set { _stamina = value; } }                                                          //The player's current stamina in game
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int staminaMax { get { return _staminaMax; } set { _staminaMax = value; } }                                                 //The player's maximum stamina at runtime
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int staminaRegenRate { get { return _staminaRegenRate; } set { _staminaRegenRate = value; } }                               //How fast the player's stamina regernates in game
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int knockbackResistance { get { return _knockbackResistance; } set { _knockbackResistance = value; } }                      //How much to reduce incoming knockback by
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int startingStaggerResistance { get { return _startingStaggerResistance; } set { _startingStaggerResistance = value; } }    //How much stagger resistance the entity starts with
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int staggerResistance { get { return _staggerResistance; } set { _staggerResistance = value; } }                            //How much stagger resistance the entity has once regenerated
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int staggerResistanceMax { get { return _staggerResistanceMax; } set { _staggerResistanceMax = value; } }                   //How the maximum stagger resistance an entity can have
        [Newtonsoft.Json.JsonIgnore][SerializeField] public float staggerImmunityTimeMax { get { return _staggerImmunityTimeMax; } set { _staggerImmunityTimeMax = value; } }           //How long the entity is immune to stagger for
        [Newtonsoft.Json.JsonIgnore][SerializeField] public bool canStagger { get { return _canStagger; } set { _canStagger = value; } }                                                //if the entity can recieve stagger 
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int level { get { return _level; } set { _level = value; } }                                              //Current Level if the Entity
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int experiencePoints { get { return _experiencePoints; } set { _experiencePoints = value; } }                        //Current XP if the Entity
        [Newtonsoft.Json.JsonIgnore][SerializeField] public int experiencePointsMax { get { return _experiencePointsMax; } set { _experiencePointsMax = value; } }                  //XP needed to level up

        //Stat Calculation Values
        [Newtonsoft.Json.JsonIgnore] private const int scalarDivider = 100;              //Value to divide to get percentatge (ex: moveSpeed = movement / ScalarDivider to get pct)
        [Newtonsoft.Json.JsonIgnore] private const int KnockbackForceMultiplier = 100;   //Value to multilpy knockback force by
        [Newtonsoft.Json.JsonIgnore] private const int healthRegenBase = 1;              //Value added to health after every x amount of seconds
        [Newtonsoft.Json.JsonIgnore] private const int staminaRegenBase = 20;            //Value added to Stamina after every x amount of seconds
        [Newtonsoft.Json.JsonIgnore] private const int staggerRegenBase = 20;            //Value added to Stamina after every x amount of seconds

        [Newtonsoft.Json.JsonIgnore] public int ScalarDivider { get { return scalarDivider; } }
        [Newtonsoft.Json.JsonIgnore] public int HealthRegenBase { get { return healthRegenBase; } }
        [Newtonsoft.Json.JsonIgnore] public int StaminaRegenBase { get { return staminaRegenBase; } }
        [Newtonsoft.Json.JsonIgnore] public int StaggerRegenBase { get { return staggerRegenBase; } }

        //Other variables for entities to keep track of
        [Newtonsoft.Json.JsonIgnore]
        public List<DamageData> activeAttacks { get; set; } = new List<DamageData>();
        public bool lastHitWasCrit = false;
        [Newtonsoft.Json.JsonIgnore] public HonkEntity Owner;


        //Default constructor
        public EntityStats(
            int startAttackDamage = PlayerDefaultStats.baseAttackDamage,
            int startAttackExtraDamage = PlayerDefaultStats.baseAttackExtraDamage,
            int startAttackSpeed = PlayerDefaultStats.baseAttackSpeed,
            int startCriticalHitChance = PlayerDefaultStats.baseAttackCritChance,
            int startDefence = PlayerDefaultStats.baseDefence,
            int startHealth = PlayerDefaultStats.baseHealthMax,
            int startHealthMax = PlayerDefaultStats.baseHealthMax,
            int startHealthExtra = PlayerDefaultStats.baseHealthExtra,
            int startHealthRegenRate = PlayerDefaultStats.baseHealthRegenRate,
            int startMovementSpeed = PlayerDefaultStats.baseMovementSpeed,
            int startStamina = PlayerDefaultStats.baseStaminaMax,
            int startStaminaMax = PlayerDefaultStats.baseStaminaMax,
            int startStaminaRegenRate = PlayerDefaultStats.baseStaminaRegenRate,
            int startKnockbackResistance = PlayerDefaultStats.baseKnockbackResist,
            int startStartingStaggerResistance = PlayerDefaultStats.baseStartingStaggerResistance,
            int startStaggerResistance = PlayerDefaultStats.baseStaggerResistance,
            int startStaggerResistanceMax = PlayerDefaultStats.baseStaggerResistanceMax,
            float startStaggerImmunityTimeMax = PlayerDefaultStats.baseStaggerImmunityTimeMax,
            bool startCanStagger = PlayerDefaultStats.baseCanStagger,
            int startLevel = PlayerDefaultStats.baseLevel,
            int startXP = PlayerDefaultStats.baseXP,
            int startXPMax = PlayerDefaultStats.baseXPMax
            )
        {
            attackDamage = startAttackDamage;
            attackExtraDamage = startAttackExtraDamage;
            attackSpeed = startAttackSpeed;
            attackCriticalHitChance = startCriticalHitChance;
            defence = startDefence;
            health = startHealth;
            healthMax = startHealthMax;
            healthExtra = startHealthExtra;
            healthRegenRate = startHealthRegenRate;
            movementSpeed = startMovementSpeed;
            stamina = startStamina;
            staminaMax = startStaminaMax;
            staminaRegenRate = startStaminaRegenRate;
            knockbackResistance = startKnockbackResistance;
            startingStaggerResistance = startStartingStaggerResistance;
            staggerResistance = startStartingStaggerResistance;
            staggerResistanceMax = startStaggerResistanceMax;
            staggerImmunityTimeMax = startStaggerImmunityTimeMax;
            canStagger = startCanStagger;
            level = startLevel;
            experiencePoints = startXP;
            experiencePointsMax = startXPMax;
            activeAttacks = new List<DamageData>();
        }

        //deep copy constructor
        public EntityStats(EntityStats source)
        {
            attackDamage = source.attackDamage;
            attackExtraDamage = source.attackExtraDamage;
            attackSpeed = source.attackSpeed;
            attackCriticalHitChance = source.attackCriticalHitChance;
            defence = source.defence;
            health = source.health;
            healthMax = source.healthMax;
            healthExtra = source.healthExtra;
            healthRegenRate = source.healthRegenRate;
            movementSpeed = source.movementSpeed;
            stamina = source.stamina;
            staminaMax = source.staminaMax;
            staminaRegenRate = source.staminaRegenRate;
            knockbackResistance = source.knockbackResistance;
            startingStaggerResistance = source.startingStaggerResistance;
            staggerResistance = source.startingStaggerResistance;
            staggerImmunityTimeMax = source.staggerImmunityTimeMax;
            canStagger = source.canStagger;
            level = source.level;
            experiencePoints = source.experiencePoints;
            experiencePointsMax = source.experiencePointsMax;
            activeAttacks = new List<DamageData>();
        }
        [JsonConstructor]
        private EntityStats()
        {

        }


        //Updates the damage data. Called by owner on Update()
        public void UpdateDamageData()
        {
            //Don't bother if we've got no active attacks
            if (activeAttacks == null || activeAttacks.Count == 0)
                return;
            List<DamageData> damageToRemove = new List<DamageData>();
            foreach (DamageData attack in activeAttacks)
            {
                bool attackOver = attack.AttackDurationTick();
                try
                {
                    if (attack.attackOrigin.weaponHolder != null)
                    {
                        //TUTORIAL Specific
                        if (GameManager.Instance.inTutorial)
                            AttackTutorial(attack);

                        //Accounting for entity's defence
                        int attackerAttack = attack.attackOrigin.weaponHolder.entityStats.attackDamage;
                        int defenderDefence = this.defence;

                        //Zero checking
                        if (attackerAttack == 0)
                        {
                            Debug.Log("Attack was 0? it is now default scalar value");
                            attackerAttack = scalarDivider;
                        }
                        if (defenderDefence == 0)
                        {
                            Debug.Log("Defence was 0? it is now default scalar value");
                            defenderDefence = scalarDivider;
                        }

                        //results in a floating point number denoting how much damage they should take, applied to the attack damage later on
                        float calculatedDamage = (float)attackerAttack / (float)defenderDefence;

                        //Crit chance
                        bool crit = (UnityEngine.Random.Range(0.0f, 1.0f)) <= (attack.attackOrigin.weaponHolder.entityStats.attackCriticalHitChance / scalarDivider);
                        if (crit)
                        {
                            calculatedDamage *= 3;
                            Debug.Log(crit);
                        }
                        lastHitWasCrit = crit;

                        this.health = Mathf.Clamp(this.health - (int)((float)attack.attackDamage * calculatedDamage), 0, this.healthMax);
                        if(Owner is PlayerInstance pI)
                        {
                            GameManager.Instance.HonkEventManager.playerDamagedEvent.Invoke(HonkEventType.GameEvent, pI.Definition.entityName, pI, (int)((float)attack.attackDamage * calculatedDamage));
                        }
                        else if(Owner is EnemyInstance eI)
                        {
                            GameManager.Instance.HonkEventManager.enemyDamagedEvent.Invoke(HonkEventType.GameEvent, eI.Definition.entityName, eI, (int)((float)attack.attackDamage * calculatedDamage));
                        }

                        if (attack.isFirstTick)
                        {
                            //applying knockback
                            float knockbackAmount = Mathf.Max(attack.attackKnockback - attack.attackKnockback * (((float)this.knockbackResistance) / 100.0f), 0);
                            if (knockbackAmount > 0)
                            {

                                //determine line between attacker and receiver
                                Vector3 attackOriginPos = attack.attackOrigin.weaponHolder.honkObject.gameObject.transform.position;
                                if (Owner is HonkInstance ownerInstance)
                                {
                                    if (ownerInstance?.honkObject?.gameObject != null)
                                    {
                                        Vector3 receiverPos = ownerInstance.honkObject.gameObject.transform.position;
                                        Vector3 forceDir = (receiverPos - attackOriginPos).normalized;

                                        Vector3 groundTangent = forceDir - Vector3.Project(forceDir, GetGroundNormal());
                                        forceDir = groundTangent.normalized;
                                        //apply force in that direction
                                        var rb = ownerInstance.honkObject.gameObject.GetComponent<Rigidbody>();
                                        if (rb != null)
                                        {
                                            rb.AddForce(forceDir * (knockbackAmount * KnockbackForceMultiplier), ForceMode.Impulse);
                                        }
                                    }
                                }
                            }
                        }

                        //applying stagger
                        if (canStagger)
                        {
                            staggerResistance -= attack.attackStagger;
                            if (staggerResistance < 0)
                            {
                                if (Owner is HonkInstance ownerInstance)
                                {
                                    ownerInstance.honkObject.TriggerStagger(attack.StaggerDuration);
                                }
                            }
                        }
                        else
                        {
                            //Debug.Log("WeaponHolder was null ;-; ");
                            //this.health = Mathf.Clamp(this.health - attack.attackDamage, 0, this.healthMax);
                        }
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Could not process attack. Details: {e.Message} - {e.InnerException} - {e.StackTrace}");
                }

                if (attackOver)
                {
                    damageToRemove.Add(attack);
                }
            }
            //reworked how attacks are removed from the list, as they werent being removed beforehand -FT
            if (damageToRemove.Count > 0)
            {
                foreach (DamageData removeMe in damageToRemove)
                {
                    RemoveAttack(removeMe);
                }
            }
        }

        private static void AttackTutorial(DamageData attack)
        {
            //If attacker is player increment tutorial counter
            if (attack.attackOrigin.weaponHolder.honkObject == GameManager.Instance.GetPlayer)
            {
                TutorialScriptableObject tut = TutorialManager.Instance.tutorials[TutorialManager.ETutorialType.Attack];
                if (tut.IsActive)
                {
                    tut.TimesRepeated++;
                    TutorialManager.Instance.tutorialUI.UpdateTimesCompleted();
                    if (tut.TimesToRepeat == tut.TimesRepeated)
                    {
                        TutorialManager.Instance.CompleteTutorial(TutorialManager.ETutorialType.Attack);
                    }
                }
            }
        }

        public Vector3 GetGroundNormal()
        {
            if (Owner is HonkInstance hi)
            {
                RaycastHit groundHitInfo = new RaycastHit();
                Vector3 startPos = hi.honkObject.transform.position;
                startPos.y += 0.5f;
                RaycastHit[] hitInfos = Physics.SphereCastAll(startPos, 0.5f, Vector3.down, 2);
                bool validGroundFound = false;
                float minGroundDist = float.MaxValue;
                foreach (RaycastHit hitInfo in hitInfos)
                {
                    float surfaceAngle = MathUtils.CalcVerticalAngle(hitInfo.normal);
                    if (surfaceAngle < 45.0f || hitInfo.distance <= 0.0f)
                    {
                        continue;
                    }

                    if (hitInfo.distance < minGroundDist)
                    {
                        minGroundDist = hitInfo.distance;

                        groundHitInfo = hitInfo;

                        validGroundFound = true;
                    }

                }
                if (validGroundFound)
                {
                    return groundHitInfo.normal;
                }
            }
            return Vector3.up;
        }
        public void RemoveAttack(DamageData attack)
        {
            for (int x = 0; x < activeAttacks.Count; x++)
            {
                if (attack.attackID == activeAttacks[x].attackID)
                {
                    activeAttacks.RemoveAt(x);
                    return;
                }
            }
        }

        public void ResetStagger()
        {
            staggerResistance = staggerResistanceMax;
        }

        public void LevelUpEntity()
        {
            attackDamage += LevelUpDefaultStats.LevelUpAttackDamage;
            defence += LevelUpDefaultStats.LevelUpDefence;
            healthMax += LevelUpDefaultStats.LevelUpHealthMax;
            staminaMax += LevelUpDefaultStats.LevelUpStaminaMax;
            experiencePointsMax *= LevelUpDefaultStats.LevelUpExperiencePointsMax;
            level += LevelUpDefaultStats.LevelUpLevel;
        }
    }
    //Enum of stats for stat buff implementation
    public enum EStats
    {
        AttackDamage,
        AttackExtraDamage,
        AttackSpeed,
        AttackCriticalHitChance,
        Defence,
        Health,
        HealthMax,
        HealthExtra,
        HealthRegenRate,
        MovementSpeed,
        Stamina,
        StaminaMax,
        StaminaRegenRate,
        Default,
    }

    public struct StatBuffs
    {
        //Dictionary of stats and how much they buff them
        public Dictionary<EStats, int> buffList;
    }
    public static class PlayerDefaultStats
    {
        public const int baseAttackDamage = 100;                //Scalar for the player's base damage at a baseline of 100%
        public const int baseAttackExtraDamage = 0;             //The player's extra damage on top of base damage as a full number
        public const int baseAttackSpeed = 100;                 //Scalar for the player's attack speed at a baseline of 100%
        public const int baseAttackCritChance = 30;             //Chance out of 100% that the player will land a critical hit
        public const int baseDefence = 100;                     //Scalar for the player's base defense at a baseline of 100%
        public const int baseHealthMax = 100;                   //Scalar for the player's maximum health at a baseline of 100%
        public const int baseHealthExtra = 0;                   //The player's extra health on top of base health as a full number
        public const int baseHealthRegenRate = 100;             //Scalar for the speed at which the player's health regenerates at a baseline of 100%
        public const int baseMovementSpeed = 100;               //Scalar for the player's movement speed at a baseline of 100%
        public const int baseStaminaMax = 100;                  //The player's maximum stamina at runtime
        public const int baseStaminaRegenRate = 100;            //Scalar for the speed at which the player's stamina regenerates at a baseline of 100%
        public const int baseKnockbackResist = 75;              //scalar for the player's knockback resistance.
        public const int baseStartingStaggerResistance = 75;    //scalar for the player's starting stagger resistance.
        public const int baseStaggerResistance = 75;            //scalar for the player's stagger resistance.
        public const int baseStaggerResistanceMax = 75;         //scalar for the player's maxiumu stagger resistance.
        public const float baseStaggerImmunityTimeMax = .5f;       //scalar for the player's maxiumu stagger resistance.
        public const bool baseCanStagger = true;
        public const int baseLevel = 1;
        public const int baseXP = 0;
        public const int baseXPMax = 100;
    }
    //Stats that will increase on levelup
    public static class LevelUpDefaultStats
    {
        public const int LevelUpAttackDamage = 2;
        public const int LevelUpDefence = 2;
        public const int LevelUpHealthMax = 2;
        public const int LevelUpStaminaMax = 2;
        public const int LevelUpExperiencePointsMax = 2;
        public const int LevelUpLevel = 1;
    }

    [System.Serializable]
    public class EnemySpawningData
    {
        public EnemyDefinition definition;
        public int maxPopulation;
        public int probability;
        public int dangerValue;
        public Vector3 spawnPOS;
        public float spawnROT;
        public int level;
    }
}




//Namespace for item types
namespace ItemsGeneric
{
    [System.Serializable]
    public enum EItemType
    {
        None,
        Generic,
        Weapon,
        Consumable,
        Buff,
    }

    // Range Type, can add more if needed
    [System.Serializable]
    public enum EWeaponType
    {
        Unknown = 0,
        Jab = 1,        //Direct Hits
        Swing = 2,      //Damage Via Swing
        Ranged = 3,     //Damage Via Projectile

        AOE = 4,        //Damage in a set radius
    }

    [System.Serializable]
    public enum EItemRarity
    {
        Common = 111,   //white
        Uncommon = 010, //green
        Rare = 001,     //blue
        Epic = 101,     //purple
        Legendary = 110,//yellow
        //DEBUG = 100,    //red
        MAX=2,
        None=0
    }
}

//Namespace for our happy little scene manager tools
namespace HonkSceneTools
{
    //Usage: "gameManager.LoadScene(HonkScenes.Menu);"...it's that easy!

    //Static class to reference scenes with
    public static class HonkScenes
    {
        public static HonkScene Intro => new HonkScene(HonkScene.EHonkScene.Intro);
        public static HonkScene Menu => new HonkScene(HonkScene.EHonkScene.Menu);
        public static HonkScene Game => new HonkScene(HonkScene.EHonkScene.Game);
        public static HonkScene Tutorial => new HonkScene(HonkScene.EHonkScene.Tutorial);
        public static HonkScene Nowhere => new HonkScene(HonkScene.EHonkScene.Nowhere);

        public static HonkScene WhereAreWe(int buildIndex)
        {
            switch (buildIndex)
            {
                case (0): return Intro;
                case (1): return Menu;
                case (2): return Game;
                case (3): return Tutorial;
                default: return Nowhere;
            }
        }

        public class HonkScene
        {
            //Constructor for a HonkScene
            public HonkScene(EHonkScene scene)
            {
                this._honkScene = scene;
            }

            //Backing field for the honk scene enum
            public EHonkScene _honkScene;

            //Getters
            public string Name { get { return SceneManager.GetSceneByBuildIndex((int)_honkScene).ToString(); } }
            public int Index { get { return (int)_honkScene; } }
            public Scene Scene { get { return SceneManager.GetSceneByBuildIndex((int)_honkScene); } }

            //An enum to store scene data as ints
            public enum EHonkScene : int
            {
                Intro = 0,
                Menu = 1,
                Game = 2,
                Tutorial = 3,
                Nowhere
            }

            //Operators & operator overrides
            public static bool operator ==(HonkScene a, EHonkScene b)
            {
                return a != null && a._honkScene == b;
            }

            public static bool operator !=(HonkScene a, EHonkScene b)
            {
                return !(a == b);
            }

            public override bool Equals(object obj)
            {
                if (obj is HonkScene lhs)
                    return _honkScene == lhs._honkScene;

                if (obj is EHonkScene rhs)
                    return _honkScene == rhs;

                return false;
            }

            public override int GetHashCode() => _honkScene.GetHashCode();
        }
    }
}

namespace HonkSettings
{
    //A static class to store a list of supported resolutions to use anywhere, but probably just the settings ui
    public static class ScreenResolutions
    {
        public static List<Vector2> SupportedResolutions = new List<Vector2>()
        {
            new Vector2(1280, 720),
            new Vector2(1920, 1080),
            new Vector2(2560, 1440),
            new Vector2(3840, 2160)
        };
    }



    //A struct to store game settings at runtime
    [System.Serializable]
    public struct RuntimeGameSettings
    {
        //Bool for unapplied changes. When this is checked, the game will apply the settings
        public bool settingsChanged;

        //Constants set before runtime
        [SerializeField] private const float fovMax = 120.0f;
        [SerializeField] private const float fovMin = 50.0f;

        [SerializeField] private const float cameraSensitivityMax = 1.5f;
        [SerializeField] private const float cameraSensitivityMin = 0.5f;

        //Enum for application display mode
        [System.Serializable]
        public enum EDisplayMode
        {
            Windowed = 0,
            Borderless = 1,
            Fullscreen = 2
        }

        //Enum for colour blindness filters
        [System.Serializable]
        public enum EColourBlindnessMode
        {
            None,
            Deuteranopia,
            Protanopia,
            Tritanopia,
            Monochromacy
        }

        [SerializeField] private Vector2 displayResolution;
        [SerializeField] private EDisplayMode displayMode;
        [SerializeField] private EColourBlindnessMode colourBlindnessMode;
        [SerializeField] private LightShadows lightShadows;
        [SerializeField] private float cameraFOV;
        [SerializeField] private float cameraSensitivity;
        [SerializeField] private float volumeMaster;
        [SerializeField] private float volumeMusic;
        [SerializeField] private float volumeSFX;
        [SerializeField] private float volumeGameplay;
        [SerializeField] private float brightness;
        [SerializeField] private bool highContrastMode;
        [SerializeField] private bool inventoryPausesGame;
        [SerializeField] private bool autoAttack;
        [SerializeField] private bool displayHealthBarNumbers;
        [SerializeField] private bool autoAim;

        //Public getters and setters
        [SerializeField] public Vector2 DisplayResolution { get { return displayResolution; } set { displayResolution = value; settingsChanged = true; } }
        [SerializeField] public EDisplayMode DisplayMode { get { return displayMode; } set { displayMode = value; settingsChanged = true; } }
        [SerializeField] public EColourBlindnessMode ColourBlindnessMode { get { return colourBlindnessMode; } set { colourBlindnessMode = value; settingsChanged = true; } }
        [SerializeField] public LightShadows LightShadows { get { return lightShadows; } set { lightShadows = value; settingsChanged = true; } }
        [SerializeField] public float CameraFOV { get { return cameraFOV; } set { cameraFOV = Mathf.Clamp(value, fovMin, fovMax); settingsChanged = true; } }
        [SerializeField] public float CameraSensitivity { get { return cameraSensitivity; } set { cameraSensitivity = Mathf.Clamp(value, cameraSensitivityMin, cameraSensitivityMax); settingsChanged = true; } }
        [SerializeField] public float VolumeMaster { get { return volumeMaster; } set { volumeMaster = Mathf.Clamp(value, 0.0f, 1.0f); settingsChanged = true; } }
        [SerializeField] public float VolumeMusic { get { return volumeMusic; } set { volumeMusic = Mathf.Clamp(value, 0.0f, 1.0f); settingsChanged = true; } }
        [SerializeField] public float VolumeSFX { get { return volumeSFX; } set { volumeSFX = Mathf.Clamp(value, 0.0f, 1.0f); settingsChanged = true; } }
        [SerializeField] public float VolumeGameplay { get { return volumeGameplay; } set { volumeGameplay = Mathf.Clamp(value, 0.0f, 1.0f); settingsChanged = true; } }
        [SerializeField] public float Brightness { get { return brightness; } set { brightness = Mathf.Clamp(value, -0.9f, 2.0f); settingsChanged = true; } }
        [SerializeField] public bool HighContrastMode { get { return highContrastMode; } set { highContrastMode = value; settingsChanged = true; } }
        [SerializeField] public bool InventoryPausesGame { get { return inventoryPausesGame; } set { inventoryPausesGame = value; settingsChanged = true; } }
        [SerializeField] public bool AutoAttack { get { return autoAttack; } set { autoAttack = value; settingsChanged = true; } }
        [SerializeField] public bool DisplayHealthBarNumbers { get { return displayHealthBarNumbers; } set { displayHealthBarNumbers = value; settingsChanged = true; } }
        [SerializeField] public bool AutoAim { get { return autoAim; } set { autoAim = value; settingsChanged = true; } }

        //Returns DisplayMode as a bool compatible with Screen.SetResolution
        public bool DisplayModeBool()
        {
            switch (displayMode)
            {
                case EDisplayMode.Windowed: return false;
                case EDisplayMode.Fullscreen: return true;
                case EDisplayMode.Borderless: return true;
                default: return false;
            }
        }

        public void SetBrightness(float value)
        {
            float brightnessValue = Mathf.Clamp(value, -0.9f, 2.0f);
            Brightness = brightnessValue;
            Volume volumeProfile = GameManager.Instance.GetComponent<Volume>();
            LiftGammaGain lift;
            volumeProfile.profile.TryGet<LiftGammaGain>(out lift);
            lift.gain.Override(new Vector4(brightnessValue, brightnessValue, brightnessValue, brightnessValue));
        }

        public void SetShadowsSettings(LightShadows type)
        {
            GameObject lightObject = GameObject.Find("Directional Light");

            if (!lightObject)
                return;

            Light light = lightObject.GetComponent<Light>();

            if (!light)
                return;

            lightShadows = type;

            switch (type)
            {
                case LightShadows.None:
                    light.shadows = LightShadows.None;
                    if (GameManager.Instance)
                        GameManager.Instance.graphicsManager.ToggleShadows(false);
                    break;
                case LightShadows.Hard:
                    light.shadows = LightShadows.Hard;
                    if (GameManager.Instance)
                        GameManager.Instance.graphicsManager.ToggleShadows(true);

                    break;
                case LightShadows.Soft:
                    light.shadows = LightShadows.Soft;
                    if (GameManager.Instance)
                        GameManager.Instance.graphicsManager.ToggleShadows(true);
                    break;
            }
        }

        //Returns DisplayMode as a bool compatible with Screen.SetResolution
        public static EDisplayMode ScreenModeToDisplayMode()
        {
            if (Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen)
            {
                return EDisplayMode.Fullscreen;
            }
            else if (Screen.fullScreenMode == FullScreenMode.FullScreenWindow)
            {
                return EDisplayMode.Borderless;
            }
            else
            {
                return EDisplayMode.Windowed;
            }
        }

        //Store a public controller mapping, starting with the default
        //public ControllerMappingThing controlMap;

        //Constructor for this
        public RuntimeGameSettings(bool whyCantIHaveAParameterlessStructConstructor = false)
        {
            settingsChanged = false;
            this.displayResolution = new Vector2(Display.main.systemWidth, Display.main.systemHeight);

            this.displayMode = ScreenModeToDisplayMode();
            this.colourBlindnessMode = EColourBlindnessMode.None;
            this.lightShadows = LightShadows.Soft;
            this.cameraFOV = 60.0f;
            this.volumeMusic = 0.75f;
            this.volumeSFX = 0.85f;
            this.volumeMaster = 1.0f;
            this.volumeGameplay = 1.0f;
            this.brightness = 0.0f;
            this.highContrastMode = false;
            this.inventoryPausesGame = true;
            this.autoAttack = false;
            this.displayHealthBarNumbers = false;
            this.autoAim = false;
            this.cameraSensitivity = 1.0f;
        }

        //Another constructor with arguments
        public RuntimeGameSettings(Vector2 defaultResolution = default(Vector2),
            EDisplayMode defaultDisplayMode = EDisplayMode.Windowed,
            float defaultFOV = 60.0f,
            EColourBlindnessMode defaultColourBlindnessMode = EColourBlindnessMode.None,
            LightShadows defaultLightShadows = LightShadows.Soft,
            float defaultVolumeMusic = 0.75f,
            float defaultVolumeSFX = 0.85f,
            float defaultVolumeGameplay = 1.0f,
            float defaultVolumeMaster = 1.0f,
            float defaultBrightness = 0.0f,
            bool defaultHighContrastMode = false,
            bool defaultInventorypausesGame = true,
            bool defaultAutoAttack = false,
            bool defaultDisplayHealthBarNumbers = false,
            bool defaultAutoAim = false,
            float defaultCameraSensitivity = 1.0f)
        {
            settingsChanged = false;
            this.displayResolution = defaultResolution;
            this.displayMode = ScreenModeToDisplayMode();
            this.colourBlindnessMode = defaultColourBlindnessMode;
            this.lightShadows = defaultLightShadows;
            this.cameraFOV = defaultFOV;
            this.volumeMusic = defaultVolumeMusic;
            this.volumeMaster = defaultVolumeMaster;
            this.volumeSFX = defaultVolumeSFX;
            this.volumeGameplay = defaultVolumeGameplay;
            this.brightness = defaultBrightness;
            this.highContrastMode = defaultHighContrastMode;
            this.inventoryPausesGame = defaultInventorypausesGame;
            this.autoAttack = defaultAutoAttack;
            this.displayHealthBarNumbers = defaultDisplayHealthBarNumbers;
            this.autoAim = defaultAutoAim;
            this.cameraSensitivity = defaultCameraSensitivity;
        }
    }
}

namespace AudioEnums
{
    public struct AudioLookupData
    {
        public AudioLookupData(EAudioEntity b, EAudioAction c)
        {
            switch (b)
            {
                case EAudioEntity.UI:
                    this.audioCategory = EAudioCategory.UI;
                    break;
                case EAudioEntity.Music:
                    this.audioCategory = EAudioCategory.Music;
                    break;
                case EAudioEntity.Player:
                case EAudioEntity.Bear:
                case EAudioEntity.Rabbit:
                case EAudioEntity.Porcupine:
                case EAudioEntity.Goose:
                case EAudioEntity.None:
                default:
                    this.audioCategory = EAudioCategory.SFX;
                    break;
            }

            audioEntity = b;
            audioAction = c;
        }

        public override readonly string ToString()
        {
            return audioCategory.ToString() + " " + audioEntity.ToString() + " " + audioAction.ToString();
        }

        public EAudioCategory audioCategory;
        public EAudioEntity audioEntity;
        public EAudioAction audioAction;
    }

    public enum EAudioCategory
    {
        SFX,
        UI,
        Music
    }

    public enum EAudioEntity
    {
        None,
        Player,
        Bear,
        Rabbit,
        Porcupine,
        Goose,
        Walrus,
        Moose,
        Raccoon,
        Weapon,
        UI,
        Music,
        Disabled
    }

    public enum EAudioAction
    {
        None,

        Attack,
        Damage,
        Death,
        Parry,
        Shield,
        Dash,
        Stealth,
        Throw,
        Miss,
        Idle,

        StepGrass,
        StepLeaves,
        StepSnow,
        StepConcrete,

        Splash,

        EquipItem,
        MoveItem,
        PickupItem,
        SwapItem,

        UIEquip,
        UIMove,
        UIPickup,
        UIClick,
        UIPageflip,
        UIOpen,
        UIClose,
        UISelect,
        UIDecline,

        WeaponSlingshotPull,
        WeaponSlingshotFire,
        WeaponGunFire,

        ConsumeHealth,
        ConsumeStamina,

        ShieldStart,
        ShieldEnd,

        Taunt,
        Kamikaze,

        MUS_Test
    }
}

namespace GroupTools
{
    public enum EReportToGroupType
    {
        wasDefeated = 0,
        executedAnAttack
    }

    public struct SReportToGroup
    {
        public EReportToGroupType reportCode;
        public int reporterIndex;

        public SReportToGroup(Vector2Int report)
        {
            reportCode = (EReportToGroupType)report.x;
            reporterIndex = report.y;
        }
        public SReportToGroup(EReportToGroupType type, int index)
        {
            reportCode = type;
            reporterIndex = index;
        }
    }

}
