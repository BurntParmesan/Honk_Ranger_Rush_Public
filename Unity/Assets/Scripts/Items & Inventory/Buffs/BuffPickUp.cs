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

    private void Start()
    {
        if (myInstance == null)
            myInstance = new BuffInstance();

        boxCollider = GetComponent<BoxCollider>();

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
        Vector3 pos = transform.position;
        pos.y = Mathf.Sin(5 * Time.fixedDeltaTime);
        transform.position = pos;

        Vector3 rot = transform.rotation.eulerAngles;
        rot.y += Time.fixedDeltaTime * 100;
        transform.rotation = Quaternion.Euler(rot);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            PlayerObject player = GameManager.Instance.GetPlayer;

            if (player != null)
            {
                StatBuffs statBuffs = new StatBuffs();
                statBuffs.buffList = buffValue;
                player.honkEntity.AddBuff(statBuffs);
            }
        }
    }
}
