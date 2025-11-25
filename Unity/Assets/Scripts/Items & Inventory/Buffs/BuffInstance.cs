// File Created: 24/11/2025
// Author: Daniel Azevedo
// A script representing a buff pickup which exists in the world
//
// Ver. 0.01: 24/11/2025: Daniel Azevedo
// +Creating the class


using UnityEngine;

public class BuffInstance : HonkCore
{
    ///                 Base Class Overrides            ///
    //Automatically cast myDefinition as an ItemDefinition
    public new BuffDefinition myDefinition
    {
        get => (BuffDefinition)base.myDefinition;
        set => base.myDefinition = value;
    }

 
}
