using UnityEngine;
// File Created: 05/11/2025
// Author: Felix Turgeon
// Stores information for defined difficulties;
[CreateAssetMenu(fileName = "Difficulty Definition", menuName = "Game Data/Difficulty", order = 0)]
public class DifficultyDefinitionScriptableObject : ScriptableObject
{
    public DifficultyDefinition Difficulty;
}