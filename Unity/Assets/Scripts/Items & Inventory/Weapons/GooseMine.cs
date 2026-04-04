// File created: 18/03/2026:
// Author: Thomas Rozon
// I am a landmine
//
// Ver 0.01: 18/03/2026: Thomas Rozon
// + Creation of script
//
// Ver 0.02: 19/03/2026: Thomas Rozon
// + Initialized weapon and created logic for explosion
//
// Ver 0.03: 03/04/2026: Thomas Rozon
// + Added hand logic and fixed weapon holder stuff

using InstanceTools;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GooseMine : MonoBehaviour
{
    [SerializeField] List<Material> mats;
    [SerializeField] float duration;
    [SerializeField] float blastRadius;
    [SerializeField] Hand hand;
    InventorySlot inventorySlot;
    float timer = 0.0f;
    bool isPrimed = false;
    MeshRenderer meshRenderer;
    public EnemyObject holder;
    List<Material> currentMats;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(duration < 2)
        {
            duration = 2;
        }

        meshRenderer = GetComponent<MeshRenderer>();
        currentMats = meshRenderer.materials.ToList();
        meshRenderer.materials[1] = mats[0];

        WeaponObject wo = GetComponent<WeaponObject>();
        
        wo.honkEntity.weaponHolder = holder.honkEntity;        
        wo.honkEntity.RegenerateDamageData();

        hand.honkEntity = holder.honkEntity;
        wo.honkEntity.myHand = hand;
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
                    currentMats[1] = mats[2];                    
                    meshRenderer.SetMaterials(currentMats);

                    isPrimed = false;
                    StartCoroutine(Explode(1.0f));
                    break;
                }
            }

            if (timer > duration)
            {
                currentMats[1] = mats[2];
                meshRenderer.SetMaterials(currentMats);
                isPrimed = false;
                StartCoroutine(Explode(1.0f));
            }
        }

        else if ( timer > 1.0f && timer < 1.5f)
        {
            isPrimed = true;
            currentMats[1] = mats[1];
            meshRenderer.SetMaterials(currentMats);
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
            if (hitCollider.CompareTag("Player") && hitCollider.GetComponent<PlayerObject>())
            {
                hitCollider.GetComponent<PlayerObject>().honkEntity.ReceiveAttack(GetComponent<WeaponObject>().honkEntity.DamageData);                
            }
        }

        GetComponent<MeshRenderer>().enabled = false;

        for (int i = 0; i < 1; i++)
        {
            yield return new WaitForSeconds(0.5f);
        }

        Destroy(gameObject);

        yield return null;
    }
}
