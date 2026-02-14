using PrimordialInterfaces;
using System.Collections;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;

public class WeaponCompactor : MonoBehaviour, IInteractable
{
    const float SHAKE_DURATION = 0.5f;
    const float SHAKE_AMOUNT = 0.1f;
    float ACTIVATION_DELAY = 1f;
    IInteractable.STitleAndBodyTextForUI tileBodyText = new IInteractable.STitleAndBodyTextForUI();
    [SerializeField] EnemyDropTable enemyDropTable;
    WeaponObject spawnedWeapons;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetTitleAndBodyText(new IInteractable.STitleAndBodyTextForUI());
    }

    // Update is called once per frame
    void Update()
    {

    }
    public IInteractable.STitleAndBodyTextForUI GetTitleAndBodyText()
    {
        return tileBodyText;
    }

    public void Interact()
    {
        StartCoroutine(Shake());
        
        StartCoroutine(EnableAfterAnim());
    }

    public void SetTitleAndBodyText(IInteractable.STitleAndBodyTextForUI titleAndBody)
    {
        this.tileBodyText.title = (titleAndBody.title == default || titleAndBody.title == null) ? "Weapon Compactor" : titleAndBody.title;
        this.tileBodyText.body = (titleAndBody.body == default || titleAndBody.body == null) ? "Compact 2 weapons into something new! how does this work? SCIENCE!" : titleAndBody.body;
    }

    WeaponDefinition PickWeaponFromDropTable()
    {
        WeaponDefinition pickedWeapon = null;
        while (pickedWeapon == null)
        {
            foreach (EnemyDropSection section in enemyDropTable.enemyDrops)
            {
                if (UnityEngine.Random.Range(0, 100) <= section.sectionRollChance)
                {
                    int cumalativeDropChance = 0;
                    int randomNum = UnityEngine.Random.Range(0, 100);

                    foreach (EnemyDrop drop in section.possibleDrops)
                    {
                        if (randomNum >= cumalativeDropChance && randomNum <= cumalativeDropChance + drop.dropChance)
                        {
                            pickedWeapon = drop.drop.GetComponent<WeaponObject>()._InitDefinition as WeaponDefinition;
                        }
                        else
                        {
                            cumalativeDropChance += drop.dropChance;
                        }
                    }
                }
            }
        }
        return pickedWeapon;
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
        WeaponDefinition pickedWeapon = PickWeaponFromDropTable();
        spawnedWeapons = ProgressionManager.Instance.ItemSpawner.Spawn(pickedWeapon, 1, transform.position, transform.rotation, false)[0];
        SplineAnimate splineAnim = spawnedWeapons.AddComponent<SplineAnimate>();
        splineAnim.Container = GetComponentInChildren<SplineContainer>();
        splineAnim.Loop = SplineAnimate.LoopMode.Once;
        splineAnim.Play();
        ACTIVATION_DELAY = splineAnim.Duration;
    }
    //Start Agent and Behavior after landing on the ground
    private IEnumerator EnableAfterAnim()
    {
        float time = 0f;
        while (time < ACTIVATION_DELAY + .7f)
        {
            time += Time.deltaTime;
            yield return null;
        }
        if (spawnedWeapons.TryGetComponent<GroundItem>(out GroundItem groundItem))
        {
            groundItem.isDropped = true;
        }
    }
}