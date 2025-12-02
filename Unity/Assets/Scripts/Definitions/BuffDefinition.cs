// File Created: 24/11/2025
// Author: Daniel Azevedo
// A scriptable object to store data relating to a single buff
//
// Ver 0.0.1 24/11/2025: Daniel Azevedo
// + Creatoing the scriptable object

using ItemsGeneric;
using StatList;
using System;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Buff", menuName = "Game Data/Item Definitions/Buff")]
public class BuffDefinition : ItemDefinition
{
    //Base class override
    public override EItemType itemType => EItemType.Buff;

    [SerializeField]
    public List<BuffInitalization> buffInitalizations = new List<BuffInitalization>();
}

[Serializable]
public struct BuffInitalization
{
    public EStats statToBuff;
    public int buffAmount;
}
