using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Behavior;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using static UnityEngine.Tilemaps.Tile;
// File Created: 25/11/08
// Author: Filipe Botelho
// This file will handle the movement and currentPhase change logic for the iceberg on the tundra boss level. 

//Ver 0.01: 2025/11/29: Filipe Botelho
// + added honkSplineAnim.Loop = HonkSplineAnim.LoopMode.Once to start
// - removed Material crackedIceMat

//Ver 0.02: 2025/12/04: Filipe Botelho
// + icebergCore.GetComponent<IcebergCoreTrigger>().triggerBossEnterTrigger iceberg trigger only happends when the boss enters the center
public class IcebergHandler : MonoBehaviour
{
    enum EIcebergSection
    { 
        Center,
        BottomLeft,
        BottomRight,
        TopLeft,
        TopRight,
        MAX    
    }
    //HonkSplineAnim honkSplineAnim = new HonkSplineAnim();
    //[SerializeField] SplineContainer startContainer;
    //[SerializeField] SplineContainer loopContainer;
    [SerializeField] SplineContainer spawnContainer;
    [SerializeField] int spawnAnimationSpeed;
    //[SerializeField] List<SplineContainer> DiveSplineContainer;
    [SerializeField] SplineContainer bottomLeftDiveContainer;
    [SerializeField] SplineContainer bottomRightDiveContainer;
    [SerializeField] SplineContainer topLeftDiveContainer;
    [SerializeField] SplineContainer topRightDiveContainer;

    [SerializeField] SplineContainer bottomLeftContainer;
    [SerializeField] SplineContainer bottomRightContainer;
    [SerializeField] SplineContainer topLeftContainer;
    [SerializeField] SplineContainer topRightContainer;
    [SerializeField] int animationSpeed;

    [SerializeField] GameObject icebergCore;
    const float SHAKE_MAIN_DURATION = 0.5f;
    const float SHAKE_ICEBERG_DURATION = 2f;
    const float SHAKE_AMOUNT = 0.1f;
    //[SerializeField] Material crackedIceMat;
    BoxCollider killBox;
    Transform icebergSectionTest;
    Dictionary<int, Dictionary<EIcebergSection, GameObject>> driftIcebergSections;
    int bossCurrentHealth = 100;
    int bossMaxHealth = 100;
    int currentPhase = 1;
    float waterPhaseDuration = 2;
    float driftDelay = 2f;
    float phaseChangeHealthPerc = 0.25f;
    List<int> phaseChangeTreshold = new List<int>();
    Renderer renderer;
    bool triggerBossEnterTrigger = false;
    bool triggerPhaseChange = false;
    Vector3 sectionPosition = new Vector3();
    GameObject player;
    GameObject level;
    GameObject boss;
    HonkObject hunkObj;
    SplineAnimate walrusAnim;

    void Start()
    {
        driftIcebergSections = new Dictionary<int,Dictionary<EIcebergSection, GameObject>>();
        killBox = GetComponent<BoxCollider>();

        //honkSplineAnim = GetComponent<HonkSplineAnim>();
        //honkSplineAnim.Container = startContainer;
        //honkSplineAnim.Loop = HonkSplineAnim.LoopMode.Once;
        //honkSplineAnim.MaxSpeed = animationSpeed;
        //honkSplineAnim.Play();

        //get all iceberg sections
        for (int i=1;i<=3 ;i++)
        {
            UpdateIcebergDictionary(ref driftIcebergSections, i, EIcebergSection.BottomLeft, GameObject.Find("IcebergPhase" + i + "_BottomLeft"));
            UpdateIcebergDictionary(ref driftIcebergSections, i, EIcebergSection.BottomRight,GameObject.Find("IcebergPhase" + i+"_BottomRight"));
            UpdateIcebergDictionary(ref driftIcebergSections, i, EIcebergSection.TopLeft, GameObject.Find("IcebergPhase" + i + "_TopLeft"));
            UpdateIcebergDictionary(ref driftIcebergSections, i, EIcebergSection.TopRight, GameObject.Find("IcebergPhase" + i + "_TopRight"));
        }

        //StartCoroutine(BossHealthTesting());
    }

