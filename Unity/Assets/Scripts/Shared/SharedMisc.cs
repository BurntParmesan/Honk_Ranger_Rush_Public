// File Created: 16/09/2025
// Author: Michael Vogl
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
// +Removed the underscore in EWeaponRangeType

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
// +Modified player constructor in CreatePlayerInstance to take in a PlayerClassScriptableObject
// +Migrated settings struct to new namespace, HonkSettings
// +Added WhereAreWe function to HonkScenes namespace (I really love how much fun this file is—it makes me extraordinarily happy)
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

// Ver 0.0.18: 12/11/2025: Felix Turgeon
// +Added static list of supported resolutions

// Ver 0.0.19: 14/11/2025: Michael Vogl
// +Cleaned up indented code

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EditorStyles
{
    public static class editorStyles
    {
        public static GUIStyle headerOne;                                       //Style for headers
        public static GUIStyle headerTwo;                                       //Style for headers
        public static GUIStyle green;                                           //Style for green text
        public static GUIStyle greenBold;                                       //Style for bold, green text
        public static GUIStyle red;                                             //Style for red text
        public static GUIStyle redBold;                                         //Style for red, bold text
        public static GUIStyle italic;                                          //Style for italic text
        public static GUIStyle bold;                                            //Style for bold text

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

        public static WeaponInstance CreateWeaponInstance(WeaponDefinition weaponDefinition)
        {
            return new WeaponInstance(weaponDefinition);
        }

        public static PlayerInstance CreatePlayerInstance(PlayerDefinition playerDefinition, PlayerClassScriptableObject playerClass)
        {
            return new PlayerInstance(playerDefinition, playerClass);
        }

        public static EnemyInstance CreateEnemyInstance(EnemyDefinition enemyDefinition)
        {
            return new EnemyInstance(enemyDefinition);
        }
    }
}

namespace StatList
{
    [System.Serializable]
    public class PlayerClassType
    {
        public EPlayerClassType type;

        //Get the colour of this class
        public Color colour
        {
            get
            {
                switch (type)
                {
                    case EPlayerClassType.Dash:                                 return Color.red;
                    case EPlayerClassType.Shield:                               return Color.green;
                    case EPlayerClassType.Stealth:                              return Color.blue;
                    case EPlayerClassType.Parry:                                return Color.purple;
                    default: return Color.white;
                }
            }
        }

        //Get the corresponding script for this class
        public Type ClassScript
        {
            get
            {
                switch (type)
                {
                    case EPlayerClassType.Dash:                                 return typeof(DashClass);
                    case EPlayerClassType.Shield:                               return typeof(ShieldClass);
                    case EPlayerClassType.Stealth:                              return typeof(StealthClass);
                    case EPlayerClassType.Parry:                                return typeof(ParryClass);
                    default: return typeof(void);
                }
            }
        }

        public enum EPlayerClassType
        {
            Dash,
            Shield,
            Stealth,
            Parry
        }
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
        [SerializeField]
        public int attackDamage                                                 { get { return _attackDamage; } set { _attackDamage = value; } }                        //The player's damage multiplier in game
        [SerializeField]
        public int attackExtraDamage                                            { get { return _attackExtraDamage; } set { _attackExtraDamage = value; } }              //The player's extra damage on top of base damage at runtime
        [SerializeField]
        public int attackSpeed                                                  { get { return _attackSpeed; } set { _attackSpeed = value; } }                          //Scalar for how fast the player's attacks happen
        [SerializeField]
        public int attackCriticalHitChance                                      { get { return _attackCriticalHitChance; } set { _attackCriticalHitChance = value; } }  //Chance out of 100 the player will score a critical hit
        [SerializeField]
        public int defence                                                      { get { return _defence; } set { _defence = value; } }                                  //The player's defense multiplier in game
        [SerializeField]
        public int health                                                       { get { return _health; } set { _health = Mathf.Clamp(value, 0, 100); } }               //The player's current health in game
        [SerializeField]
        public int healthMax                                                    { get { return _healthMax; } set { _healthMax = value; } }                              //The player's maximum health at runtime
        [SerializeField]
        public int healthExtra                                                  { get { return _healthExtra; } set { _healthExtra = value; } }                          //The player's extra health on top of base health at runtime
        [SerializeField]
        public int healthRegenRate                                              { get { return _healthRegenRate; } set { _healthRegenRate = value; } }                  //How fast the player's health regenerates in game
        [SerializeField]
        public int movementSpeed                                                { get { return _movementSpeed; } set { _movementSpeed = value; } }                      //The player's speed multiplier in game
        [SerializeField]
        public int stamina                                                      { get { return _stamina; } set { _stamina = value; } }                                  //The player's current stamina in game
        [SerializeField]
        public int staminaMax                                                   { get { return _staminaMax; } set { _staminaMax = value; } }                            //The player's maximum stamina at runtime
        [SerializeField]
        public int staminaRegenRate                                             { get { return _staminaRegenRate; } set { _staminaRegenRate = value; } }                //How fast the player's stamina regernates in game

