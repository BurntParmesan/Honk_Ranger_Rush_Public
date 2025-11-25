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
    [SerializeField]
    public BuffDefinition myBuffDefinition;

    private BuffInstance myInstance;
    private Rigidbody rb;
    private BoxCollider boxCollider;

    Dictionary<EStats, int> buffValue = new Dictionary<EStats, int>();

    private void Start()
    {
        if (myInstance == null)
            myInstance = new BuffInstance();

        if (myBuffDefinition)
        {

        }


    }

    private void OnCollisionEnter(Collision collision)
    {
        
    }
}
