using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

// File Created: 11/10/2025
// Author: Daniel Azevedo
// A script that contains the logic for the player's shield

//Ver. 0.0.1: 11/10/2025: Daniel Azevedo
// + Created the shield and developed some basic logic for how it will work

//Ver. 0.0.2: 14/10/2025: Daniel Azevedo
// + Added test implementations to have the shield show up in front of the player
// + Added a test animation to demonstrate how the shield will move 

public class Shield : MonoBehaviour
{
    public List<GameObject> overlappingEnemies = new List<GameObject>();
    private bool holdingShield = false;
    private float staminaDrainAmount = 0.05f;
    private float staminaDrainOnHitAmount = 10;

    private BoxCollider boxCollider;
    private MeshRenderer mr;
    private PlayerObject player;
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
        animator = GetComponent<Animator>();
    }

    public void Init(PlayerObject playerScript)
    {
        player = playerScript;
    }

    // Update is called once per frame
    void Update()
    {
        if (player.Stamina <= 0)
            Disable();

        if (holdingShield)
            DrainStaminaWhileHeld();

        transform.localRotation = Quaternion.Euler(new Vector3(0, 0, 0));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!holdingShield)
            return;

        if (other.tag == "Enemy")
        {
            //TODO Prevent enemy from hitting player
            overlappingEnemies.Add(other.gameObject);
            //TODO Play shield bonk sound
        }
    }

    public void Enable()
    {
        if (player.Stamina > 0)
        {
            animator.SetBool("equipped", true);
            player.SlowPlayer(0.3f);
            holdingShield = true;
            boxCollider.enabled = true;
        }
    }
    public void Disable()
    {
        animator.SetBool("equipped", false);
        player.SlowPlayer();
        holdingShield = false;
        boxCollider.enabled = false;
        overlappingEnemies.Clear();
    }

    private void DrainStaminaWhileHeld()
    {
        if (!holdingShield)
            return;

        player.DrainStamina(staminaDrainAmount);
    }

    private void DrainStaminaOnHit()
    {
        player.DrainStamina(staminaDrainOnHitAmount);
    }

}
