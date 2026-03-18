// File Created: 16/03/2026
// Author: Daniel Azevedo
// This file controls the items that get spawned when breakable box gets destroyed

// Ver 0.0.1: 16/03/2026: Daniel Azevedo
// +Did the thing
using PrimordialInterfaces;
using System.Collections;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.VFX;

public class BreakableObjectSpawner : MonoBehaviour, IHealth
{
    Fracture fracture;

    const int NUMB_OF_HITS_TO_BREAK = 3;
    const float SHAKE_DURATION = 0.5f;
    const float SHAKE_AMOUNT = 0.1f;
    int currentHitCount = 0;

    List<Fracture> fractures = new List<Fracture>();

    public GameObject objectToSpawn;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (Transform boxComponent in transform)
        {
            if (boxComponent.GetComponent<Fracture>())
                fractures.Add(boxComponent.GetComponent<Fracture>());
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ReceiveAttack(DamageData newAttack)
    {
        if (newAttack.attackOrigin.weaponHolder == GameManager.Instance.PlayerInstance && currentHitCount < NUMB_OF_HITS_TO_BREAK)
        {
            currentHitCount++;
            StartCoroutine(Shake());
            if (currentHitCount == NUMB_OF_HITS_TO_BREAK)
            {
                BreakBox();
            }
        }
    }

    private void BreakBox()
    {
        foreach (Fracture fracture in fractures)
        {
            fracture.CauseFracture();
        }
        GameObject[] fragments = GameObject.FindGameObjectsWithTag("Fracture");
        foreach (GameObject fragment in fragments)
        {
            fragment.layer = 15;
            //Apply small force outward
            Vector3 explosionDir = fragment.transform.position - transform.position;
            fragment.GetComponent<Rigidbody>().AddForce(explosionDir * 2, ForceMode.Impulse);
        }
        GetComponent<BoxCollider>().enabled = false;

        if (objectToSpawn != null)
            objectToSpawn.SetActive(true);
        else
            Debug.LogWarning(" ** UWAAA no item ** ");
    }

    private IEnumerator Shake()
    {
        Vector3 OGPOS = transform.localPosition;
        float time = 0f;
        while (time < SHAKE_DURATION)
        {
            transform.localPosition = OGPOS + (Random.insideUnitSphere * SHAKE_AMOUNT);
            time += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = OGPOS;
    }

    public void SetHealth(int amount)
    {
        currentHitCount = amount;
    }

    public int GetHealth()
    {
        return currentHitCount;
    }

    public bool DisplayInteractBind()
    {
        return false;
    }
}
