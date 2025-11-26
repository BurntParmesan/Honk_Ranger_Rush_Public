using UnityEngine;
// File Created: 05/11/2025
// Author: Felix Turgeon
// Stores information for defined difficulties;
//
// Ver 0.01: 25/11/2025: Felix Turgeon
// + Added Difficulty Name field
[CreateAssetMenu(fileName = "Difficulty Definition", menuName = "Game Data/Difficulty", order = 0)]
public class DifficultyDefinitionScriptableObject : ScriptableObject
{
    public string DifficultyName;
    public DifficultyDefinition Difficulty;
}