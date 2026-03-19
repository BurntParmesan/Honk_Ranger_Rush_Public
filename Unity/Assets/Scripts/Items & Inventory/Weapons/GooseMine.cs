using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.Behavior;
using System.Security.Principal;

public class GooseMine : MonoBehaviour
{
    [SerializeField] List<Material> mats;
    [SerializeField] float duration;
    [SerializeField] float blastRadius;
    float timer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = duration;
    }

    // Update is called once per frame
    void Update()
    {
        if(timer < duration / 3.0f * 2.0f)
        {

        }

        else if (timer < duration / 3.0f)
        {

        }

        else if(timer <= 0.0f)
        {           
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, blastRadius);
            foreach (var hitCollider in hitColliders)
            {
                if (hitCollider.CompareTag("Player"))
                {
                    hitCollider.GetComponent<PlayerObject>().honkEntity.ReceiveAttack( GetComponent<WeaponObject>().honkEntity.DamageData);
                }
            }
            Destroy(gameObject);
        }

        timer -= Time.deltaTime;
    }
}
