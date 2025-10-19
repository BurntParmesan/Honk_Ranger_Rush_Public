using Newtonsoft.Json.Bson;
using UnityEngine;
using UnityEngine.Splines;
using static UnityEditor.Experimental.GraphView.GraphView;

[RequireComponent(typeof(OneWayBoxCollider))]
public class BridgeTigger : MonoBehaviour
{
    OneWayBoxCollider oneWayBoxCollider;
    [SerializeField] GameObject bridge;
    [SerializeField] GameObject tree1;
    [SerializeField] GameObject tree2;
    void Awake()
    {
        oneWayBoxCollider = GetComponent<OneWayBoxCollider>();
    }

    void Update()
    {
        if (!oneWayBoxCollider.CanPassThrew())
        {
            gameObject.layer = LayerMask.NameToLayer("Obstruct");
            gameObject.tag = "Boundary";
            //bridge.SetActive(false);
            SplineAnimate splineAnim = new SplineAnimate();
            if (tree1.TryGetComponent(out splineAnim))
            {
                splineAnim.Play();
            }
            if (tree2.TryGetComponent(out splineAnim))
            {
                splineAnim.Play();
            }
        }
    }
}