        //Other variables for entities to keep track of
        public List<DamageData> activeAttacks                                   { get; set; } = new List<DamageData>();

        //Default constructor
        public EntityStats(
            int startAttackDamage                                               = PlayerDefaultStats.baseAttackDamage,
            int startAttackExtraDamage                                          = PlayerDefaultStats.baseAttackExtraDamage,
            int startAttackSpeed                                                = PlayerDefaultStats.baseAttackSpeed,
            int startCriticalHitChance                                          = PlayerDefaultStats.baseAttackCritChance,
            int startDefence                                                    = PlayerDefaultStats.baseDefence,
            int startHealth                                                     = PlayerDefaultStats.baseHealthMax,
            int startHealthMax                                                  = PlayerDefaultStats.baseHealthMax,
            int startHealthExtra                                                = PlayerDefaultStats.baseHealthExtra,
            int startHealthRegenRate                                            = PlayerDefaultStats.baseHealthRegenRate,
            int startMovementSpeed                                              = PlayerDefaultStats.baseMovementSpeed,
            int startStamina                                                    = PlayerDefaultStats.baseStaminaMax,
            int startStaminaMax                                                 = PlayerDefaultStats.baseStaminaMax,
            int startStaminaRegenRate                                           = PlayerDefaultStats.baseStaminaRegenRate
            )
        {
            attackDamage                                                        = startAttackDamage;
            attackExtraDamage                                                   = startAttackExtraDamage;
            attackSpeed                                                         = startAttackSpeed;
            attackCriticalHitChance                                             = startCriticalHitChance;
            defence                                                             = startDefence;
            health                                                              = startHealth;
            healthMax                                                           = startHealthMax;
            healthExtra                                                         = startHealthExtra;
            healthRegenRate                                                     = startHealthRegenRate;
            movementSpeed                                                       = startMovementSpeed;
            stamina                                                             = startStamina;
            staminaMax                                                          = startStaminaMax;
            staminaRegenRate                                                    = startStaminaRegenRate;

            activeAttacks                                                       = new List<DamageData>();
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
                if (attack.AttackIntervalTick())
                {
                    this.health = Mathf.Clamp(this.health - attack.damagePerHit, 0, this.healthMax);
                }

                if (attack.AttackDurationTick())
                {
                    damageToRemove.Add(attack);
                }
            }
            //reworked how attacks are removed from the list, as they werent being removed beforehand -FT
            if(damageToRemove.Count > 0)
            {
                foreach(DamageData removeMe in damageToRemove)
                {
                    activeAttacks.RemoveAll(x => x.attackID == removeMe.attackID);
                }
            }
        }
    }
    public static class PlayerDefaultStats
    {
        public const int baseAttackDamage = 100;                                //Scalar for the player's base damage at a baseline of 100%
        public const int baseAttackExtraDamage = 0;                             //The player's extra damage on top of base damage as a full number
        public const int baseAttackSpeed = 100;                                 //Scalar for the player's attack speed at a baseline of 100%
        public const int baseAttackCritChance = 30;                             //Chance out of 100% that the player will land a critical hit
        public const int baseDefence = 100;                                     //Scalar for the player's base defense at a baseline of 100%
        public const int baseHealthMax = 100;                                   //Scalar for the player's maximum health at a baseline of 100%
        public const int baseHealthExtra = 0;                                   //The player's extra health on top of base health as a full number
        public const int baseHealthRegenRate = 100;                             //Scalar for the speed at which the player's health regenerates at a baseline of 100%
        public const int baseMovementSpeed = 100;                               //Scalar for the player's movement speed at a baseline of 100%
        public const int baseStaminaMax = 100;                                  //The player's maximum stamina at runtime
        public const int baseStaminaRegenRate = 100;                            //Scalar for the speed at which the player's stamina regenerates at a baseline of 100%
    }

    [System.Serializable]
    public class EnemySpawningData
    {
        public EnemyDefinition definition;
        public int maxPopulation;
        public int probability;
        public int dangerValue;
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
        Unknown = 0,
        Jab = 1,                                                                //ie. brass knuckles, knives. direct hits. high risk high reward
        Swing = 2,                                                              //hatchets, swords, street signs. knockback and range is nice but not as powerful
        Ranged = 3,                                                             //guns, bows, rocks. ejecting anything from your inventory temporarily gives it this property.
    }
}

