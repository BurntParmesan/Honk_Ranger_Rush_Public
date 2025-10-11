using UnityEngine;

public class Shield : MonoBehaviour
{
    private bool holdingShield = false;
    private int staminaDrainAmount = 5;
    private int staminaDrainOnHitAmount = 10;


    private Rigidbody rb;
    private MeshRenderer mr;
    private PlayerScript player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        enabled = false;
    }

    void Init(PlayerScript playerScript)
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

    private void OnEnable()
    {
        if (mr == null)
            mr = GetComponent<MeshRenderer>();
        mr.enabled = true;
    }
    private void OnDisable()
    {
        mr.enabled = false;
    }

    private void DrainStaminaWhileHeld()
    {
        if (!holdingShield)
            return;

        player.DrainStamina(staminaDrainAmount);
    }
}
