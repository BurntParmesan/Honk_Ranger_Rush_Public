// File Created: 21/03/2026
// Author: Felix Turgeon
// A short intro for the moose boss fight
// (Shouldn't count as a new feature? it's just a variation of the walrus one)
//
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;

public class MooseBossIntroHandler : MonoBehaviour
{
    public bool SkipBossIntro = false;
    public bool BossIntroStarted = false;
    [SerializeField] GameObject spline;
    SplineAnimate cameraAnim;
    float Duration = 3.5f;
    public GameObject MooseToAnimate;
    public AnimatorOverrideController mooseAnim;
    public GameObject GooseToAnimate;
    public AnimatorOverrideController gooseAnim;
    float gooseAnimDelay = 2.25f;
    float mooseAnimDelay = 1.5f;
    float startAnimDelay = .5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraAnim = Camera.main.GetComponentInParent<SplineAnimate>();
    }

    // Update is called once per frame
    void Update()
    {
        if (SkipBossIntro == false)
        {
            if (!BossIntroStarted)
            {
                if ((startAnimDelay -= Time.deltaTime) <= 0.0f)
                {
                    var pathThing = spline.gameObject.GetComponent<CatmullRomPath>();
                    Camera.main.GetComponentInParent<CameraController>().followPath = pathThing;
                    Camera.main.GetComponentInParent<CameraController>().SetCameraMode(CameraController.ECameraControllerMode.FollowCatmullRomPath, GooseToAnimate.transform);
                    BossIntroStarted = true;
                }
            }
            else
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
                if ((Duration -= Time.deltaTime)<= 0.0f)
                {
                    GameManager.Instance.GetPlayer.SetCameraFollowPlayer();
                    SkipBossIntro = true;
                }
            }
        }
    }
}
