// File Created: 12/09/2025
// Author: Michael Vogl
// A MonoBehaviour attached to a child-object of the player which tells it when
// an object can be interacted with. This way, we can adjust the range at which
// the player can interact with things in front or around them. 
//
// Ver. 0.01: 12/09/2025: Michael Vogl
// +Wrote basic item interaction detection using OnTrigger stuff
//
// Ver. 0.02: 15/09/2025: Michael Vogl
// +PlayerInteractionTrigger now gives the player a reference to itself
// +Materials are now switched for debugging when an object is present
//
// Ver. 0.03: 06/10/2025: Filipe Botelho
// +exitObject and ExitPresent() used to interact with the exit level object
//
// Ver. 0.04: 17/10/2025: Michael Vogl 
// +Changed PlayerScript to playerObject
//
// Ver. 0.05: 24/10/2025: Michael Vogl
// +Changed WorldItem to ItemObject
//
// Ver. 0.06: 13/13/2026: Filipe Botelho
// +shrineObject and ShrinePresent() used to interact with the shrine level object
//
// Ver. 0.06: 13/19/2026: Filipe Botelho
// +switched all interactions to us IInteractable
//
// Ver 0.07: 23/03/2026: Felix Turgeon
// + Updated to keep track of all items in radius, and keep closest as active
//
// Ver 0.08: 27/03/2026: Thomas Rozon
// + Added check to ignore items with the Enemy tag

using PrimordialInterfaces;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteractionTrigger : MonoBehaviour
{
    [HideInInspector] public PlayerObject myPlayer;

    [HideInInspector] ItemObject activeItemObject;
    [HideInInspector] IInteractable interactableObject;

    [Header("Debug Materials")]
    [SerializeField] Material objectDetectedMaterial;
    [SerializeField] Material objectAbsentMaterial;

    public ItemObject ActiveItemObject { get { return activeItemObject; } }
    public IInteractable ActiveInteractableObject { get { return interactableObject; } }

    protected List<GameObject> AllObjectsInRadius = new();

    private void Start()
    {
        StartCoroutine(CheckClosestObjectRoutine());
    }

    //If the object enters the trigger, set it as the active object
    public void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<ItemObject>() != null || other.TryGetComponent<IInteractable>(out IInteractable interactable))
        {
            if (!other.CompareTag("Enemy"))
            {
                AllObjectsInRadius.Add(other.gameObject);
                UpdateActiveObject();
            }
        }
    }

    //If the object is no longer within the trigger, set the active object to null
    public void OnTriggerExit(Collider other)
    {

        if (other.GetComponent<ItemObject>() != null || other.TryGetComponent<IInteractable>(out IInteractable interactable))
        {
            if (!other.CompareTag("Enemy"))
            {
                AllObjectsInRadius.Remove(other.gameObject);
                UpdateActiveObject();
            }
        }
    }

    //Returns whether or not there is an item present
    public bool ItemPresent()
    {
        try
        {
            return activeItemObject != null;
        }
        catch
        { 
            return false; 
        }
    }
    //Returns whether or not there is an exit object present
    public bool InteractablePresent()
    {
        try
        {
            return interactableObject != null;
        }
        catch
        {
            return false;
        }
    }
    //Tells the player there has been a change in active item to trigger a UI refresh
    public void UpdateActiveObject()
    {
        GameObject closest = null;
        float minDist = 1000.0f;
        foreach (GameObject obj in AllObjectsInRadius)
        {
            if (obj != null)
            {
                if(closest == null)
                {
                    closest = obj;
                    minDist = Vector3.Distance(transform.position, closest.transform.position);
                }
                else
                {
                    var objDist = Vector3.Distance(transform.position, obj.transform.position);
                    if(objDist < minDist)
                    {
                        closest = obj;
                        minDist = Vector3.Distance(transform.position, closest.transform.position);
                    }
                }
            }
        }

        if (closest != null)
        {
            activeItemObject = closest.GetComponent<ItemObject>();
            interactableObject = closest.GetComponent<IInteractable>();
        }
        else
        {
            activeItemObject = null;
            interactableObject = null;
        }

        myPlayer.RefreshItemInteraction();
    }

    private IEnumerator CheckClosestObjectRoutine()
    {
        while (true)
        {
            UpdateActiveObject();
            yield return new WaitForSeconds(0.25f);
        }

    }
}