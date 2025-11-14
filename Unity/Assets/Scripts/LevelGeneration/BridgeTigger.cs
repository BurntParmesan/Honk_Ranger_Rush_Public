// File Created: 10/19/2025
// Author: Filipe Botelho
// oneWayBoxCollider for the bridge
//
// Ver. 0.0.1: 10/19/2025: Filipe Botelho
// +OneWayBoxCollider

using UnityEngine;
using UnityEngine.Splines;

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
