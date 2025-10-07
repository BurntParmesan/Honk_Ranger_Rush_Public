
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

using JetBrains.Annotations;
using UnityEngine;
using static UnityEditorInternal.ReorderableList;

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

        public static PlayerInstance CreatePlayerInstance()
        {
            return new PlayerInstance();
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

    public class EntityStats
    {
        //Stats
        public int health;
        public int attack;
        public int stamina;
        public int healthRegenRate;
        public int staminaRegenRate;
        public int attackSpeed;
        public int criticalHitChance;
        public int movementSpeed;
        public int defence;

        //Stat initialization
        public EntityStats()
        {
            health = PlayerDefaultStats.defaultHP;
            attack = PlayerDefaultStats.defaultAttack;
            stamina = PlayerDefaultStats.defaultStamina;
            healthRegenRate = PlayerDefaultStats.defaultHealthRegenRate;
            staminaRegenRate = PlayerDefaultStats.defaultStaminaRegenRate;
            attackSpeed = PlayerDefaultStats.defaultAttackSpeed;
            criticalHitChance = PlayerDefaultStats.defaultCriticalHitChance;
            movementSpeed = PlayerDefaultStats.defaultMovementSpeed;
            defence = PlayerDefaultStats.defaultDefence;
        }
    }

    public static class PlayerDefaultStats
    {
        public const int defaultHP = 10;
        public const int defaultAttack = 10;
        public const int defaultStamina = 10;
        public const int defaultHealthRegenRate = 5;
        public const int defaultStaminaRegenRate = 10;
        public const int defaultAttackSpeed = 10;
        public const int defaultCriticalHitChance = 10;
        public const int defaultMovementSpeed = 10;
        public const int defaultDefence = 10;
    }
}




