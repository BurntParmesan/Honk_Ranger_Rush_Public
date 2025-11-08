using PrimordialInterfaces;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using UnityEngine.Splines;
// File Created: 25/11/08
// Author: Filipe Botelho
// This file will handle the movement and phase change logic for the iceberg on the tundra boss level. 
public class IcebergHandler : MonoBehaviour
{

    SplineAnimate splineAnimate = new SplineAnimate();
    [SerializeField] SplineContainer startContainer;
    [SerializeField] SplineContainer loopContainer;
    [SerializeField] int animationSpeed;
    [SerializeField] Material crackedIceMat;
    BoxCollider killBox;
    Transform icebergSection;
    int bossCurrentHealth;
    int bossMaxHealth;
    int phase = 0;
    float fallingDelay = 2f;
    Renderer renderer;
    bool triggerPhaseChange = false;
    Vector3 sectionPosition = new Vector3();
    GameObject player;
    GameObject level;
    GameObject boss;
    HonkObject hunkObj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        killBox = GetComponent<BoxCollider>();
        splineAnimate = GetComponent<SplineAnimate>();
        splineAnimate.Container = startContainer;
        splineAnimate.MaxSpeed = animationSpeed;
        splineAnimate.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            try
            {
                player = GameObject.FindGameObjectWithTag("Player");
                player.transform.SetParent(transform);
            }
            catch
            { }
            
        }
        if (level == null)
        {
            try 
            {
                level = GameObject.FindGameObjectWithTag("Environment");
                level.transform.SetParent(transform);
            } catch { }
            
        }
        if (boss == null)
        {
            try
            {
                boss = GameObject.FindGameObjectWithTag("Enemy");
                boss.transform.SetParent(transform);

                if (boss != null && boss.TryGetComponent(out hunkObj))
                {
                    bossMaxHealth = hunkObj.honkEntity.entityStats.healthMax;
                }
            }
            catch { }
        }
        
       
        if (boss!=null && boss.TryGetComponent(out hunkObj))
        {
            bossCurrentHealth = hunkObj.honkEntity.GetHealth();
            
        }
        if (!splineAnimate.IsPlaying)
        {
            splineAnimate.Container = loopContainer;
            splineAnimate.Loop = SplineAnimate.LoopMode.Loop;
            splineAnimate.Restart(true);
            splineAnimate.Play();
        }

        if (bossCurrentHealth % 25 == 0 && bossCurrentHealth != bossMaxHealth && !triggerPhaseChange)
        {
            triggerPhaseChange = true;
            phase++;
            icebergSection = transform.Find("IcebergPhase"+phase);

            if (icebergSection != null && icebergSection.TryGetComponent(out renderer))
            {
                StartCoroutine(BreakIcebergScetion(renderer));
            }
        }
    }
    //IEnumerator BossHealthTesting()
    //{
    //    while(true)
    //    {
    //        bossHealth -= 1;
    //        yield return new WaitForSeconds(1f);
    //    }
    //}
    IEnumerator BreakIcebergScetion(Renderer renderer)
    {
        float totalTime = 0f;
        renderer.material = crackedIceMat;
        while (totalTime < fallingDelay)
        {
            totalTime += Time.deltaTime;
            yield return null;
        }
        while (icebergSection.position.y > -10)
        {
            sectionPosition = icebergSection.position;
            sectionPosition.y -= Time.deltaTime;
            icebergSection.position = sectionPosition;
            yield return null;
        }
        triggerPhaseChange = false;
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.GetPlayer.honkEntity.Die();
        }
    }
}
