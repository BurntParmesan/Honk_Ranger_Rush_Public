using PrimordialInterfaces;
using System.Collections;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using System.Linq;
using UnityEngine.VFX;
using NUnit.Framework;
// File Created: 26/02/13
// Author: Filipe Botelho
// This file will handle the goose shrine and the geese they spawn

// Ver 0.0.1 13/03/2026: Daniel Azevedo
// + Added fracturing

// Ver 0.0.2 18/03/2026: Daniel Azevedo
// + Updated fracturing to no longer be triggered by collision it just happens

// Ver 0.0.3 04/04/2026: Thomas Rozon
// + Goose prefabs are no longer being modified, only the spawned goose

public class ShrineTrigger : MonoBehaviour, IHealth, IInteractable
{
    //used to spawn the geese matching the current biome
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

    public GameObject meshObject;

    IInteractable.STitleAndBodyTextForUI tileBodyText = new IInteractable.STitleAndBodyTextForUI(); //used for tool tip UI

    const int NUMB_OF_HITS_TO_BREAK = 3;
    const float SHAKE_DURATION = 0.5f;
    const float SHAKE_AMOUNT = 0.1f;

    Fracture fracture;

    List<GameObject> geeseList = new List<GameObject>();
    float ACTIVATION_DELAY = 1f;
    int currentHitCount = 0;
    bool shrineActive = false;
    bool rewardDroped = false;
    void Start()
    {
        SetTitleAndBodyText();
        Transform gooseShrine = transform.Find("GooseShrineBody");
        if (gooseShrine != null)
        {
            fracture = gooseShrine.GetComponent<Fracture>();
        }
    }
    void Update()
    {
        //ounce all geese is gone, spawn reward infront of player
        if (!rewardDroped && shrineActive)
        {
            if (geeseList.Count == 0)
                return;

            foreach (GameObject goose in geeseList)
            {
                if (goose == null) continue;

                EnemyObject goo = goose.GetComponent<EnemyObject>();

                if (goo != null)
                {
                    if (goo.honkEntity.GetHealth() > 0)
                        return;
                }
            }
            rewardDroped = true;
            GameManager.Instance.GetPlayer.playerUI.ShowAblilityRewardScreen();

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
                fracture.CauseFracture();
                DisableOutline();
            }

            GameObject[] fragments = GameObject.FindGameObjectsWithTag("Fracture");
            foreach (GameObject fragment in fragments)
            {
                fragment.layer = 15;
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

        GetComponentInParent<VisualEffect>().Stop();

        //push top part off pillar
        Rigidbody gooseShrineBody = GetComponentInChildren<Rigidbody>();
        //apply force in that direction
        if (gooseShrineBody != null)
        {
            gooseShrineBody.constraints = RigidbodyConstraints.None;
            Vector3 attackOriginPos = newAttack.attackOrigin.weaponHolder.honkObject.gameObject.transform.position;
            Vector3 receiverPos = gameObject.transform.position;
            Vector3 forceDir = (receiverPos - attackOriginPos).normalized;
            gooseShrineBody.AddForce(forceDir * (newAttack.attackKnockback * 10), ForceMode.Impulse);
        }
        //spawn geese, cycle between warrior and ranger
        bool spawnWarriorGoose = true;
        geeseList.Clear();
        for (int i = 0; i < geeseSpawnSpline.Count; i++)
        {
            foreach (var gooseData in geeseToSpawnList)
            {
                SplineAnimate splineAnimate = new SplineAnimate();
                if (GameManager.Instance.currentBiome == gooseData.biome)
                {
                    GameObject gooseToSpawn = (spawnWarriorGoose) ? gooseData.gooseWarriorPrefab : gooseData.gooseRangerPrefab;
                    EnemyDefinition enemyDefinition = (spawnWarriorGoose) ? gooseData.gooseWarriorDefinition : gooseData.gooseRangerDefinition;
                    GameObject goose = EnemyManager.Instance.SpawnEnemy(gooseToSpawn, enemyDefinition, new Vector3(0, 50, 0), Quaternion.identity);
                    goose.GetComponent<NavMeshAgent>().enabled = false;
                    goose.GetComponent<BehaviorGraphAgent>().enabled = false;
                    goose.GetComponent<BoxCollider>().enabled = false;
                    geeseList.Add(goose);
                    splineAnimate = geeseList[^1].GetComponent<SplineAnimate>();
                    splineAnimate.Container = geeseSpawnSpline[i];
                    ACTIVATION_DELAY = splineAnimate.Duration;
                    splineAnimate.Play();
                }
            }
            spawnWarriorGoose = !spawnWarriorGoose;
        }
        shrineActive = true;
        StartCoroutine(EnableAfterAnim());
    }

    private void DisableOutline()
    {
        meshObject.gameObject.SetActive(false);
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
    //Start Agent and Behavior after landing on the ground
    private IEnumerator EnableAfterAnim()
    {
        float time = 0f;
        while (time < ACTIVATION_DELAY + 0.1f)
        {
            time += Time.deltaTime;
            yield return null;
        }
        foreach (var goose in geeseList)
        {
            goose.GetComponent<BoxCollider>().enabled = true;
            goose.GetComponent<NavMeshAgent>().enabled = true;
            goose.GetComponent<BehaviorGraphAgent>().enabled = true;
            goose.GetComponent<EnemyObject>().honkEntity.HomeLocation = transform.position;
        }
    }

    public void SetTitleAndBodyText(IInteractable.STitleAndBodyTextForUI titleAndBody = default)
    {
        this.tileBodyText.title = (titleAndBody.title == default || titleAndBody.title == null) ? "Goose Shrine" : titleAndBody.title;
        this.tileBodyText.body = (titleAndBody.body == default || titleAndBody.body == null) ? "Attack the shrine to break, Geese may throw hands" : titleAndBody.body;
    }

    public IInteractable.STitleAndBodyTextForUI GetTitleAndBodyText()
    {
        return this.tileBodyText;
    }

    public void Interact(GameObject interactor = null)
    {

    }

    public bool DisplayInteractBind()
    {
        return false;
    }
}