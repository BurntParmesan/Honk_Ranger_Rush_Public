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
    private bool holdingShield = false;
    private float staminaDrainAmount = 5;
    private float staminaDrainOnHitAmount = 10;

    private Vector3 shieldOffset = new Vector3(0, 0.5f, 0.5f);
    private Vector3 shieldBackOffset = new Vector3(0, 0.5f, -0.5f);

    private Rigidbody rb;
    private MeshRenderer mr;
    private PlayerScript player;
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
    }

    public void Init(PlayerScript playerScript)
    {
        player = playerScript;
    }

    // Update is called once per frame
    void Update()
    {
        //DrainStaminaWhileHeld();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!holdingShield)
            return;

        if (other.tag == "Enemy")
        {
            //TODO Prevent enemy from hitting player
            //TODO Play shield bonk sound
        }
    }

    public void Enable()
    {
        //animator.Play("EquipShield");
        animator.SetBool("equipped", true);
        Debug.Log("ShieldEnable");
        //Transform playerModel = player.transform.GetChild(0).transform;
        //transform.position = new Vector3(player.transform.position.x + playerModel.forward.x * 0.5f, transform.position.y, player.transform.position.z + playerModel.forward.z * 0.5f);
    }
    public void Disable()
    {
        //animator.Play("DequipShield");
        animator.SetBool("equipped", false);
        Debug.Log("ShieldDisable");
        //Transform playerModel = player.transform.GetChild(0).transform;
        //transform.position = new Vector3(player.transform.position.x + -playerModel.forward.x * 0.5f, transform.position.y, player.transform.position.z + -playerModel.forward.z * 0.5f);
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
