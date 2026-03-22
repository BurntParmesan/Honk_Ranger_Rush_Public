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
    [SerializeField] GameObject TrashCompactor;
    [SerializeField] SplineContainer introRollSpline;
    //[SerializeField] GameObject cameraTarget;
    SplineAnimate RaccoonSplineAnim;

    float defaultCameraSpeed;
    const float SHAKE_DURATION = 3f;
    const float SHAKE_AMOUNT = 0.1f;
    float ACTIVATION_DELAY = 1f;
    GameObject boss;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        
    }
    // Update is called once per frame
    void Update()
    {
        if (boss == null)
        {
            boss = EnemyManager.Instance.Enemies[0];
            if(boss !=null)
                boss.SetActive(false);
        }
        if (SkipTundraBossIntro == false && boss != null)
        {
            RaccoonSplineAnim = boss.GetComponent<SplineAnimate>();
            RaccoonSplineAnim.Container = introRollSpline;
            
            defaultCameraSpeed = Camera.main.GetComponentInParent<CameraController>().movementSpeed;
            Camera.main.GetComponentInParent<CameraController>().movementSpeed = 2;//set back to default 5
            Camera.main.GetComponentInParent<CameraController>().activeTarget = TrashCompactor.transform;//boss.transform;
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
        RaccoonSplineAnim.Duration = 1.7f;
        ACTIVATION_DELAY = RaccoonSplineAnim.Duration;
        boss.SetActive(true);
        Camera.main.GetComponentInParent<CameraController>().activeTarget = boss.transform;
        RaccoonSplineAnim.Play();
        boss.GetComponent<EnemyObject>().Play(EAnimation.Extra0,0,true,true);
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
        //boss.GetComponent<EnemyObject>().Play(EAnimation.Extra1, 0);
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
