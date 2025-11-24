// File Created: 24/11/2025
// Author: Daniel Azevedo
// A scriptable object to store data relating to a single buff
//
// Ver 0.0.1 24/11/2025: Daniel Azevedo
// + Creatoing the scriptable object

using StatList;
using System;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Buff", menuName = "Game Data/Item Definitions/Buff")]
public class BuffDefinition : HonkDefinition
{
    [SerializeField]
    public List<BuffInitalization> buffInitalizations = new List<BuffInitalization>();
    //Name?
    public string pickUpName;
    public int test;
}

[Serializable]
public struct BuffInitalization
{
    
}
