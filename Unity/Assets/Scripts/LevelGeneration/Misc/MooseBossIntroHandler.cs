// File Created: 21/03/2026
// Author: Felix Turgeon
// A short intro for the moose boss fight
// (Shouldn't count as a new feature? it's just a variation of the walrus one)
//
using System;
using UnityEngine;
using UnityEngine.Splines;

public class MooseBossIntroHandler : MonoBehaviour
{
    public bool SkipBossIntro = false;
    bool started = false;
    [SerializeField] SplineContainer spline;
    SplineAnimate cameraAnim;
    float Duration = 3.5f;
    public GameObject MooseToAnimate;
    public AnimatorOverrideController mooseAnim;
    public GameObject GooseToAnimate;
    public AnimatorOverrideController gooseAnim;
    float gooseAnimDelay = 2.25f;
    float mooseAnimDelay = 1.5f;
    float StartAnimDelay = .5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if ((StartAnimDelay -= Time.deltaTime) <= 0.0f)
        {
            if (!started)
            {
                started = true;

                Camera.main.GetComponentInParent<CameraController>().SetCameraMode(CameraController.ECameraControllerMode.FollowCatmullRomPath, MooseToAnimate.transform);
                cameraAnim = Camera.main.GetComponentInParent<SplineAnimate>();
                cameraAnim.Container = spline;
                cameraAnim.Play();
                cameraAnim.Duration = Duration;
            }
            if (SkipBossIntro == false)
            {
                if ((mooseAnimDelay -= Time.deltaTime) <= 0.0f)
                {
                    if (MooseToAnimate.TryGetComponent(out HonkObject honkObject))
                    {
                        honkObject.OverrideAnimatorController(mooseAnim);
                        honkObject.Play(EAnimation.Extra1, 0, true, true);
                    }
                    mooseAnimDelay = 500.0f;
                }
                if ((gooseAnimDelay -= Time.deltaTime) <= 0.0f)
                {
                    if (GooseToAnimate.TryGetComponent(out Animator Gooseanimator))
                    {
                        Gooseanimator.runtimeAnimatorController = gooseAnim;
                        Gooseanimator.Play(Enum.GetName(typeof(EAnimation), EAnimation.Extra1));
                    }
                    gooseAnimDelay = 500.0f;
                }
                if (cameraAnim.IsPlaying == false)
                {
                    Camera.main.GetComponentInParent<CameraController>().SetCameraMode(CameraController.ECameraControllerMode.FollowPlayer);
                    SkipBossIntro = true;
                }
            }
        }
    }
}
