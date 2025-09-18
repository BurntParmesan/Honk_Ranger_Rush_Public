using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
// File Created: 13/09/2025
// Author: Félix Turgeon
// Handles Conversions between data types for the in game UI
//
// Ver. 0.01: 18/09/2025: Félix Turgeon
// +Added additional conversions to handle empty inventory slots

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

        //Inventory converters

        var InventoryGroup = new ConverterGroup("InventoryConversions");

        // Add converters to the converter group
        InventoryGroup.AddConverter((ref InventorySlot input) =>
        {
            return (StyleColor)(input.isOccupied()? new StyleColor(Color.green) : new StyleColor(Color.red));
        });
        ConverterGroups.RegisterConverterGroup(InventoryGroup);

        //The ui toolkit for some reason doesn't have a native way to have a default value.
        //this is a workaround that defaults to a blank string if a slot is empty. - FT

        var InventorySlotNameOrDefaultValue = new ConverterGroup("InventorySlotNameOrDefaultValue");

        InventorySlotNameOrDefaultValue.AddConverter((ref InventorySlot input) =>
        {
            return (input.isOccupied() ? input.itemInstance.Definition.itemName : "");
        });

        ConverterGroups.RegisterConverterGroup(InventorySlotNameOrDefaultValue);

        var InventorySlotDescOrDefaultValue = new ConverterGroup("InventorySlotDescOrDefaultValue");

        InventorySlotDescOrDefaultValue.AddConverter((ref InventorySlot input) =>
        {
            return (input.isOccupied() ? input.itemInstance.Definition.itemDescription : "");
        });

        ConverterGroups.RegisterConverterGroup(InventorySlotDescOrDefaultValue);
    }
}
