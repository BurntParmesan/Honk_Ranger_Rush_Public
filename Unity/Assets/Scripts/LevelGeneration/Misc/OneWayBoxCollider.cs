using UnityEngine;

// File Created: 25/10/16
// Author: Filipe Botelho
// this script will make the attached object a one way collider. once the object passes threw it cannot go back.
//
// Ver. 1.0.0: 25/02/2026: Felix Turgeon
// +made minor changes to allow setup to work with elite node rooms
[RequireComponent(typeof(BoxCollider))]
public class OneWayBoxCollider : MonoBehaviour
{
    [SerializeField] public Vector3 entryDirection = Vector3.up;
    [SerializeField] bool localDirection = false;
    [SerializeField] public Vector3 triggerScale = Vector3.one * 1.25f;
    [SerializeField] float penetrationDepthThreshold = 0.2f;

    public BoxCollider collider = null;
    public BoxCollider collisionCheckTrigger = null;
    public bool canPassThrew = true;
    public Vector3 PassthroughDirection => localDirection ? transform.TransformDirection(entryDirection.normalized) : entryDirection.normalized;
    void Awake()
    {
        Reset();
    }
    public void Reset()
    {
        if (!TryGetComponent<BoxCollider>(out collider))
        {
            collider = gameObject.AddComponent<BoxCollider>();
        }
        if(collisionCheckTrigger == null)
        {
            collisionCheckTrigger = gameObject.AddComponent<BoxCollider>();
        }
        collisionCheckTrigger.size = new Vector3
            (
                collider.size.x * triggerScale.x,
                collider.size.y * triggerScale.y,
                collider.size.z * triggerScale.z
            );
        collisionCheckTrigger.center = collider.center;
        collisionCheckTrigger.isTrigger = true;
        OnValidate();
    }
    void OnValidate()
    {
        collider = GetComponent<BoxCollider>();
        collider.isTrigger = false;
    }
    void OnTriggerStay(Collider other)
    {
        TryIgnoreCollision(other);
    }
    public void TryIgnoreCollision(Collider other)
    {
        if (canPassThrew == false || other.gameObject.tag != "Player")
        {
            return;
        }
        if (Physics.ComputePenetration(
            collisionCheckTrigger, collisionCheckTrigger.bounds.center, transform.rotation,
            other, other.bounds.center, other.transform.rotation,
            out Vector3 collisionDirection, out float penetrationDepth))
        {
            float dot = Vector3.Dot(PassthroughDirection, collisionDirection);
            if (dot < 0)
            {
                if (penetrationDepth < penetrationDepthThreshold)
                {
                    Physics.IgnoreCollision(collider, other, false);
                    canPassThrew = false;
                }
            }
            else
            {
                Physics.IgnoreCollision(collider, other, true);
                canPassThrew = true;
            }
        }
    }
    public bool CanPassThrew()
    {
        return canPassThrew;
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.TransformPoint(collider.center), PassthroughDirection * 2);

        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.TransformPoint(collider.center), -PassthroughDirection * 2);
    }
}
//Referenced videos/files
//https://www.youtube.com/watch?v=qwwjwb7XlUc
