using System.Collections;
using UnityEngine;
using UnityEngine.Splines;
// File Created: 25/10/20
// Author: Filipe Botelho
// This file will make the wind stream fade in and out and random intervals
[RequireComponent(typeof(TrailRenderer))]
[RequireComponent(typeof(SplineAnimate))]
public class WindStreamFadeEffect : MonoBehaviour
{
    TrailRenderer windTrail;
    SplineAnimate splineAnimate;
    float fadeDuration;
    void Start()
    {
        windTrail = GetComponent<TrailRenderer>();
        splineAnimate = GetComponent<SplineAnimate>();
        StartCoroutine(FadeEffect());
    }
    private IEnumerator FadeEffect()
    {
        while (true)
        {
            fadeDuration = Random.Range(4f, 6f);
            windTrail.emitting = !windTrail.emitting;
            yield return new WaitForSeconds(fadeDuration);
        } 
    }
}
