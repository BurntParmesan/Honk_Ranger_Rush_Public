using ItemsGeneric;
using PrimordialInterfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static PrimordialInterfaces.IInteractable;
using Random = UnityEngine.Random;
// File Created: 26/02/16
// Author: Filipe Botelho
// This file will handle the Recycling Bin logic.
// it uses the GameUIController to create an inventory panel and 1 slot
// moving 1 items moved from the inventory to the slot and clicking the recycle button will delete the item and give
// XP to the player based on rarity and progression.
public class RecyclingBin : MonoBehaviour, IInteractable
{
    IInteractable.STitleAndBodyTextForUI titleAndBody = new IInteractable.STitleAndBodyTextForUI();//used for tool tip UI
    Dictionary<EItemRarity, int> amountOfXPToGiveList = new Dictionary<EItemRarity, int>();//how much XP should each rarity give
    GameUIController gameUIController;
    public InventorySlot CompactorSlot_0 = new InventorySlot(1);
    Label XPlabel;//label to show how much XP was given
    float animTime = 1.5f;//duration of XPlebel animation
    float currentTimer = 0;//used to reset XPlabel animation
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetTitleAndBodyText();
        SetupWeaponXP();
    }
    public STitleAndBodyTextForUI GetTitleAndBodyText()
    {
        return this.titleAndBody;
    }
    public void Interact(GameObject interactor = null)
    {
        CompactorSlot_0.maxStack = 1;
        gameUIController = GameManager.Instance.UI;
        gameUIController.BuildInventoryGrid(gameUIController.RecyclingBinContainer);
        gameUIController.BuildWeaponCompactorSlots(gameUIController.RecyclingBinContainer,CompactorSlot_0);
        gameUIController.RecyclingBinContainer.AddToClassList("Active");
        gameUIController.RecyclingBinContainer.RemoveFromClassList("Inactive");
        gameUIController.RecyclingBinContainer.Q<Button>("CompactBnt").RegisterCallback<ClickEvent>(evt => RecyleItem());
        gameUIController.RecyclingBinContainer.Q("CloseBtn").RegisterCallback<ClickEvent>(env => CloseUI());
        XPlabel = gameUIController.RecyclingBinContainer.Q<Label>("XPAmountText");

        if (GameManager.Instance.inTutorial)
        {
            TutorialManager.Instance.CompleteTutorial(TutorialManager.ETutorialType.Recycling);
        }
    }
    public void SetTitleAndBodyText(STitleAndBodyTextForUI titleAndBody = new STitleAndBodyTextForUI())
    {
        this.titleAndBody.title = (titleAndBody.title == default || titleAndBody.title == null) ? "Recycling Bin" : titleAndBody.title;
        this.titleAndBody.body = (titleAndBody.body == default || titleAndBody.body == null) ? "Recycle Items, It's a great experience!" : titleAndBody.body;
    }
    void RecyleItem()
    {
        if (CompactorSlot_0.isOccupied())
        {
            currentTimer = 0;
            int amountOfXPToGive = amountOfXPToGiveList[CompactorSlot_0.StoredItem().itemRarity];
            GameManager.Instance.PlayerInstance.ReceiveXP(amountOfXPToGive);
            CompactorSlot_0.RemoveItem();
            gameUIController.ItemSlot_0.style.backgroundColor = gameUIController.ItemSlotDefaultColor;
            gameUIController.BuildWeaponCompactorSlots(gameUIController.RecyclingBinContainer, CompactorSlot_0);
            XPlabel.text = amountOfXPToGive + " XP";   
            XPlabel.AddToClassList("XPAnim_" + Random.Range(0, 2));
            StartCoroutine(ResetAfterAnim());
        }
        else
        {
            gameUIController.ItemSlot_0.style.backgroundColor = Color.red;
        }
    }
    void CloseUI()
    {
        for (int i = 0; i < 2; i++)
        {
            XPlabel.RemoveFromClassList("XPAnim_" + i);
        }
        gameUIController.ItemSlot_0.style.backgroundColor = gameUIController.ItemSlotDefaultColor;
        gameUIController.RecyclingBinContainer.AddToClassList("Inactive");
        gameUIController.RecyclingBinContainer.RemoveFromClassList("Active");
    }
    private IEnumerator ResetAfterAnim()
    {
        while (currentTimer < animTime)
        {
            currentTimer += Time.deltaTime;
            yield return null;
        }
        for (int i = 0; i < 2; i++)
        {
            XPlabel.RemoveFromClassList("XPAnim_" + i);
        }
    }
    void SetupWeaponXP()
    {
        amountOfXPToGiveList.Clear();
        foreach (EItemRarity rarity in Enum.GetValues(typeof(EItemRarity)))
        {
            int baseXP = 0;
            switch (rarity)
            {
                case EItemRarity.MAX:
                case EItemRarity.None:
                case EItemRarity.Common:
                    baseXP = 5;
                    break;
                case EItemRarity.Uncommon:
                    baseXP = 10;
                    break;
                case EItemRarity.Rare:
                    baseXP = 15;
                    break;
                case EItemRarity.Epic:
                    baseXP = 20;
                    break;
                case EItemRarity.Legendary:
                    baseXP = 25;
                    break;
                default:
                    break;
            }
            int progressionLevelXP = Mathf.Clamp(ProgressionManager.Instance.currentProgressionLevel, 1, int.MaxValue);
            amountOfXPToGiveList.Add(rarity, baseXP * progressionLevelXP);
        }
    }

    public bool DisplayInteractBind()
    {
        return true;
    }
}