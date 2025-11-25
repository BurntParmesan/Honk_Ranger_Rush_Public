// File Created: 24/11/2025
// Author: Daniel Azevedo
// A class that contains logic for buffs being spawned
// and added to the player
//
// Ver. 0.01: 24/11/2025: Daniel Azevedo
// +Creating the class

using StatList;
using System.Collections.Generic;
using UnityEngine;


public class BuffPickUp : MonoBehaviour
{
    public BuffDefinition myBuffDefinition;

    private BuffInstance myInstance;
    private BoxCollider boxCollider;

    private Dictionary<EStats, int> buffValue = new Dictionary<EStats, int>();
    private string buffName;
    
    //Pickup movement
    private float startingYPos = 0.0f;
    private float pickupSpeed = 3.0f;
    private float pickupVariance = 0.5f;
    
    private float rotationSpeed = 100.0f;

    private void Start()
    {
        if (myInstance == null)
            myInstance = new BuffInstance();

        boxCollider = GetComponent<BoxCollider>();

        startingYPos = transform.position.y;

        if (myBuffDefinition)
        {
            foreach (BuffInitalization buff in myBuffDefinition.buffInitalizations)
            {
                buffValue.Add(buff.statToBuff, buff.buffAmount);
            }
        }
    }

    private void FixedUpdate()
    {
        //Sin movement and rotation for the pickup
        Vector3 pos = transform.position;
        pos.y = Mathf.Sin(pickupSpeed * Time.time) * pickupVariance + startingYPos;
        transform.position = pos;

        Vector3 rot = transform.rotation.eulerAngles;
        rot.y += Time.fixedDeltaTime * rotationSpeed;
        transform.rotation = Quaternion.Euler(rot);
    }

    private void OnTriggerEnter(Collider overlaper)
    {
        if (overlaper.tag == "Player")
        {
            PlayerObject player = GameManager.Instance.GetPlayer;
            Debug.Log("player here");
            if (player != null)
            {
                StatBuffs statBuffs = new StatBuffs();
                statBuffs.buffList = buffValue;
                player.honkEntity.AddBuff(statBuffs);

                Debug.Log("Destray");
                Destroy(this);
            }
        }
    }    
}
