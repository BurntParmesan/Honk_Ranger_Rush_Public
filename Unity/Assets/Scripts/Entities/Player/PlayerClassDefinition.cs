// File Created: 10/07/2025
// Author: Daniel Azevedo
// A scriptable object to store data relating to the player's class

// Ver. 0.0.1: 10/07/2025: Daniel Azevedo
// +Initial implementation

// Ver. 0.0.2: 10/22/2025: Michael Vogl
// + Unified menuName with other scriptable objects
// + Added the changelog and header above based on Git History

// Ver. 0.0.3: 10/22/2025: Michael Vogl
// + Replaced classColour with unified classType
// + Reordered variables and added inspector headers

// Ver. 0.0.4: 10/31/2025: Felix Turgeon
// + Added classAbilitySprite - will need to be expanded once ability upgrades are added
// + Added Starting weapon

// Ver. 0.0.5: 11/06/2025: Daniel
// + Added a class object prefab for shield (but can also be used for things like stealth class "stealth" costume

// Ver. 0.0.6: 12/04/2025: Michael Vogl
// + Added baseMaterial, classMaterial and skinMaterial to PlayerClassDefinition
// + Renamed PlayerClassScriptableObject to PlayerClassDefinition

// Ver 0.0.7: 20/01/2026: Felix Turgeon
// +Added JsonConverter attrtibute

// Ver 0.0.8: 22/01/2026: Felix Turgeon
// +replaced JSON converter attribute with IdentifiableScriptableObjectJsonConverter
// +Now inherits from IdentifiableScriptableObject

// Ver 0.0.9: 10/02/2026: Daniel Azevedo
// +Removed the player class implementention, to be deleted soon if not needed

// Ver 0.0.10: 11/03/2026: Daniel Azevedo
// +Repurposed PlayerClassDefinition to have things for class upgrades

// Ver 0.0.11: 11/03/2026: Felix Turgeon
// +added call to clear icons in init

using Newtonsoft.Json;
using StatList;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static PlayerClass;

[JsonConverter(typeof(IdentifiableScriptableObjectJsonConverter))]
[CreateAssetMenu(fileName = "PlayerClass", menuName = "Game Data/Entity Definitions/Player Class")]
public class PlayerClassDefinition : IdentifiableScriptableObject
{
    [Serializable]
    public struct RarityInfo
    {
        public EClassLevel level;
        public EAbilities abilityType;
        public string levelText;
        public Sprite sprite;
    }
    public List<RarityInfo> rarityInfos;

    public Dictionary<EClassLevel, RarityInfo> dashIcons = new Dictionary<EClassLevel, RarityInfo>();
    public Dictionary<EClassLevel, RarityInfo> shieldIcons = new Dictionary<EClassLevel, RarityInfo>();
    
    public void Init()
    {
        dashIcons.Clear();
        shieldIcons.Clear();
        foreach (RarityInfo info in rarityInfos)
        {
            if (info.abilityType == EAbilities.Dash)
                dashIcons.Add(info.level, info);
            else
                shieldIcons.Add(info.level, info);
        }
    }

    public RarityInfo GetRarityInfo(EClassLevel level, EAbilities type)
    {
        if (type == EAbilities.Dash)
            return dashIcons[level];
        else
            return shieldIcons[level];
    }
}