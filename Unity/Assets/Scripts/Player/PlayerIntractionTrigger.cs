// File Created: 12/09/2025
// Author: Michael Vogl
// A MonoBehaviour attached to a child-object of the player which tells it when
// an object can be interacted with. This way, we can adjust the range at which
// the player can interact with things in front or around them. 
//
// Ver. 0.01: 12/09/2025: Michael Vogl
// +Features present in the initial version are listed here.

using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerInteractionTrigger : MonoBehaviour
{
    private PlayerController myPlayer;
    private WorldItem activeObject;

    public WorldItem ActiveObject { get { return activeObject; } }

    //Initialize the trigger by finding the player
    public void Awake()
    {
        myPlayer = transform.parent.GetComponent<PlayerController>();
    }

    //If the object enters the trigger, set it as the active object
    public void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<WorldItem>())
        { 
            activeObject = other.GetComponent<WorldItem>();
            UpdateActiveObject();
        }
    }

    //If the object is no longer within the trigger, set the active object to null
    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject == activeObject.gameObject)
        {
            activeObject = null;
            UpdateActiveObject();
        }
    }

    //Returns whether or not there is an item present
    public bool ItemPresent()
    {
        return activeObject != null;
    }

    //Tells the player there has been a change in active item to trigger a UI refresh
    public void UpdateActiveObject()
    {
        myPlayer.RefreshItemInteraction();
    }
}