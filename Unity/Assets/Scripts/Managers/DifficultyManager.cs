using UnityEngine;
using System.Reflection;
using System;
// File Created: 05/11/2025
// Author: Felix Turgeon
// A manager that stores the difficulty settings, and exposes them to other systems
public class DifficultyManager 
{
    protected DifficultyDefinition BaseDifficultyDefinition;
    protected DifficultyDefinition OverriddenDifficultyDefinition;
    public void SelectDifficulty(DifficultyDefinitionScriptableObject difficulty)
    {
        BaseDifficultyDefinition = difficulty.Difficulty;
        //Testing stuff here oopsies
        BaseDifficultyDefinition.OverworldDifficultySettings.GooseWallSpeed = 1000;
        OverriddenDifficultyDefinition = new DifficultyDefinition();
        OverriddenDifficultyDefinition.OverworldDifficultySettings.GooseWallSpeed = null;
    }
    /// <summary>
    /// Searches OverriddenDifficultyDefinition and BaseDifficultyDefinition for a difficulty setting within the specified category
    /// Ex: if you want the AttackDamage value, you'd provide CombatDifficultySettings as the Category, and AttackDamage as the value, and set your type to float.
    /// See DifficultyDefinition for the category and value names.
    /// </summary>
    /// <typeparam name="T">The expected type</typeparam>
    /// <param name="CategoryName">The category property name within BaseDifficultyDefinition</param>
    /// <param name="ValueName">The value property name within the category</param>
    /// <param name="IgnoreOverride">Wether to ignore the value in OverriddenDifficultyDefinition or not </param>
    /// <returns>A value from a specified category within BaseDifficultyDefinition, if that category and value exist. Null if otherwise.</returns>
    public Nullable<T> GetValue<T>(string CategoryName,string ValueName, bool IgnoreOverride = false) where T : struct
    {
        //Search for that category within the struct
        Type DifficultyDefinitionType = typeof(DifficultyDefinition);
        FieldInfo CategoryInfo = DifficultyDefinitionType.GetField(CategoryName);
        
        //check if category exists
        if (CategoryInfo != null)
        {
            if (!IgnoreOverride)
            {
                //check the overridden settings
                //Get the category
                var Ocategory = CategoryInfo.GetValue(OverriddenDifficultyDefinition);
                if (Ocategory != null)
                {
                    //Search for value in category
                    Type CategoryDefinitionType = Ocategory.GetType();
                    FieldInfo ValueInfo = CategoryDefinitionType.GetField(ValueName);
                    if (ValueInfo != null)
                    {
                        T? value = (T?)ValueInfo.GetValue(Ocategory);
                        if (value.HasValue)
                        {
                            return value.Value;
                        }
                    }
                }
            }
            var Bcategory = CategoryInfo.GetValue(BaseDifficultyDefinition);
            if (Bcategory != null)
            {
                //Search for value in category
                Type CategoryDefinitionType = Bcategory.GetType();
                FieldInfo ValueInfo = CategoryDefinitionType.GetField(ValueName);
                if (ValueInfo != null)
                {
                    T? value = (T?) ValueInfo.GetValue(Bcategory);
                    if (value.HasValue)
                    {
                        return value.Value;
                    }
                }
            }
        }
        return null;
    }
}
