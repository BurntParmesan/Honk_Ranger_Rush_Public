using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UIElements;
// File Created: 10/03/2026
// Author: Samuel Hogan
// Controls the activation and parameters of the hitbox visual component when attacking

public class HitboxEffectController : MonoBehaviour
{

    [SerializeField] private GameObject effectObject;

    float timeAlive = 0.0f;
    float lifeTime = 0.0f;
    //public float EffectLength = 1.0f;
    bool active = false;

    //GameObject parent;

    Vector3 heldPosition;
    Quaternion heldRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //parent = GetComponentInParent<HonkObject>().gameObject;

        Deactivate();

        //if(parent != null )
        //{
        //    Debug.LogError("Parent does not contain a Honk Object");
        //}

    }

    public void TriggerEffect(WeaponDefinition parameters, Vector3 attackPoint)
    {
        lifeTime = parameters.attackDuration;

        Activate();

        effectObject.transform.localScale = parameters.weaponRange;

        heldPosition = attackPoint;
        heldRotation = transform.rotation;

    }
    // Update is called once per frame
    void Update()
    {
        if (active)
        {

            timeAlive += Time.deltaTime;

            if(timeAlive > lifeTime)
            {
                Deactivate();
            }
            else
            {
                effectObject.transform.position = heldPosition;
                effectObject.transform.rotation = heldRotation;
            }
        }
    }
    void Activate()
    {
        active = true;

        effectObject.SetActive(true);

        timeAlive = 0.0f;

        if (lifeTime == 0.0f)
        {
            lifeTime = 0.5f;
        }

    }

    void Deactivate()
    {
        active = false;
        effectObject.SetActive(false);

    }

}
