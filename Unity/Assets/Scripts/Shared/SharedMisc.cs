
// File Created: 16/09/2025
// Author: Michael Vogl
// A script which stores default parameters and things to be reused in custom editor extensions

// Ver 0.0.2: 16/09/2025: Michael
// +Added EditorStyles namespace, Default class and basic styles

// Ver 0.0.3: 18/09/2025: Michael
// +Renamed this script to SharedMisc.cs
// +Added InstanceTools namespace

// Ver 0.0.4: 06/10/2025: Daniel Azevedo
// +Added entity stats for player and enemies

// Ver 0.0.5: 13/10/2025: Daniel Azevedo
// +Renamed entity stats and added additional stats covered in group combat meeting
// +Added custom arguments to default constructor
// +Commented the stats so we understand what is and is not a percentage

// Ver 0.0.6: 16/09/2025: Michael
// +Refactored UpdateDamageData() function and moved it into EntityStats
// +Forced IStats implementations to include an EntityStats
// +Added DamageData to EntityStats class

// Ver 0.0.7: 17/09/2025: Michael
// +Added enum for Item Types so that it can be accessed and expanded from anywhere

// Ver 0.0.8: 17/09/2025: Michael
// +Moved setter with Mathf.Clamp for health into it's own function called by the setter

// Ver 0.0.9: 17/09/2025: Michael
// +Fixed Stack Overflow by making private variables for the getter/setter. It was recursively calling it's own getter to get it's getter

// Ver 0.0.10: 22/09/2025: Michael
// +Migrated E_WeaponRangeType from WeaponInstance to SharedMisc.cs
// +Removed the underscore in EWeaponRangeType

// Ver 0.0.11: 23/09/2025: Michael
// +Added CreateEnemyInstance function to SharedTools
// +Updated all SharedTools instance creators to require a definition

using System.Collections.Generic;
using UnityEngine;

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

namespace StatList
{
    public enum ClassColours
    {
        red, 
        green, 
        blue, 
        purple,
    }

    [System.Serializable]
    public class EntityStats
    {
        private int _attackDamage;
        private int _attackExtraDamage;
        private int _attackSpeed;
        private int _attackCriticalHitChance;
        private int _defence;
        private int _health;
        private int _healthMax;
        private int _healthExtra;
        private int _healthRegenRate;
        private int _movementSpeed;
        private int _stamina;
        private int _staminaMax;
        private int _staminaRegenRate;

        //Stats
        public int attackDamage             { get { return _attackDamage; } set { _attackDamage = value; } }                        //The player's damage multiplier in game
        public int attackExtraDamage        { get { return _attackExtraDamage; } set { _attackExtraDamage = value; } }              //The player's extra damage on top of base damage at runtime
        public int attackSpeed              { get { return _attackSpeed; } set { _attackSpeed = value; } }                          //Scalar for how fast the player's attacks happen
        public int attackCriticalHitChance  { get { return _attackCriticalHitChance; } set { _attackCriticalHitChance = value; } }  //Chance out of 100 the player will score a critical hit
        public int defence                  { get { return _defence; } set { _defence = value; } }                                  //The player's defense multiplier in game
        public int health                   { get { return _health; } set { _health = Mathf.Clamp(value, 0, 100); } }               //The player's current health in game
        public int healthMax                { get { return _healthMax; } set { _healthMax = value; } }                              //The player's maximum health at runtime
        public int healthExtra              { get { return _healthExtra; } set { _healthExtra = value; } }                          //The player's extra health on top of base health at runtime
        public int healthRegenRate          { get { return _healthRegenRate; } set { _healthRegenRate = value; } }                  //How fast the player's health regenerates in game
        public int movementSpeed            { get { return _movementSpeed; } set { _movementSpeed = value; } }                      //The player's speed multiplier in game
        public int stamina                  { get { return _stamina; } set { _stamina = value; } }                                  //The player's current stamina in game
        public int staminaMax               { get { return _staminaMax; } set { _staminaMax = value; } }                            //The player's maximum stamina at runtime
        public int staminaRegenRate         { get { return _staminaRegenRate; } set { _staminaRegenRate = value; } }                //How fast the player's stamina regernates in game

