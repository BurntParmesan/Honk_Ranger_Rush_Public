using UnityEngine;

public class OffhandConnector : MonoBehaviour
{
    public WeaponObject attachedWeapon;
    
    public void OnOffhandConnectorUpdate()
    {
        if (TryGetComponent<FixedJoint>(out FixedJoint connectorJoint))
        {
            connectorJoint.transform.position = connectorJoint.anchor;
        }
    }
}
