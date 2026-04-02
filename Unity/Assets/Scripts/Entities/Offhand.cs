using UnityEngine;
// File Created: 30/03/2026
// Author: Aimee Shields
// A mirror function to Hand that tracks the transform of the offhand 
// for two-handed attacks and the shield.
//
// Ver. 0.01: DD/MM/YYYY: AuthorName
// +Features present in the initial version are listed here.
//

public class Offhand : MonoBehaviour
{
    private PlayerInstance playerInstance;
    public HonkObject connectedObject;
    private Rigidbody handRigidbody;
    private FixedJoint handJoint;

    public void OnObjectConnect(HonkObject connectedObject, bool isShield)
    {
        //Necessary stuff inits

        handRigidbody = GetComponent<Rigidbody>();
        handJoint = GetComponent<FixedJoint>();
        playerInstance = GameManager.Instance.PlayerInstance;

        // If any of that nulls none of the rest of this works
        if (handRigidbody == null)
        {
            Debug.LogWarning("WARNING: Offhand component cannot find hand rigidbody!");
            return;
        }
        else if (handJoint == null)
        {
            Debug.LogWarning("WARNING: Offhand component cannot find hand joint!");
            return;
        }
        else if (playerInstance == null)
        {
            Debug.LogWarning("WARNING: Offhand component cannot find player instance!");
            return;
        }

        if (isShield)
        {
            //do shield stuff
            return;
        }

        WeaponObject heldWeapon = connectedObject as WeaponObject;
        OffhandConnector weaponConnector = GetComponentInChildren<OffhandConnector>();

        if (weaponConnector == null)
        {
            Debug.LogWarning("WARNING: Weapon does not have an offhandConnector attached.");
            return;
        }


        if (weaponConnector.TryGetComponent<FixedJoint>(out FixedJoint weaponJoint)) 
        { 
            weaponJoint.connectedBody = handRigidbody;
            weaponJoint.anchor = handRigidbody.transform.localPosition;

        }
        else
        {
            Debug.LogWarning("WARNING: Weapon does not have an IK joint to attach to.");
            return;
        }
    }

    public void OnObjectDisconnect()
    {
        if (handJoint.connectedBody != null)
        {
            handJoint.connectedBody = null;
        }
    }


}
