using UnityEngine;
using UnityEngine.Rendering;

public class Shield : MonoBehaviour
{
    private bool holdingShield = false;
    private int staminaDrainAmount = 5;
    private int staminaDrainOnHitAmount = 10;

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
        Transform foo = player.transform.GetChild(0).transform;

        Debug.DrawLine(foo.transform.position, foo.transform.position + foo.transform.forward * 100, Color.azure);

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
        animator.Play("EquipShield");
        //Transform playerModel = player.transform.GetChild(0).transform;
        //transform.position = new Vector3(player.transform.position.x + playerModel.forward.x * 0.5f, transform.position.y, player.transform.position.z + playerModel.forward.z * 0.5f);
    }
    public void Disable()
    {
        animator.Play("DequipShield");
        //Transform playerModel = player.transform.GetChild(0).transform;
        //transform.position = new Vector3(player.transform.position.x + -playerModel.forward.x * 0.5f, transform.position.y, player.transform.position.z + -playerModel.forward.z * 0.5f);
    }

    private void DrainStaminaWhileHeld()
    {
        if (!holdingShield)
            return;

        player.DrainStamina(staminaDrainAmount);
    }
}