        //Other variables for entities to keep track of
        public List<DamageData> activeAttacks { get; set; } = new List<DamageData>();

        //Default constructor
        public EntityStats(
            int startAttackDamage                       = PlayerDefaultStats.baseAttackDamage, 
            int startAttackExtraDamage                  = PlayerDefaultStats.baseAttackExtraDamage, 
            int startAttackSpeed                        = PlayerDefaultStats.baseAttackSpeed, 
            int startCriticalHitChance                  = PlayerDefaultStats.baseAttackCritChance,
            int startDefence                            = PlayerDefaultStats.baseDefence, 
            int startHealth                             = PlayerDefaultStats.baseHealthMax, 
            int startHealthMax                          = PlayerDefaultStats.baseHealthMax, 
            int startHealthExtra                        = PlayerDefaultStats.baseHealthExtra, 
            int startHealthRegenRate                    = PlayerDefaultStats.baseHealthRegenRate, 
            int startMovementSpeed                      = PlayerDefaultStats.baseMovementSpeed, 
            int startStamina                            = PlayerDefaultStats.baseStaminaMax,
            int startStaminaMax                         = PlayerDefaultStats.baseStaminaMax,
            int startStaminaRegenRate                   = PlayerDefaultStats.baseStaminaRegenRate
            )
        {
            attackDamage                                = startAttackDamage;
            attackExtraDamage                           = startAttackExtraDamage;
            attackSpeed                                 = startAttackSpeed;
            attackCriticalHitChance                     = startCriticalHitChance;
            defence                                     = startDefence;
            health                                      = startHealth;
            healthMax                                   = startHealthMax;
            healthExtra                                 = startHealthExtra;
            healthRegenRate                             = startHealthRegenRate;
            movementSpeed                               = startMovementSpeed;
            stamina                                     = startStamina;
            staminaMax                                  = startStaminaMax;
            staminaRegenRate                            = startStaminaRegenRate;

            activeAttacks = new List<DamageData>();
        }

        //Updates the damage data. Called by owner on Update()
        public void UpdateDamageData()
        {
            //Don't bother if we've got no active attacks
            if (activeAttacks == null || activeAttacks.Count == 0)
                return;

            foreach (DamageData attack in activeAttacks)
            {
                if (attack.AttackIntervalTick())
                {
                    this.health = Mathf.Clamp(this.health - attack.damagePerHit, 0, this.healthMax);
                }

                if (attack.AttackDurationTick())
                {
                    activeAttacks.Remove(attack);
                }
            }
        }
    }
    public static class PlayerDefaultStats
    {
        public const int baseAttackDamage         = 100;//Scalar for the player's base damage at a baseline of 100%
        public const int baseAttackExtraDamage    = 0  ;//The player's extra damage on top of base damage as a full number
        public const int baseAttackSpeed          = 100;//Scalar for the player's attack speed at a baseline of 100%
        public const int baseAttackCritChance     = 30 ;//Chance out of 100% that the player will land a critical hit
        public const int baseDefence              = 100;//Scalar for the player's base defense at a baseline of 100%
        public const int baseHealthMax            = 100;//Scalar for the player's maximum health at a baseline of 100%
        public const int baseHealthExtra          = 0  ;//The player's extra health on top of base health as a full number
        public const int baseHealthRegenRate      = 100;//Scalar for the speed at which the player's health regenerates at a baseline of 100%
        public const int baseMovementSpeed        = 100;//Scalar for the player's movement speed at a baseline of 100%
        public const int baseStaminaMax           = 100;//The player's maximum stamina at runtime
        public const int baseStaminaRegenRate     = 100;//Scalar for the speed at which the player's stamina regenerates at a baseline of 100%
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
        Consumable
    }

    // Range Type, can add more if needed
    [System.Serializable]
    public enum EWeaponRangeType
    {
        Unknown     = 0,
        Jab         = 1,    //ie. brass knuckles, knives. direct hits. high risk high reward
        Swing       = 2,    //hatchets, swords, street signs. knockback and range is nice but not as powerful
        Ranged      = 3,    //guns, bows, rocks. ejecting anything from your inventory temporarily gives it this property.
    }
}