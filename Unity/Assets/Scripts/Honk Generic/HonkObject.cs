// File Created: 10/16/2025
// Author: Michael Vogl
// A script for an object in the game world which an instance inhabits

// Ver 0.0.1: 10/16/2025: Michael Vogl
// +Base imlpementation after refactor
// +Migrated damage updating to this class

// Ver 0.0.2: 10/22/2025: Felix Turgeon
// +added null check to honkEntity EntityStats update
// Ver 0.0.3: 10/22/2025: Michael Vogl
// +Added second constructor for converting a HonkCore to a HonkEntity
using UnityEditor;
using UnityEngine;

public class HonkObject : MonoBehaviour
{
    // HonkInstance is the class for the soul/object this object is being inhabited by
    [SerializeField] public HonkEntity honkEntity { get; set; }

    public HonkObject(HonkEntity mySoul)
    {
        honkEntity = mySoul;
    }
    public HonkObject(HonkCore mySoul)
    {
        honkEntity = (HonkEntity)mySoul;
    }

    //Updates in standard deltaTime
    virtual public void Update()
    {
        honkEntity?.EntityStats().UpdateDamageData();
    }
}