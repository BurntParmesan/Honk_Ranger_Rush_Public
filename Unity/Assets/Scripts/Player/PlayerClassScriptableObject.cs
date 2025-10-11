using StatList;
using UnityEngine;



[CreateAssetMenu(fileName = "PlayerClass", menuName = "Scriptable Objects/PlayerClass")]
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

    //Class Specific Things
    public GameObject shieldPrefab;
}
