using System.ComponentModel;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
// File Created: 13/09/2025
// Author: F�lix Turgeon
// Handles Conversions between data types for the in game UI
//
// Ver. 0.01: 18/09/2025: F�lix Turgeon
// +Added additional conversions to handle empty inventory slots
//
// Ver. 0.02: 22/09/2025: F�lix Turgeon
// +Added conversion for health bar, needs support for maximum health
// -Disabled most converters as they're no longer compatible
//
// Ver. 0.03: 26/10/2025: Michael Vogl
// +Replaced GetHealth and GetMaxHealth with entityStats.whatever
//
// Ver. 0.04: 07/11/2025: Felix Turgeon
// +Added build specific attribute for coverters
//
// Ver. 0.05: 28/11/2025: Felix Turgeon
// +Added converters for text in status bar
//
// Ver. 0.06: 27/01/2026: Felix Turgeon
// +Added converter for bool to displaystyle
//
// Ver. 0.07: 15/02/2026: Felix Turgeon
// +Added converter forxp to percentage
public class GameUIConverters
{
#if UNITY_EDITOR
    [InitializeOnLoadMethod]
#else
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#endif
    public static void InitConverters()
    {

        //Health converters
        // Create a converter group
        var HealthGroup = new ConverterGroup("ConvertToHealthPCT");

        // Add converters to the converter group
        HealthGroup.AddConverter((ref PlayerInstance input) =>
        {
            return (StyleLength)(Length.Percent(((float)input.entityStats.health / (float)input.entityStats.healthMax)*100.0f));
        });

        ConverterGroups.RegisterConverterGroup(HealthGroup);

        var StaminaGroup = new ConverterGroup("ConvertToStaminaPCT");

        // Add converters to the converter group
        StaminaGroup.AddConverter((ref PlayerInstance input) =>
        {
            return (StyleLength)(Length.Percent(((float)input.entityStats.stamina / (float)input.entityStats.staminaMax) * 100.0f));
        });

        ConverterGroups.RegisterConverterGroup(StaminaGroup);

        var xpGroup = new ConverterGroup("ConvertToxpPCT");

        // Add converters to the converter group
        xpGroup.AddConverter((ref PlayerInstance input) =>
        {
            return (StyleLength)(Length.Percent(((float)input.entityStats.experiencePoints / (float)input.entityStats.experiencePointsMax) * 100.0f));
        });

        ConverterGroups.RegisterConverterGroup(xpGroup);

        var ConvertHealthToStringGroup = new ConverterGroup("ConvertHealthToString");

        // Add converters to the converter group
        ConvertHealthToStringGroup.AddConverter((ref PlayerInstance input) =>
        {
            return $"{input.entityStats.health}/{input.entityStats.healthMax}";
        });

        ConverterGroups.RegisterConverterGroup(ConvertHealthToStringGroup);

        var ConvertStaminaToStringGroup = new ConverterGroup("ConvertStaminaToString");

        // Add converters to the converter group
        ConvertStaminaToStringGroup.AddConverter((ref PlayerInstance input) =>
        {
            return $"{input.entityStats.stamina}/{input.entityStats.staminaMax}";
        });

        ConverterGroups.RegisterConverterGroup(ConvertStaminaToStringGroup);

        var LoadingScreenAsyncOperationGroup = new ConverterGroup("ConvertAsyncOperationProgressToPCT");

        // Add converters to the converter group
        LoadingScreenAsyncOperationGroup.AddConverter((ref UnityEngine.AsyncOperation input) =>
        {
            return (StyleLength)Length.Percent(input.progress * 100.0f);
        });

        ConverterGroups.RegisterConverterGroup(LoadingScreenAsyncOperationGroup);
        // Create a converter group
        //var AbilityGroup = new ConverterGroup("IsAbilityReady");

        //// Add converters to the converter group
        //AbilityGroup.AddConverter((ref bool input) =>
        //{
        //    return (StyleColor)(input ? new StyleColor(Color.green) : new StyleColor(Color.red));
        //} );

        //ConverterGroups.RegisterConverterGroup(AbilityGroup);

        //Inventory converters

        //var InventoryGroup = new ConverterGroup("InventoryConversions");

        // Add converters to the converter group
        //InventoryGroup.AddConverter((ref InventorySlot input) =>
        //{
        //    return (StyleColor)(input.isOccupied()? new StyleColor(Color.green) : new StyleColor(Color.red));
        //});
        //ConverterGroups.RegisterConverterGroup(InventoryGroup);

        //The ui toolkit for some reason doesn't have a native way to have a default value.
        //this is a workaround that defaults to a blank string if a slot is empty. - FT

        var InventorySlotNameOrDefaultValue = new ConverterGroup("InventorySlotNameOrDefaultValue");

        InventorySlotNameOrDefaultValue.AddConverter((ref InventorySlot input) =>
        {
            return (input.isOccupied() ? input.StoredItem().myDefinition.entityName : "");
        });

        ConverterGroups.RegisterConverterGroup(InventorySlotNameOrDefaultValue);

        var InventorySlotDescOrDefaultValue = new ConverterGroup("InventorySlotDescOrDefaultValue");

        InventorySlotDescOrDefaultValue.AddConverter((ref InventorySlot input) =>
        {
            return (input.isOccupied() ? input.StoredItem().myDefinition.itemDescription : "");
        });

        ConverterGroups.RegisterConverterGroup(InventorySlotDescOrDefaultValue);

        var BoolToDisplayConverter = new ConverterGroup("BoolToDisplayConverter");

        BoolToDisplayConverter.AddConverter((ref bool input) =>
        {
            return (StyleEnum<DisplayStyle>)(input ? DisplayStyle.Flex : DisplayStyle.None);
        });

        ConverterGroups.RegisterConverterGroup(BoolToDisplayConverter);

        // Task Background image change on complete

        //var TaskBackgroundOnCompleteConverter = new ConverterGroup("TaskBackgroundOnCompleteConverter");

        //TaskBackgroundOnCompleteConverter.AddConverter((ref bool isComplete) =>
        //{
        //    return (StyleBackground)
        //    (isComplete ? 
        //    new StyleBackground(AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Textures/UI/Shared/texture_UI_shared_checkedPullTab.png")) : 
        //    new StyleBackground(AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Textures/UI/Shared/texture_UI_shared_pullTab.png")) );
        //});

        //ConverterGroups.RegisterConverterGroup(TaskBackgroundOnCompleteConverter);
    }
}
