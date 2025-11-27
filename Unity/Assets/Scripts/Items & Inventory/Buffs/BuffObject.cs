// File Created: 24/11/2025
// Author: Daniel Azevedo
// A class that contains logic for buffs being spawned
// and added to the player
//
// Ver. 0.01: 24/11/2025: Daniel Azevedo
// +Creating the class

using InstanceTools;
using System.Collections.Generic;
using UnityEngine;


public class BuffObject : ItemObject
{
    //Pickup movement
    private float startingYPos = 0.0f;
    private float pickupSpeed = 3.0f;
    private float pickupVariance = 0.5f;
    private float yIncrease = 1.5f;
    private float rotationSpeed = 100.0f;

    //TEMP
    public BuffDefinition TEMP_BUFF_OBJECT;

    //Override base class stuff
    public new BuffInstance honkEntity
    {
        get => (BuffInstance)base.honkEntity;
        set => base.honkEntity = value;
    }

    public override void Start()
    {
        _InitDefinition = TEMP_BUFF_OBJECT;
        startingYPos = transform.position.y + yIncrease;
        this.Init(SharedTools.CreateBuffInstance((BuffDefinition)_InitDefinition));
    }

    public void Init(BuffInstance myBuffInstance)
    {
        base.Init(myBuffInstance);
    }

    public override void Update()
    {
        base.Update();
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
            PlayerInstance player = GameManager.Instance.PlayerInstance;
            if (player != null)
            {
                honkEntity.OnBuffPickUp(player);
                Destroy(this.gameObject);
            }
        }
    }    
}
