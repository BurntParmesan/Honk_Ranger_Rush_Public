using PrimordialInterfaces;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;
using static PrimordialInterfaces.IInteractable;
// File Created: 26/02/16
// Author: Filipe Botelho
// This file will handle the weapon compactor logic.
// it uses the GameUIController to create an inventory panel and 2 slots
// moving 2 items moved from the inventory to the slots and clicking the compact button still spawn a new
// weapon based on the current progresssion.

// Ver 0.0.1: 02/27/2025: Daniel Azevedo
// + Added tutorial support
public class WeaponCompactor : MonoBehaviour, IInteractable
{
    GameUIController gameUIController;
    const float SHAKE_DURATION = 1f;
    const float SHAKE_AMOUNT = 0.1f;
    float ACTIVATION_DELAY = 1f; //delay before ground item effect, it will use the spline animation duration

    IInteractable.STitleAndBodyTextForUI tileBodyText = new IInteractable.STitleAndBodyTextForUI(); //used for tool tip UI

    [SerializeField] EnemyDropTable enemyDropTable; //what items can spawn
    WeaponObject spawnedWeapons;

    InventorySlot CompactorSlot_0 = new InventorySlot(1);
    InventorySlot CompactorSlot_1 = new InventorySlot(1);

    bool compactorIsActive = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetTitleAndBodyText();
    }
    public IInteractable.STitleAndBodyTextForUI GetTitleAndBodyText()
    {
        return tileBodyText;
    }
    public void Interact(GameObject interactor = null)
    {
        if (compactorIsActive)
        {
            return;
        }
        CompactorSlot_0.maxStack = 1;
        CompactorSlot_1.maxStack = 1;
        gameUIController = GameManager.Instance.UI;
        gameUIController.BuildInventoryGrid(gameUIController.WeaponCompactorContainer);
        gameUIController.BuildWeaponCompactorSlots(gameUIController.WeaponCompactorContainer, CompactorSlot_0, CompactorSlot_1);
        gameUIController.WeaponCompactorContainer.AddToClassList("Active");
        gameUIController.WeaponCompactorContainer.RemoveFromClassList("Inactive");
        gameUIController.WeaponCompactorContainer.Q<Button>("CompactBnt").RegisterCallback<ClickEvent>(evt => CheckIfCompactorIsFull());
        gameUIController.WeaponCompactorContainer.Q("CloseBtn").RegisterCallback<ClickEvent>(env => CloseWeaponCompactorUI());

        if (GameManager.Instance.inTutorial)
        {
            TutorialManager.Instance.CompleteTutorial(TutorialManager.ETutorialType.TrashCompactor);
        }
    }
    public void SetTitleAndBodyText(IInteractable.STitleAndBodyTextForUI titleAndBody = new STitleAndBodyTextForUI())
    {
        this.tileBodyText.title = (titleAndBody.title == default || titleAndBody.title == null) ? "Weapon Compactor" : titleAndBody.title;
        this.tileBodyText.body = (titleAndBody.body == default || titleAndBody.body == null) ? "Compact 2 weapons into something new! How does this work? SCIENCE!" : titleAndBody.body;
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
                            break;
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
            gameUIController.ItemSlot_1.style.backgroundColor = gameUIController.ItemSlotDefaultColor;
            gameUIController.ItemSlot_0.style.backgroundColor = gameUIController.ItemSlotDefaultColor;
            StartCoroutine(Shake());
        }
        else if (CompactorSlot_0.isOccupied())
        {
            gameUIController.ItemSlot_1.style.backgroundColor = Color.red;
            gameUIController.ItemSlot_0.style.backgroundColor = gameUIController.ItemSlotDefaultColor;
        }
        else if (CompactorSlot_1.isOccupied())
        {
            gameUIController.ItemSlot_0.style.backgroundColor = Color.red;
            gameUIController.ItemSlot_1.style.backgroundColor = gameUIController.ItemSlotDefaultColor;
        }
        else
        {
            gameUIController.ItemSlot_1.style.backgroundColor = Color.red;
            gameUIController.ItemSlot_0.style.backgroundColor = Color.red;
        }
    }
    void CloseWeaponCompactorUI()
    {
        //FOR TESTING
        //StartCoroutine(Shake());

        gameUIController.ItemSlot_1.style.backgroundColor = gameUIController.ItemSlotDefaultColor;
        gameUIController.ItemSlot_0.style.backgroundColor = gameUIController.ItemSlotDefaultColor;
        gameUIController.WeaponCompactorContainer.AddToClassList("Inactive");
        gameUIController.WeaponCompactorContainer.RemoveFromClassList("Active");
    }
    //Delete items in slots, get a weapon from PickWeaponFromDropTable(), use the progression manager to spawn the weapon and attack the new weapon to the spline to animate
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
    //Activate Ground Item effect after spling animation
    private IEnumerator EnableAfterAnim()
    {
        float time = 0f;
        while (time < ACTIVATION_DELAY + .7f)
        {
            time += Time.deltaTime;
            yield return null;
        }
        compactorIsActive = false;
        if (spawnedWeapons != null && spawnedWeapons.TryGetComponent<GroundItem>(out GroundItem groundItem))
        {
            groundItem.isDropped = true;
        }
    }

    public bool DisplayInteractBind()
    {
        return true;
    }
}