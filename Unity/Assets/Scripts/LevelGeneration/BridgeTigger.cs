using Newtonsoft.Json.Bson;
using UnityEngine;

[RequireComponent(typeof(OneWayBoxCollider))]
public class BridgeTigger : MonoBehaviour
{
    OneWayBoxCollider oneWayBoxCollider;
    [SerializeField] GameObject bridge;
    void Awake()
    {
        oneWayBoxCollider = GetComponent<OneWayBoxCollider>();
    }

    void Update()
    {
        if (!oneWayBoxCollider.CanPassThrew())
        {
            bridge.SetActive(false);
        }
    }
}
