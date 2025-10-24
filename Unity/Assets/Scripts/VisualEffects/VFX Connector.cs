using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.VFX.Utility;

public class VFXConnector : MonoBehaviour
{
    VFXPropertyBinder binder;
    private void Start()
    {
        binder = GetComponent<VFXPropertyBinder>();
        List<VFXBinderBase> currentBindings = GetComponent<VFXPropertyBinder>().m_Bindings;
        VisualEffect visEffect = gameObject.GetComponent<VisualEffect>();

        Vector3 vector3 = new Vector3(100,100, 100);
        visEffect.SetVector3("PlayerPosition", vector3);

    }

    public void Init(PlayerScript player)
    {
        if (player != null)
        {
            VisualEffect visEffect = gameObject.GetComponent<VisualEffect>();
            visEffect.SetVector3("PlayerPosition", player.transform.position);
        }
    }

    public void UpdatePos(PlayerScript player)
    {
        if (player != null)
        {
            VisualEffect visEffect = gameObject.GetComponent<VisualEffect>();
            visEffect.SetVector3("PlayerPosition", player.transform.position);

            Rigidbody rb = player.gameObject.GetComponent<Rigidbody>();

            if (rb.linearVelocity.sqrMagnitude > 0)
            visEffect.SetVector3("PlayerVelocity", rb.linearVelocity);
        }
    }

   
}