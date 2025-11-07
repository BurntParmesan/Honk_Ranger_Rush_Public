using System.Collections;
using Unity.VisualScripting;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using UnityEngine.Splines;

public class IcebergHandler : MonoBehaviour
{

    SplineAnimate splineAnimate = new SplineAnimate();
    [SerializeField] SplineContainer startContainer;
    [SerializeField] SplineContainer loopContainer;
    [SerializeField] int animationSpeed;
    Transform icebergSection;
    int bossHealth = 100;
    int phase = 0;
    bool triggerPhaseChange = false;
    Vector3 sectionPosition = new Vector3();
    GameObject player;
    GameObject level;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        splineAnimate = GetComponent<SplineAnimate>();
        splineAnimate.Container = startContainer;
        splineAnimate.MaxSpeed = animationSpeed;
        splineAnimate.Play();
        StartCoroutine(BossHealthTesting());
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            player.transform.SetParent(transform);
        }
        if (level == null)
        { 
            level = GameObject.FindGameObjectWithTag("Environment");
            level.transform.SetParent(transform);
        }
        if (!splineAnimate.IsPlaying)
        {
            splineAnimate.Container = loopContainer;
            splineAnimate.Loop = SplineAnimate.LoopMode.Loop;
            splineAnimate.Restart(true);
            splineAnimate.Play();
        }

        if (bossHealth % 25 == 0 && !triggerPhaseChange)
        {
            triggerPhaseChange = true;
            phase++;
            icebergSection = transform.Find("IcebergPhase"+phase);
            //sectionPosition = icebergSection.position;
        }
        if (triggerPhaseChange)
        {
            sectionPosition = icebergSection.position;
            sectionPosition.y -= Time.deltaTime;
            icebergSection.position = sectionPosition;
            if (sectionPosition.y <= -10)
            {
                triggerPhaseChange = false;
            }
        }

    }
    IEnumerator BossHealthTesting()
    {
        while(true)
        {
            bossHealth -= 1;
            yield return new WaitForSeconds(1f);
        }
    }
}
