using UnityEngine;
using System;

public class HonkObject : MonoBehaviour
{
    // HonkInstance is the class for the soul/object this object is being inhabited by
    [SerializeField] public HonkEntity honkEntity { get; set; }

    //Updates in standard deltaTime
    virtual public void Update()
    {
        honkEntity.EntityStats().UpdateDamageData();
    }
}
