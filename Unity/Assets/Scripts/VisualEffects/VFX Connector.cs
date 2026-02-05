// File Created: 16/10/2025
// Author: Daniel Azevedo
// This script handles sending information to the VFX objects from the player

// Ver 0.0.1: 16/10/2025: Daniel Azevedo
// + Added connection to the playerr


using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class VFXConnector : MonoBehaviour
{
    int particleYVelocity = 5;
    int particleXZSpeed = 80;
    int particleYSpeed = 80;


    private void Start()
    {
        VisualEffect visEffect = gameObject.GetComponent<VisualEffect>();

        Vector3 vector3 = new Vector3(100, 100, 100);
        if (visEffect.HasVector3("PlayerPosition"))
        {
            visEffect.SetVector3("PlayerPosition", vector3);
        }
    }

    public void Init(PlayerObject player)
    {
        if (player != null)
        {
            VisualEffect visEffect = gameObject.GetComponent<VisualEffect>();
            if (visEffect.HasVector3("PlayerPosition"))
            {
                visEffect.SetVector3("PlayerPosition", player.transform.position);
            }
        }
    }

    public void UpdatePos(PlayerObject player)
    {
        if (player != null)
        {
            VisualEffect visEffect = gameObject.GetComponent<VisualEffect>();
            if (visEffect.HasVector3("PlayerPosition")) 
            { 
                visEffect.SetVector3("PlayerPosition", transform.InverseTransformPoint(player.transform.position)); 
            }           

            Rigidbody rb = player.gameObject.GetComponent<Rigidbody>();

            if (rb.linearVelocity.sqrMagnitude > 0)
            {
                Vector3 velocity = rb.linearVelocity *Time.fixedDeltaTime * particleXZSpeed;
                velocity.y = particleYVelocity * Time.fixedDeltaTime * particleYSpeed;
                if (visEffect.HasVector3("PlayerVelocity"))
                {
                    visEffect.SetVector3("PlayerVelocity", velocity);
                }
            }
        }
    }


}