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

using UnityEngine;

public class PlayerInteractionTrigger : MonoBehaviour
{
    [HideInInspector] public PlayerObject myPlayer;
    [HideInInspector] public ItemObject activeObject;
    [HideInInspector] public EndLevelHandler exitObject;
    [HideInInspector] public ShrineTrigger shrineObject;

    [Header("Debug Materials")]
    [SerializeField] Material objectDetectedMaterial;
    [SerializeField] Material objectAbsentMaterial;

    public ItemObject ActiveObject { get { return activeObject; } }

    //If the object enters the trigger, set it as the active object
    public void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<ItemObject>())
        { 
            activeObject = other.GetComponent<ItemObject>();
            UpdateActiveObject();

            gameObject.GetComponent<MeshRenderer>().material = objectDetectedMaterial;
        }

        if (other.GetComponent<EndLevelHandler>())
        {
            exitObject = other.GetComponent<EndLevelHandler>();
            UpdateActiveObject();
        }

        if (other.tag== "Shrine")
        {
            shrineObject = other.GetComponent<ShrineTrigger>();
            UpdateActiveObject();
        }
    }

    //If the object is no longer within the trigger, set the active object to null
    public void OnTriggerExit(Collider other)
    {
        if (activeObject && other.gameObject == activeObject.gameObject)
        {
            activeObject = null;
            UpdateActiveObject();

            gameObject.GetComponent<MeshRenderer>().material = objectAbsentMaterial;
        }

        if (exitObject && other.gameObject == exitObject.gameObject)
        {
            exitObject = null;
            UpdateActiveObject();
        }

        if (shrineObject && other.gameObject.tag == shrineObject.gameObject.tag)
        {
            shrineObject = null;
            UpdateActiveObject();
        }
    }

    //Returns whether or not there is an item present
    public bool ItemPresent()
    {
        try
        {
            return activeObject != null;
        }
        catch
        { 
            return false; 
        }
    }
    //Returns whether or not there is an exit object present
    public bool ExitPresent()
    {
        try
        {
            return exitObject != null;
        }
        catch
        {
            return false;
        }
    }
    //Returns whether or not there is an exit object present
    public bool ShrinePresent()
    {
        try
        {
            return shrineObject != null;
        }
        catch
        {
            return false;
        }
    }
    //Tells the player there has been a change in active item to trigger a UI refresh
    public void UpdateActiveObject()
    {
        myPlayer.RefreshItemInteraction();
    }
}