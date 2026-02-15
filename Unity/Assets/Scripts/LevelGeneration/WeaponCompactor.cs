using PrimordialInterfaces;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Behavior;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using static PlayerObject;
using UnityEngine.UIElements;
using System;
using Random = UnityEngine.Random;
using UnityEditor.Build;

public class WeaponCompactor : MonoBehaviour, IInteractable
{
    GameUIController gameUIController;
    Button CompactBnt;
    const float SHAKE_DURATION = 1f;
    const float SHAKE_AMOUNT = 0.1f;
    float ACTIVATION_DELAY = 1f;
    IInteractable.STitleAndBodyTextForUI tileBodyText = new IInteractable.STitleAndBodyTextForUI();
    [SerializeField] EnemyDropTable enemyDropTable;
    WeaponObject spawnedWeapons;
    public InventorySlot CompactorSlot_0 = new InventorySlot(1);
    public InventorySlot CompactorSlot_1 = new InventorySlot(1);
    bool compactorIsActive = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetTitleAndBodyText(new IInteractable.STitleAndBodyTextForUI());
    }
    public IInteractable.STitleAndBodyTextForUI GetTitleAndBodyText()
    {
        return tileBodyText;
    }
    public void Interact()
    {
        if (compactorIsActive)
        { 
            return;
        }
        CompactorSlot_0.maxStack = 1;
        CompactorSlot_1.maxStack = 1;
        gameUIController = GameManager.Instance.UI;
        gameUIController.BuildInventoryGrid(gameUIController.GameUI.rootVisualElement.Q("WeaponCompactorContainer"));
        gameUIController.BuildWeaponCompactorSlots(CompactorSlot_0, CompactorSlot_1);
        gameUIController.WeaponCompactorContainer.AddToClassList("Active");
        gameUIController.WeaponCompactorContainer.RemoveFromClassList("Inactive");
        gameUIController.WeaponCompactorContainer.Q<Button>("CompactBnt").RegisterCallback<ClickEvent>(evt=> CheckIfCompactorIsFull());
        gameUIController.WeaponCompactorContainer.Q("CloseBtn").RegisterCallback<ClickEvent>(env => CloseWeaponCompactorUI());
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
    void CheckIfCompactorIsFull()
    {
        if (CompactorSlot_0.isOccupied() && CompactorSlot_1.isOccupied())
        {
            gameUIController.CompactorSlot_1.style.backgroundColor = gameUIController.CompactorSlotDefaultColor;
            gameUIController.CompactorSlot_0.style.backgroundColor = gameUIController.CompactorSlotDefaultColor;
            StartCoroutine(Shake());
        }
        else if (CompactorSlot_0.isOccupied())
        {
            gameUIController.CompactorSlot_1.style.backgroundColor = Color.red;
            gameUIController.CompactorSlot_0.style.backgroundColor = gameUIController.CompactorSlotDefaultColor;
        }
        else if (CompactorSlot_1.isOccupied())
        {
            gameUIController.CompactorSlot_0.style.backgroundColor = Color.red;
            gameUIController.CompactorSlot_1.style.backgroundColor = gameUIController.CompactorSlotDefaultColor;
        }
        else
        {
            gameUIController.CompactorSlot_1.style.backgroundColor = Color.red;
            gameUIController.CompactorSlot_0.style.backgroundColor = Color.red;
        }
    }
    void CloseWeaponCompactorUI()
    {
        //TESTING REMOVE
        //StartCoroutine(Shake());

        gameUIController.CompactorSlot_1.style.backgroundColor = gameUIController.CompactorSlotDefaultColor;
        gameUIController.CompactorSlot_0.style.backgroundColor = gameUIController.CompactorSlotDefaultColor;
        gameUIController.WeaponCompactorContainer.AddToClassList("Inactive");
        gameUIController.WeaponCompactorContainer.RemoveFromClassList("Active");
    }
    private IEnumerator Shake()
    {
        compactorIsActive = true;
        CompactorSlot_0.RemoveItem();
        CompactorSlot_1.RemoveItem();
        Vector3 OGPOS = transform.localPosition;
        float time = 0f;
        gameUIController.WeaponCompactorContainer.AddToClassList("Inactive");
        gameUIController.WeaponCompactorContainer.RemoveFromClassList("Active");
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
        StartCoroutine(EnableAfterAnim());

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
        compactorIsActive = false;
    }
}