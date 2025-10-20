using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UIElements;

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
            fadeDuration = Random.Range(2, 4);
            windTrail.emitting = !windTrail.emitting;
            var knot = splineAnimate.Container.Spline.Knots.Last();
            Vector3 knotPosition = splineAnimate.Container.transform.TransformPoint(knot.Position);
            if (Vector3.Distance(knotPosition, transform.position) < 10f)
                windTrail.emitting = false;
            
            yield return new WaitForSeconds(fadeDuration);
        } 
    }
}
