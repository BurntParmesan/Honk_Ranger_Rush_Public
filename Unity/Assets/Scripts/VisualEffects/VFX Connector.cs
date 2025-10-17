using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX.Utility;

public class VFXConnector : MonoBehaviour
{
    VFXPropertyBinder binder;
    private void Start()
    {
        binder = GetComponent<VFXPropertyBinder>();
        List<VFXBinderBase> currentBindings = GetComponent<VFXPropertyBinder>().m_Bindings;
    }

    private void Init()
    {
        binder.AddPropertyBinder<SphereCollider>();
    }
    //InteractionSphere
}
