using System;
using System.Collections;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using Random = UnityEngine.Random;

public class StJohnBossFightHandler : MonoBehaviour
{
    public bool SkipTundraBossIntro = false;
    //[SerializeField] SplineContainer IntroRollSpline;
    [SerializeField] GameObject TrashCompactor;
    [SerializeField] GameObject cameraTarget;
    [SerializeField] AnimationClip rollClip;
    SplineAnimate RaccoonSplineAnim;
    Animator RaccoonAnim;
    float defaultCameraSpeed;
    const float SHAKE_DURATION = 5.5f;
    const float SHAKE_AMOUNT = 0.1f;
    float ACTIVATION_DELAY = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraTarget.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        if (SkipTundraBossIntro == false)
        {
            RaccoonSplineAnim = cameraTarget.GetComponent<SplineAnimate>();
            RaccoonAnim = cameraTarget.GetComponent<Animator>();
            defaultCameraSpeed = Camera.main.GetComponentInParent<CameraController>().movementSpeed;
            Camera.main.GetComponentInParent<CameraController>().movementSpeed = 2;//set back to default 5
            Camera.main.GetComponentInParent<CameraController>().activeTarget = cameraTarget.transform;
            Camera.main.GetComponentInParent<CameraController>().cameraMode = CameraController.ECameraControllerMode.FollowTarget;
            StartCoroutine(Shake());
            SkipTundraBossIntro = true;
        }
    }
    private IEnumerator Shake()
    {
        Vector3 OGPOS = TrashCompactor.transform.localPosition;
        float time = 0f;
        while (time < SHAKE_DURATION)
        {
            TrashCompactor.transform.localPosition = OGPOS + (Random.insideUnitSphere * SHAKE_AMOUNT);
            time += Time.deltaTime;
            yield return null;
        }
        TrashCompactor.transform.localPosition = OGPOS;
        RaccoonSplineAnim.Loop = SplineAnimate.LoopMode.Once;
        RaccoonSplineAnim.Duration = 2.5f;
        ACTIVATION_DELAY = RaccoonSplineAnim.Duration;
        cameraTarget.SetActive(true);
        RaccoonSplineAnim.Play();
        RaccoonAnim.Play(Enum.GetName(typeof(EAnimation), EAnimation.Extra0));
        StartCoroutine(EnableAfterAnim());
    }
    private IEnumerator EnableAfterAnim()
    {
        float time = 0f;
        while (time < ACTIVATION_DELAY + 0.1f)
        {
            time += Time.deltaTime;
            yield return null;
        }
        RaccoonAnim.Play(Enum.GetName(typeof(EAnimation), EAnimation.Extra1));
        //foreach (var goose in geeseList)
        //{
        //    goose.GetComponent<NavMeshAgent>().enabled = true;
        //    goose.GetComponent<BehaviorGraphAgent>().enabled = true;
        //    goose.GetComponent<EnemyObject>().honkEntity.HomeLocation = transform.position;
        //}
        Camera.main.GetComponentInParent<CameraController>().movementSpeed = 1;
        Camera.main.GetComponentInParent<CameraController>().SetCameraMode(CameraController.ECameraControllerMode.FollowPlayer);
        time = 0f;
        while (time < ACTIVATION_DELAY + 0.1f)
        {
            time += Time.deltaTime;
            yield return null;
        }
        Camera.main.GetComponentInParent<CameraController>().movementSpeed = defaultCameraSpeed;
    }
}
