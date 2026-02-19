using SavingInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
// File Created: 05/11/2025
// Author: Felix Turgeon
// A manager that stores the difficulty settings, and exposes them to other systems
//
// Ver 0.01: 06/11/2025: Felix Turgeon
// + Added OverrideValue function
// + Reworked how the manager checks if a value is overridden
//
// Ver 0.02: 25/11/2025: Felix Turgeon
// + Reworked overall structure to fit new UI design
// + Added difficulty name to OverriddenValues to keep track of what difficulty the value comes from
// + Added OverrideValueFromDifficulty, ClearOverrides, and CheckIfOverridden functions to be called by options UI
//
// Ver 0.03: 26/11/2025: Felix Turgeon
// + Created event that gets fired when difficulty settings change
// + Converted class into MonoBehavior, as it was needed for the event 
// + minor bugfixes
//
// Ver 0.04: 28/11/2025: Felix Turgeon
// -Removed Unneeded headers 
//
// Ver 0.05: 24/01/2026: Felix Turgeon
// +Implemnented ISavable Interface
//
// Ver 0.06: 16/02/2026: Felix Turgeon
// +added DifficultyDisplayTypeString

public class DifficultyManager : MonoBehaviour, ISavable
{
    public DifficultyDefinitionScriptableObject BaseDifficultyDefinition { get; private set; }
    protected DifficultyDefinition OverriddenDifficultyDefinition;
    //Category, name, source
    protected List<Tuple<string, string, string>> OverriddenValues = new();

    public UnityEvent DifficultyUpdatedEvent;

    void Start()
    {
        OverriddenValues = new List<Tuple<string, string, string>>();

        if (DifficultyUpdatedEvent == null) DifficultyUpdatedEvent = new UnityEvent();

    }

