using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Rendering.DebugUI;

// File Created: 11/10/2025
// Author: Daniel Azevedo
// A script that contains the logic for the player's shield

//Ver. 0.0.1: 11/10/2025: Daniel Azevedo
// + Created the shield and developed some basic logic for how it will work

//Ver. 0.0.2: 14/10/2025: Daniel Azevedo
// + Added test implementations to have the shield show up in front of the player
// + Added a test animation to demonstrate how the shield will move 

//Ver. 0.0.3: 05/04/2026: Aimee Shields
// + Shield now follows transform of offhand when equipped and sticks to back when not


public class Shield : MonoBehaviour
{
    public List<GameObject> overlappingEnemies = new List<GameObject>();
    private bool holdingShield = false;
    private int staminaDrainAmount = 1;
    private int staminaDrainOnHitAmount = 10;

    private float staminaTimer;
    private const float staminaMaxTime = 1.0f;

    private PlayerObject player;
    private Animator animator;

    public void Init(PlayerObject playerScript)
    {
        animator = GetComponent<Animator>();
        player = playerScript;
        staminaTimer = staminaMaxTime;
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null) { Debug.LogWarning("Seriously bad maaan"); return; }

        if (player.Stamina <= 0)
            Disable();

        if (holdingShield)
        {
            staminaTimer -= Time.deltaTime;
            if (staminaTimer < 0)
            {
                staminaTimer = staminaMaxTime;
                DrainStaminaWhileHeld();
                transform.SetPositionAndRotation(player.playerOffhand.transform.position, player.transform.rotation);
            }
        }

        if (player.GetCurrentAnimation(0) == EAnimation.ShieldEquip ||
            player.GetCurrentAnimation(0) == EAnimation.ShieldImpact ||
            player.GetCurrentAnimation(0) == EAnimation.ShieldUnEquip) 
        {
            
            Vector3 offset = player.transform.forward * 0.1f;
            Vector3 shieldOrientation = player.transform.rotation.eulerAngles;
            shieldOrientation += new Vector3(0, 180, 0);
            transform.SetPositionAndRotation(player.playerOffhand.transform.position + offset, Quaternion.Euler(shieldOrientation) );
        }
        else
        {
            transform.SetPositionAndRotation(player.transform.position + new Vector3(0, 0.6f, 0), player.transform.rotation);
        }

    }

    public void Enable()
    {
        if (player.Stamina > 0)
        {
            if (animator != null)
                animator.SetBool("equipped", true);
            player.SlowPlayer(0.3f);
            holdingShield = true;
            
            staminaTimer = staminaMaxTime;
        }
    }
    public void Disable()
    {
        if (animator != null)
            animator.SetBool("equipped", false);
        player.SlowPlayer();
        holdingShield = false;
        overlappingEnemies.Clear();
    }

    private void DrainStaminaWhileHeld()
    {
        player.DrainStamina(staminaDrainAmount);
    }

    public void DrainStaminaOnHit()
    {
        player.DrainStamina(staminaDrainOnHitAmount);
    }
}
