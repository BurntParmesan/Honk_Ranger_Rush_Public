using PrimordialInterfaces;
using UnityEngine;
using UnityEngine.UIElements;
using static PrimordialInterfaces.IInteractable;
public class RecyclingBin : MonoBehaviour, IInteractable
{
    IInteractable.STitleAndBodyTextForUI titleAndBody = new IInteractable.STitleAndBodyTextForUI();
    [HideInInspector] public int amountOfXPToGive { get; private set; } = 5;

    GameUIController gameUIController;
    public InventorySlot CompactorSlot_0 = new InventorySlot(1);
    Label XPlabel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetTitleAndBodyText();
        amountOfXPToGive *= Mathf.Clamp(ProgressionManager.Instance.currentProgressionLevel, 1, int.MaxValue);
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
            CompactorSlot_0.RemoveItem();
            gameUIController.ItemSlot_0.style.backgroundColor = gameUIController.ItemSlotDefaultColor;
            gameUIController.BuildWeaponCompactorSlots(gameUIController.RecyclingBinContainer, CompactorSlot_0);
            GameManager.Instance.PlayerInstance.ReceiveXP(amountOfXPToGive);
            XPlabel.text = amountOfXPToGive + " XP";   
            XPlabel.AddToClassList("XPAnim_" + Random.Range(0, 2));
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
}