    public void SelectDifficulty(DifficultyDefinitionScriptableObject difficulty)
    {
        BaseDifficultyDefinition = difficulty;
        DifficultyUpdatedEvent.Invoke();
        //OverriddenDifficultyDefinition = new DifficultyDefinition();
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
    public Nullable<T> GetValue<T>(string CategoryName, string ValueName, bool IgnoreOverride = false) where T : struct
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
                if (CheckIfOverridden(CategoryName,ValueName,out string source))
                {
                    //Get the category
                    var Ocategory = CategoryInfo.GetValue(OverriddenDifficultyDefinition);
                    if (Ocategory != null)
                    {
                        //Search for value in category
                        Type CategoryDefinitionType = Ocategory.GetType();
                        FieldInfo ValueInfo = CategoryDefinitionType.GetField(ValueName);
                        if (ValueInfo != null)
                        {
                            T value = (T)ValueInfo.GetValue(Ocategory);
                            return value;
                        }
                    }
                }
            }
            var Bcategory = CategoryInfo.GetValue(BaseDifficultyDefinition.Difficulty);
            if (Bcategory != null)
            {
                //Search for value in category
                Type CategoryDefinitionType = Bcategory.GetType();
                FieldInfo ValueInfo = CategoryDefinitionType.GetField(ValueName);
                if (ValueInfo != null)
                {
                    T value = (T)ValueInfo.GetValue(Bcategory);
                    return value;
                }
            }
        }
        return null;
    }

    /// <summary>
    /// Searches OverriddenDifficultyDefinition for the specified field in the specified category, and attempts to set that to the provided value
    /// </summary>
    /// <typeparam name="T">The type of the value</typeparam>
    /// <param name="CategoryName">The category property name within BaseDifficultyDefinition</param>
    /// <param name="ValueName">The value property name within the category</param>
    /// <param name="value">The value to set to the ValueName</param>
    /// <param name="SourceDifficulty">The source of the overridden value</param>
    /// <returns>True if successful, false if not</returns>
    public bool OverrideValue<T>(string CategoryName, string ValueName, T value, string SourceDifficulty = "Other") where T : struct
    {
        //Search for that category within the struct
        Type DifficultyDefinitionType = typeof(DifficultyDefinition);
        FieldInfo CategoryInfo = DifficultyDefinitionType.GetField(CategoryName);
        //check if category exists
        if (CategoryInfo != null)
        {
            //Get the category
            var Ocategory = CategoryInfo.GetValue(OverriddenDifficultyDefinition);
            if (Ocategory != null)
            {
                //Search for value in category
                Type CategoryDefinitionType = Ocategory.GetType();
                FieldInfo ValueInfo = CategoryDefinitionType.GetField(ValueName);
                if (ValueInfo != null)
                {
                    //set the value
                    ValueInfo.SetValue(Ocategory, value);
                    TypedReference structRef = __makeref(OverriddenDifficultyDefinition);
                    CategoryInfo.SetValueDirect(structRef, Ocategory);
                    //clear any existing entries
                    OverriddenValues.RemoveAll(x => x.Item1 == CategoryName && x.Item2 == ValueName);

                    //add new one
                    OverriddenValues.Add(new Tuple<string, string, string>(CategoryName, ValueName, SourceDifficulty));
                    DifficultyUpdatedEvent.Invoke();
                    return true;
                }
            }
        }
        return false;
    }

    public void OverrideValueFromDifficulty(DifficultyDefinitionScriptableObject source, string CategoryName, string ValueName)
    {
        //Search for that category within the struct
        Type DifficultyDefinitionType = typeof(DifficultyDefinition);
        FieldInfo CategoryInfo = DifficultyDefinitionType.GetField(CategoryName);
        if (CategoryInfo != null)
        {
            var Bcategory = CategoryInfo.GetValue(source.Difficulty);
            if (Bcategory != null)
            {
                //Search for value in category
                Type CategoryDefinitionType = Bcategory.GetType();
                FieldInfo ValueInfo = CategoryDefinitionType.GetField(ValueName);
                if (ValueInfo != null)
                {
                    var value = ValueInfo.GetValue(Bcategory);
                    Type valType = value.GetType();
                    //we don't know what the value is, so the templated method can't be called directly
                    //this works around that limitation
                    var overrideMethod = typeof(DifficultyManager).GetMethod("OverrideValue");
                    var typedOverrideMethod = overrideMethod.MakeGenericMethod(valType);
                    typedOverrideMethod.Invoke(this, new object[] { CategoryName, ValueName, value, source.DifficultyName });

                }
            }
        }
    }

    public void ClearOverrides()
    {
        OverriddenDifficultyDefinition = new DifficultyDefinition();
        OverriddenValues.Clear();
    }

    public bool CheckIfOverridden(string optionCategoryName, string optionName, out string sourceName)
    {
        var searchResults = OverriddenValues.Where(x => x.Item1 == optionCategoryName && x.Item2 == optionName);
        if (searchResults.Any())
        {
            sourceName = searchResults.First().Item3;
            return true;
        }
        sourceName = "";
        return false;
    }

    public void SaveAllData()
    {
        SaveManager.Instance.TrySaveData("SettingsData.DifficultyData", "BaseDifficultyDefinition", BaseDifficultyDefinition);
        SaveManager.Instance.TrySaveData("SettingsData.DifficultyData", "OverriddenDifficultyDefinition", OverriddenDifficultyDefinition);
        SaveManager.Instance.TrySaveData("SettingsData.DifficultyData", "OverriddenValues", OverriddenValues);
    }

    public void LoadAllData()
    {
        //we don't want to change difficulty stuff while we're in a game
        if (GameManager.Instance.GameState == EGameState.MainMenu)
        {
            SaveManager.Instance.TryLoadData("SettingsData.DifficultyData", "BaseDifficultyDefinition", out DifficultyDefinitionScriptableObject l_BaseDifficultyDefinition);
            if (l_BaseDifficultyDefinition != null)
            {
                BaseDifficultyDefinition = l_BaseDifficultyDefinition;
            }
            SaveManager.Instance.TryLoadData("SettingsData.DifficultyData", "OverriddenDifficultyDefinition", out OverriddenDifficultyDefinition);
            SaveManager.Instance.TryLoadData("SettingsData.DifficultyData", "OverriddenValues", out OverriddenValues);
        }
    }
}
[Serializable]

public enum EDifficultyDisplayType
{
    Default,
    Frequency,
    FrequencyInversed,
    Length,
    LengthInversed,
    Quantity,
    QuantityInversed
}
[Serializable]
public struct DifficultyDisplayTypeString
{
    public EDifficultyDisplayType DisplayType;
    public string DisplayString;
}