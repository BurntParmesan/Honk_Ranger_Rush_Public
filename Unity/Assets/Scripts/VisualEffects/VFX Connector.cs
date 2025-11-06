// File Created: 16/10/2025
// Author: Daniel Azevedo
// This script handles sending information to the VFX objects from the player

// Ver 0.0.1: 16/10/2025: Daniel Azevedo
// + Added connection to the playerr


using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.VFX.Utility;

public class VFXConnector : MonoBehaviour
{
    private void Start()
    {
        VisualEffect visEffect = gameObject.GetComponent<VisualEffect>();

        Vector3 vector3 = new Vector3(100,100,100);
        visEffect.SetVector3("PlayerPosition", vector3);

    }

    public void Init(PlayerObject player)
    {
        if (player != null)
        {
            VisualEffect visEffect = gameObject.GetComponent<VisualEffect>();
            visEffect.SetVector3("PlayerPosition", player.transform.position);
        }
    }

    public void UpdatePos(PlayerObject player)
    {
        if (player != null)
        {
            VisualEffect visEffect = gameObject.GetComponent<VisualEffect>();
            visEffect.SetVector3("PlayerPosition", transform.InverseTransformPoint(player.transform.position));

            Rigidbody rb = player.gameObject.GetComponent<Rigidbody>();

            //TODO: move lineral velocity with the rotation of the leaf object

            if (rb.linearVelocity.sqrMagnitude > 0)
            visEffect.SetVector3("PlayerVelocity", rb.linearVelocity);
        }
    }

   
}