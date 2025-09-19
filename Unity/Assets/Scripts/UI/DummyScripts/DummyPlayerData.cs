using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
// File Created: 13/09/2025
// Author: Félix Turgeon
// A few temporary classes to create and test data binding to the ui. Serves no real function and should be removed when possible.
//
// Ver. 0.01: 14/09/2025: Félix Turgeon
// +Added DummyPlayerData, and DummyItem.


public class DummyPlayerData : MonoBehaviour
{
    public List<DummyAbility> Abilities;
    public List<DummyItem> Items;

}
[CreateAssetMenu(fileName = "DummyAbility", menuName = "UIDummies/DummyAbility", order = 2)]
public class DummyAbility : ScriptableObject
{

    public string keybind;

    public Texture2D UIIcon;

    public float cooldown;

    public bool ready;  
    
}
[CreateAssetMenu(fileName = "DummyItem", menuName = "UIDummies/DummyItem", order = 2)]
public class DummyItem : ScriptableObject
{
    public string ItemName;
    public string ItemDescription;
    public Texture2D UIIcon;

}