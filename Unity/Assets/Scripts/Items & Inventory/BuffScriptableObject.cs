// File Created: 24/11/2025
// Author: Daniel Azevedo
// A scriptable object to store data relating to a single buff
//
// Ver 0.0.1 24/11/2025: Daniel Azevedo
// + Creatoing the scriptable object

using UnityEngine;
using StatList;
[CreateAssetMenu(fileName = "Buff", menuName = "Game Data/Item Definitions/Buff")]
public class BuffScriptableObject : HonkDefinition
{
    public EStats statToChange;

}
