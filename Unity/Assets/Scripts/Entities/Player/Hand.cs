// File Created: 02/10/2025
// Author: Michael Vogl
// This is just here so that I can do a GameObject.GetComponent()
//
// Ver. 0.01: 02/10/2025: Michael Vogl
// +Exists for the sake of existing

#nullable enable
using UnityEngine;

public class Hand : MonoBehaviour
{
    //for if we want this hand to only have a specific kind of weapon
    public WeaponDefinition? attack;
}