    // Update is called once per frame
    void Update()
    {
        //attach player to platform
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
        //attach tiles to platform
        if (level == null)
        {
            try 
            {
                level = GameObject.FindGameObjectWithTag("Environment");
                level.transform.SetParent(transform);
            } catch { }
        }
        //attach boss to platform
        if (boss == null)
        {
            try
            {
                boss = EnemyManager.Instance.Enemies[0];//this assumes that the first enemy is the boss...
                boss.transform.SetParent(transform);
                if (boss != null && boss.TryGetComponent(out hunkObj))
                {
                    bossMaxHealth = hunkObj.honkEntity.entityStats.healthMax;

                    for (int i = 3; i >= 0; i--)
                    {
                        phaseChangeTreshold.Add((int)(bossMaxHealth *(i*phaseChangeHealthPerc)));
                    }

                    StartCoroutine(BreachBackToLand(5));
                }
            }
            catch { }
        }
        if (boss != null && boss.TryGetComponent(out hunkObj))
        {
            bossCurrentHealth = hunkObj.honkEntity.GetHealth();

        }
        //if (!honkSplineAnim.IsPlaying)
        //{
        //    honkSplineAnim.Container = loopContainer;
        //    honkSplineAnim.Loop = HonkSplineAnim.LoopMode.Loop;
        //    honkSplineAnim.Restart(true);
        //    honkSplineAnim.Play();
        //}
        //check if boss health triggers phase change
        if (bossCurrentHealth>0 && bossCurrentHealth <= phaseChangeTreshold[currentPhase] && /*bossCurrentHealth != bossMaxHealth &&*/ !triggerPhaseChange)
        {
            
            if(!icebergCore.GetComponent<IcebergCoreTrigger>().triggerBossEnterTrigger)
                triggerPhaseChange = true;
            
            if (triggerPhaseChange)
            {
                //TODO switch to boss dives in water, shoots stuff, dives back into the center and break off iceberg, can trigger at the start to to show the player that the edge breaks off
                currentPhase++;
                Dive();
                //StartCoroutine(BreakIcebergScetion());
            } 
        }  
    }
    IEnumerator BossHealthTesting()
    {
        while (true)
        {
            bossCurrentHealth -= 1;
            yield return new WaitForSeconds(1f);
        }
    }
    IEnumerator BreakIcebergScetion()
    {
        
        foreach (var (section, iceberg) in driftIcebergSections[currentPhase])
        {
            //move splines to center of icerberg sections and attach the container to them
            switch (section)
            {
                case EIcebergSection.BottomLeft:
                    bottomLeftContainer.transform.position = iceberg.transform.position;
                    iceberg.GetComponent<HonkSplineAnim>().Container = bottomLeftContainer;
                    break;
                case EIcebergSection.BottomRight:
                    bottomRightContainer.transform.position = iceberg.transform.position;
                    iceberg.GetComponent<HonkSplineAnim>().Container = bottomRightContainer;
                    break;
                case EIcebergSection.TopLeft:
                    topLeftContainer.transform.position = iceberg.transform.position;
                    iceberg.GetComponent<HonkSplineAnim>().Container = topLeftContainer;
                    break;
                case EIcebergSection.TopRight:
                    topRightContainer.transform.position = iceberg.transform.position;
                    iceberg.GetComponent<HonkSplineAnim>().Container = topRightContainer;
                    break;
                case EIcebergSection.MAX:
                    break;
                default:
                    break;
            }
            StartCoroutine(Shake(iceberg, SHAKE_ICEBERG_DURATION));
            //if (!iceberg.GetComponent<HonkSplineAnim>().IsPlaying)
            //    iceberg.GetComponent<HonkSplineAnim>().Play();
        }
        float totalTime = 0f;
        //renderer.material = crackedIceMat;//change mat to help indicate to the player it's about to break;
        while (totalTime < driftDelay)
        {
            totalTime += Time.deltaTime;
            yield return null;
        }
        //drift iceberg sections
        foreach (var (section, iceberg) in driftIcebergSections[currentPhase])
        {
            //move splines to center of icerberg sections and attach the container to them
            //switch (section)
            //{
            //    case EIcebergSection.BottomLeft:
            //        bottomLeftContainer.transform.position = iceberg.transform.position;
            //        iceberg.GetComponent<HonkSplineAnim>().Container = bottomLeftContainer;
            //        break;
            //    case EIcebergSection.BottomRight:
            //        bottomRightContainer.transform.position = iceberg.transform.position;
            //        iceberg.GetComponent<HonkSplineAnim>().Container = bottomRightContainer;
            //        break;
            //    case EIcebergSection.TopLeft:
            //        topLeftContainer.transform.position = iceberg.transform.position;
            //        iceberg.GetComponent<HonkSplineAnim>().Container = topLeftContainer;
            //        break;
            //    case EIcebergSection.TopRight:
            //        topRightContainer.transform.position = iceberg.transform.position;
            //        iceberg.GetComponent<HonkSplineAnim>().Container = topRightContainer;
            //        break;
            //    case EIcebergSection.MAX:
            //        break;
            //    default:
            //        break;
            //}
            if (!iceberg.GetComponent<HonkSplineAnim>().IsPlaying)
                iceberg.GetComponent<HonkSplineAnim>().Play();
        }
        ////sink platform, used for testing
        //while (icebergSectionTest.position.y > -10)
        //{
        //    sectionPosition = icebergSectionTest.position;
        //    sectionPosition.y -= Time.deltaTime;
        //    icebergSectionTest.position = sectionPosition;
        //    yield return null;
        //}
        triggerPhaseChange = false;
    }
    //killbox in the water near the platform
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.GetPlayer.honkEntity.Die();
        }
        
    }
    
    //add or update to dictionary
    private void UpdateIcebergDictionary(ref Dictionary<int, Dictionary<EIcebergSection, GameObject>> dictionaryToAddTO, int key1, EIcebergSection key2, GameObject gameObjectToAdd)
    {
        if (dictionaryToAddTO == null)
        {
            return;
        }

        //if key exists add to list of cardinals
        if (dictionaryToAddTO.ContainsKey(key1))
        {
            if (dictionaryToAddTO[key1].ContainsKey(key2))
            {
                dictionaryToAddTO[key1][key2] = gameObjectToAdd;
            }
            else
            {
                dictionaryToAddTO[key1].Add(key2, gameObjectToAdd);
            }
        }
        else //if key does not exists create key and create list cardinals
        {
            dictionaryToAddTO.Add(key1, new Dictionary<EIcebergSection, GameObject>());
            dictionaryToAddTO[key1].Add(key2, gameObjectToAdd);
        }
    }
    //Start Agent and Behavior after landing on the ground
    private IEnumerator EnableAfterAnim()
    {
        float time = 0f;
        while (time < spawnAnimationSpeed + 0.1f)
        {
            time += Time.deltaTime;
            yield return null;
        }
        boss.GetComponent<NavMeshAgent>().enabled = true;
        boss.GetComponents<BehaviorGraphAgent>()[0].enabled = true;
        boss.GetComponents<BehaviorGraphAgent>()[1].enabled = true;
        boss.GetComponent<EnemyObject>().honkEntity.HomeLocation = transform.position;
        walrusAnim.Pause();
        StartCoroutine(Shake(this.gameObject, SHAKE_MAIN_DURATION));
        StartCoroutine(BreakIcebergScetion());
    }
    void Dive()
    {
        
        //Find nearest dive spline
        if (boss.transform.position.z > 0)
        {
            if (boss.transform.position.x > 0)
            {
                //topright
                walrusAnim.Container = topRightDiveContainer;
            }
            else
            {
                //topleft
                walrusAnim.Container = topLeftDiveContainer;
            }
        }
        else
        {
            if (boss.transform.position.x > 0)
            {
                //bottomright
                walrusAnim.Container = bottomRightDiveContainer;
            }
            else
            {
                //bottomleft
                walrusAnim.Container = bottomLeftDiveContainer;
            }
        }
        //TODO nav to spline
        walrusAnim.Loop = SplineAnimate.LoopMode.Once;
        walrusAnim.Duration = spawnAnimationSpeed;
        boss.GetComponents<BehaviorGraphAgent>()[0].enabled = false;
        boss.GetComponents<BehaviorGraphAgent>()[1].enabled = false;
        boss.GetComponent<NavMeshAgent>().enabled = false;
        walrusAnim.Restart(false);
        walrusAnim.Play();
        StartCoroutine(BreachBackToLand(waterPhaseDuration));
    }
    IEnumerator BreachBackToLand(float delay)
    {
        float time = 0f;
        while (time < delay + 0.1f)
        {
            time += Time.deltaTime;
            yield return null;
        }
        boss.GetComponent<NavMeshAgent>().enabled = false;
        boss.GetComponents<BehaviorGraphAgent>()[0].enabled = false;
        boss.GetComponents<BehaviorGraphAgent>()[1].enabled = false;
        walrusAnim = boss.AddComponent<SplineAnimate>();
        walrusAnim.Container = spawnContainer;
        walrusAnim.Loop = SplineAnimate.LoopMode.Once;
        walrusAnim.Duration = spawnAnimationSpeed;
        walrusAnim.Play();
        StartCoroutine(EnableAfterAnim());
    }
    private IEnumerator Shake(GameObject objectToShake, float duration)
    {
        Vector3 OGPOS = objectToShake.transform.localPosition;
        float time = 0f;
        while (time < duration)
        {
            objectToShake.transform.localPosition = OGPOS + (Random.insideUnitSphere * SHAKE_AMOUNT);
            time += Time.deltaTime;
            yield return null;
        }
        objectToShake.transform.localPosition = OGPOS;
    }
}
