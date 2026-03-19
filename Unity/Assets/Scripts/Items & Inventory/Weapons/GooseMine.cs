// File created: 18/03/2026:
// Author: Thomas Rozon
// I am a landmine
//
// Ver 0.01: 18/03/2026: Thomas Rozon
// + Creation of script
//
// Ver 0.01: 19/03/2026: Thomas Rozon
// + Initialized weapon and created logic for explosion

using InstanceTools;
using System.Collections;
using System.Collections.Generic;
using System.Security.Principal;
using Unity.Behavior;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR;

public class GooseMine : MonoBehaviour
{
    [SerializeField] List<Material> mats;
    [SerializeField] float duration;
    [SerializeField] float blastRadius;
    InventorySlot inventorySlot;
    [SerializeField]
    GameObject hand;
    float timer = 0.0f;
    bool isPrimed = false;
    public DamageData damageData;
    MeshRenderer meshRenderer;
    public EnemyInstance myHolder;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(duration < 2)
        {
            duration = 2;
        }

        hand.GetComponent<Hand>().honkEntity = myHolder;

        inventorySlot = new InventorySlot(1);

        Hand wHand = hand.GetComponent<Hand>();
        WeaponDefinition wDef = wHand.attack;
        WeaponInstance wInstance = SharedTools.CreateWeaponInstance(wDef);
        inventorySlot.StoreItem(wInstance);
        inventorySlot.EquipItem(hand.GetComponent<Hand>());
        (inventorySlot.StoredItem() as WeaponInstance).myHand = hand.GetComponent<Hand>();
        (inventorySlot.StoredItem() as WeaponInstance).DamageData.attackOrigin = (inventorySlot.StoredItem() as WeaponInstance);

        damageData = (inventorySlot.StoredItem() as WeaponInstance).DamageData;

        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.material = mats[0];
    }

    // Update is called once per frame
    void Update()
    {

        if (isPrimed && timer > 1.5f)
        {           
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, blastRadius);
            foreach (var hitCollider in hitColliders)
            {
                if (hitCollider.CompareTag("Player"))
                {
                    meshRenderer.material = mats[2];
                    isPrimed = false;
                    StartCoroutine(Explode(1.0f));
                }
            }

            if (timer > duration)
            {
                meshRenderer.material = mats[2];
                isPrimed = false;
                StartCoroutine(Explode(1.0f));
            }
        }

        else if ( timer > 1.0f && timer < 1.5f)
        {
            isPrimed = true;
            meshRenderer.material = mats[1];
        }


        timer += Time.deltaTime;
    }

    IEnumerator Explode(float t)
    {
        for (int i = 0; i < 1; i++)
        {
            yield return new WaitForSeconds(t);
        }

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, blastRadius);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Player"))
            {
                hitCollider.GetComponent<PlayerObject>().honkEntity.ReceiveAttack(damageData/*GetComponent<WeaponObject>().honkEntity.DamageData*/);                
            }
        }
        
        Destroy(gameObject);

        yield return null;
    }
}
