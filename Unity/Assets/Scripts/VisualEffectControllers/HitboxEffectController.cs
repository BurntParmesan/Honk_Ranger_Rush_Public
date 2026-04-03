using System.Collections;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.VFX;
// File Created: 10/03/2026
// Author: Samuel Hogan
// Controls the activation and parameters of the hitbox visual component when attacking
//
// Ver  0.0.1: 03/04/2026: Felix Turgeon
// +Large revamp to work with new ground effect
public class HitboxEffectController : MonoBehaviour
{

    [SerializeField] private VisualEffect groundEffect;

    Vector3 targetPos;
    Quaternion targetRot;

    Coroutine effectCoroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    public void TriggerEffect(float duration, Vector3 range, Vector3 attackPoint)
    {
        if (groundEffect == null) return;
        if (duration <= 0.0f) duration = .5f;

        groundEffect.SetVector3("EffectScale",range);
        groundEffect.SetFloat("Duration", duration);
        targetPos = attackPoint;
        targetRot = transform.rotation;

        if (effectCoroutine != null)
        {
            StopCoroutine(effectCoroutine);
        }
        effectCoroutine = StartCoroutine(EffectCoroutine(duration));
    }
    IEnumerator EffectCoroutine(float duration)
    {
        groundEffect.enabled = true;
        groundEffect.Play();
        while((duration - Time.deltaTime) > 0.0f)
        {
            groundEffect.gameObject.transform.position = targetPos;
            groundEffect.gameObject.transform.rotation = targetRot;
            yield return null;
        }
        groundEffect.enabled = false;
        
    }

}
