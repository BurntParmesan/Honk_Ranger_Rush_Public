// File Created: 10/07/2025
// Author: Daniel Azevedo
// A scriptable object to store data relating to the player's class

// Ver. 0.0.1: 10/07/2025: Daniel Azevedo
// +Initial implementation

// Ver. 0.0.2: 10/22/2025: Michael Vogl
// + Unified menuName with other scriptable objects
// + Added the changelog and header above based on Git History

using StatList;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerClass", menuName = "Game Data/Player Data/Class")]
public class PlayerClassScriptableObject : ScriptableObject
{
    public int healthBoost;
    public int attackBoost;
    public int staminaBoost;
    public int healthRegenRateBoost;
    public int staminaRegenRateBoost;
    public int attackSpeedBoost;
    public int criticalHitChance;
    public int movementSpeedBoost;
    public int defenceBoost;

    public string className;
    public ClassColours classColour;
}