//Namespace for our happy little scene manager tools
//Usage: "gameManager.LoadScene(HonkScenes.Menu);"...it's that easy!
namespace HonkSceneTools
{
    //Static class to reference scenes with
    public static class HonkScenes
    {
        public static HonkScene Intro => new HonkScene(HonkScene.EHonkScene.Intro);
        public static HonkScene Menu => new HonkScene(HonkScene.EHonkScene.Menu);
        public static HonkScene Game => new HonkScene(HonkScene.EHonkScene.Game);
        public static HonkScene Nowhere => new HonkScene(HonkScene.EHonkScene.Nowhere);

        public static HonkScene WhereAreWe(int buildIndex)
        {
            switch (buildIndex)
            {
                case 0:     return Intro;
                case 1:     return Menu;
                case 2:     return Game;
                default:    return Nowhere;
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
            public string Name                                              { get { return SceneManager.GetSceneByBuildIndex((int)_honkScene).ToString();   } }
            public int Index                                                { get { return (int)_honkScene;                                                 } }
            public Scene Scene                                              { get { return SceneManager.GetSceneByBuildIndex((int)_honkScene);              } }

            //An enum to store scene data as ints
            public enum EHonkScene : int
            {
                Intro   = 0,
                Menu    = 1,
                Game    = 2,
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
        [SerializeField] private float cameraFOV;
        [SerializeField] private float volumeMaster;
        [SerializeField] private float volumeMusic;
        [SerializeField] private float volumeSFX;
        [SerializeField] private float volumeGameplay;
        [SerializeField] private bool highContrastMode;

        //Public getters and setters
        [SerializeField]public Vector2 DisplayResolution                        { get { return displayResolution; } set { displayResolution = value; settingsChanged = true;                    } }
        [SerializeField]public EDisplayMode DisplayMode                         { get { return displayMode; } set { displayMode = value; settingsChanged = true;                                } }
        [SerializeField]public EColourBlindnessMode ColourBlindnessMode         { get { return colourBlindnessMode; } set { colourBlindnessMode = value; settingsChanged = true;                } }
        [SerializeField]public float CameraFOV                                  { get { return cameraFOV; } set { cameraFOV = Mathf.Clamp(value, fovMin, fovMax); settingsChanged = true;       } }
        [SerializeField]public float VolumeMaster                               { get { return volumeMaster; } set { volumeMaster = Mathf.Clamp(value, 0.0f, 1.0f); settingsChanged = true;     } }
        [SerializeField]public float VolumeMusic                                { get { return volumeMusic; } set { volumeMusic = Mathf.Clamp(value, 0.0f, 1.0f); settingsChanged = true;       } }
        [SerializeField]public float VolumeSFX                                  { get { return volumeSFX; } set { volumeSFX = Mathf.Clamp(value, 0.0f, 1.0f); settingsChanged = true;           } }
        [SerializeField]public float VolumeGameplay                             { get { return volumeGameplay; } set { volumeGameplay = Mathf.Clamp(value, 0.0f, 1.0f); settingsChanged = true; } }
        [SerializeField] public bool HighContrastMode                           { get { return highContrastMode; } set { highContrastMode = value; settingsChanged = true;                      } }

        //Returns DisplayMode as a bool compatible with Screen.SetResolution
        public bool DisplayModeBool()
        {
            switch (displayMode)
            {
                case EDisplayMode.Windowed:                                     return false;
                case EDisplayMode.Fullscreen:                                   return true;
                case EDisplayMode.Borderless:                                   return false;
                default:                                                        return false;
            }
        }

        //Store a public controller mapping, starting with the default
        //public ControllerMappingThing controlMap;

        //Constructor for this
        public RuntimeGameSettings(bool whyCantIHaveAParameterlessStructConstructor = false)
        {
            settingsChanged                                                     = false;
            this.displayResolution                                              = new Vector2(Display.main.systemWidth, Display.main.systemHeight);
            this.displayMode                                                    = EDisplayMode.Fullscreen;
            this.colourBlindnessMode                                            = EColourBlindnessMode.None;
            this.cameraFOV                                                      = 60.0f;
            this.volumeMusic                                                    = 0.75f;
            this.volumeSFX                                                      = 0.85f;
            this.volumeMaster                                                   = 1.0f;
            this.volumeGameplay                                                 = 1.0f;
            this.highContrastMode                                               = false;
        }

        //Another constructor with arguments
        public RuntimeGameSettings(Vector2 defaultResolution = default(Vector2),
            EDisplayMode defaultDisplayMode                                     = EDisplayMode.Windowed,
            float defaultFOV                                                    = 60.0f,
            EColourBlindnessMode defaultColourBlindnessMode                     = EColourBlindnessMode.None,
            float defaultVolumeMusic                                            = 0.75f,
            float defaultVolumeSFX                                              = 0.85f,
            float defaultVolumeGameplay                                         = 1.0f,
            float defaultVolumeMaster                                           = 1.0f,
            bool defaultHighContrastMode                                        = false
            )
        {
            settingsChanged                                                     = false;
            this.displayResolution                                              = defaultResolution;
            this.displayMode                                                    = defaultDisplayMode;
            this.colourBlindnessMode                                            = defaultColourBlindnessMode;
            this.cameraFOV                                                      = defaultFOV;
            this.volumeMusic                                                    = defaultVolumeMusic;
            this.volumeMaster                                                   = defaultVolumeMaster;
            this.volumeSFX                                                      = defaultVolumeSFX;
            this.volumeGameplay                                                 = defaultVolumeGameplay;
            this.highContrastMode                                               = defaultHighContrastMode;
        }
    }
}

namespace AudioEnums
{
    public enum EAudioType
    {
        PlayerHurt,
        PlayerDeath,
        PlayerDash,
        PlayerShield,
        PlayerStealth,
        PlayerParry,
        PlayerAttackMelee,
        PlayerAttackRanged,
        PlayerStepGrass,
        PlayerStepLeaves,
        PlayerStepSnow,
        PlayerStepConcrete,
        BearAttack,
        BearDamage,
        BearDeath,
        BearStepGrass,
        BearStepLeaves,
        BearStepSnow,
        BearStepConcrete,
        BunnyAttack,
        BunnyDamage,
        BunnyDeath,
        BunnyStepGrass,
        BunnyStepLeaves,
        BunnyStepSnow,
        BunnyStepConcrete,
        PorcupineAttack,
        PorcupineDamage,
        PorcupineDeath,
        PorcupineStepGrass,
        PorcupineStepLeaves,
        PorcupineStepSnow,
        PorcupineStepConcrete,
        GooseAttack,
        GooseDamage,
        GooseDeath,
        GooseStepGrass,
        GooseStepLeaves,
        GooseStepSnow,
        GooseStepConcrete,
        EquipItem,
        MoveItem,
        PickupItem,
        UIButton,


        MUS_Test
    }
}