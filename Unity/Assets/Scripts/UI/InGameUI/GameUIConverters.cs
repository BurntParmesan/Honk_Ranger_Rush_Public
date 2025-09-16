using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
// File Created: 13/09/2025
// Author: Félix Turgeon
// Handles Conversions between data types for the in game UI
public class GameUIConverters
{
    [InitializeOnLoadMethod]
    public static void InitConverters()
    {
        // Create a converter group
        var AbilityGroup = new ConverterGroup("IsAbilityReady");

        // Add converters to the converter group
        AbilityGroup.AddConverter((ref bool input) =>
        {
            return (StyleColor)(input ? new StyleColor(Color.green) : new StyleColor(Color.red));
        } );

        ConverterGroups.RegisterConverterGroup(AbilityGroup);
    }
}
