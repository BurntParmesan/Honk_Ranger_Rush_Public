using PrimordialInterfaces;
using System.Collections;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using System.Linq;

public class ShrineTrigger : MonoBehaviour, IHealth
{
    [System.Serializable]
    struct SGooseShrineBiome
    {
        public EBiome biome;
        public GameObject gooseWarriorPrefab;
        public EnemyDefinition gooseWarriorDefinition;
        public GameObject gooseRangerPrefab;
        public EnemyDefinition gooseRangerDefinition;
    }

    [SerializeField] List<SGooseShrineBiome> geeseToSpawnList;
    [SerializeField] List<SplineContainer> geeseSpawnSpline;
    [SerializeField] ItemDefinition RewardScroll;
    const int NUMB_OF_HITS_TO_BREAK = 3;
    const float SHAKE_DURATION = 0.5f;
    const float SHAKE_AMOUNT = 0.1f;
    float ACTIVATION_DELAY = 1f;
    int currentHitCount = 0;
    List<GameObject> geeseList = new List<GameObject>();
    //TODO mave this logic to a behaviour tree when ready
    bool itemDroped = false;
    void Update()
    {
        if (geeseList.Count > 0 && geeseList.All(goose => goose == null) && !itemDroped)
        {
            itemDroped = true;
            Vector3 pos = GameManager.Instance.GetPlayer.transform.position + GameManager.Instance.GetPlayer.transform.forward;
            ProgressionManager.Instance.ItemSpawner.Spawn(RewardScroll, 1, pos);
        }
    }

    public int GetHealth()
    {
        return currentHitCount;
    }
    public void ReceiveAttack(DamageData newAttack)
    {
        if (newAttack.attackOrigin.weaponHolder == GameManager.Instance.PlayerInstance && currentHitCount < NUMB_OF_HITS_TO_BREAK)
        {
            currentHitCount++;
            StartCoroutine(Shake());
            if (currentHitCount == NUMB_OF_HITS_TO_BREAK)
            {
                DestroyShrine(newAttack);
            }
        }    
    }
    public void SetHealth(int amount)
    {
        currentHitCount = amount;
    }
    void DestroyShrine(DamageData newAttack)
    {
        tag = "Environment";

        Rigidbody gooseShrineBody = GetComponentInChildren<Rigidbody>();
        
        //apply force in that direction
        if (gooseShrineBody != null)
        {
            gooseShrineBody.constraints = RigidbodyConstraints.None;
            Vector3 attackOriginPos = newAttack.attackOrigin.weaponHolder.honkObject.gameObject.transform.position;
            Vector3 receiverPos = gameObject.transform.position;
            Vector3 forceDir = (receiverPos - attackOriginPos).normalized;
            gooseShrineBody.AddForce(forceDir * (newAttack.attackKnockback*10), ForceMode.Impulse);
        }
        bool spawnWarriorGoose = true;
        geeseList.Clear();
        for (int i = 0;i<geeseSpawnSpline.Count;i++) 
        {
            foreach (var gooseData in geeseToSpawnList)
            {
                SplineAnimate splineAnimate = new SplineAnimate();
                if (GameManager.Instance.currentBiome == gooseData.biome)
                {
                    GameObject gooseToSpawn = (spawnWarriorGoose) ? gooseData.gooseWarriorPrefab : gooseData.gooseRangerPrefab;
                    /*NavMeshAgent navMeshAgent =*/ gooseToSpawn.GetComponent<NavMeshAgent>().enabled = false;
                    gooseToSpawn.GetComponent<BehaviorGraphAgent>().enabled = false;
                    //navMeshAgent.enabled = false;
                    EnemyDefinition enemyDefinition = (spawnWarriorGoose) ? gooseData.gooseWarriorDefinition : gooseData.gooseRangerDefinition;
                    geeseList.Add(EnemyManager.Instance.SpawnEnemy(gooseToSpawn, enemyDefinition, new Vector3(0, 50, 0), Quaternion.identity));
                    splineAnimate = geeseList[^1].GetComponent<SplineAnimate>();
                    splineAnimate.Container = geeseSpawnSpline[i];
                    ACTIVATION_DELAY = splineAnimate.Duration;
                    splineAnimate.Play();
                    
                    
                }
            }
            spawnWarriorGoose = !spawnWarriorGoose;
        }
        StartCoroutine(EnableAfterAnim());
    }
    private IEnumerator Shake()
    {
        Vector3 OGPOS = transform.localPosition;
        float time = 0f;
        while (time < SHAKE_DURATION)
        {
            transform.localPosition = OGPOS + (Random.insideUnitSphere * SHAKE_AMOUNT);
            time += Time.deltaTime;
            yield return null; 
        }
        transform.localPosition = OGPOS;
    }
    private IEnumerator EnableAfterAnim()
    {
        float time = 0f;
        while (time < ACTIVATION_DELAY+0.1f)
        {
            time += Time.deltaTime;
            yield return null;
        }
        foreach (var goose in geeseList)
        {
            goose.GetComponent<NavMeshAgent>().enabled = true;
            goose.GetComponent<BehaviorGraphAgent>().enabled = true;
            goose.GetComponent<EnemyObject>().honkEntity.HomeLocation = transform.position;
        } 
    }
}