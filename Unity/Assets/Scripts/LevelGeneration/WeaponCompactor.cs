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

public class WeaponCompactor : MonoBehaviour, IInteractable
{
    private UIDocument WeaponCompactorUIDoc;
    GameUIController gameUIController;
    VisualElement WeaponCompactorUICont;
    int NumInventoryRows = 3;
    int NumInventorySlotsPerRow = 3;
    public InventorySlot SelectedItem;
    VisualElement SlotA;
    VisualElement SlotB;
   
    //Inventory Configuration
    VisualTreeAsset InventorySlotUXML;
    VisualTreeAsset InventoryItemUXML;
    [HideInInspector] public Length inventorySlotHeight;  //The physical size a slot should be, this value is generated automatically, and is only public to be exposed to the ui document
    [HideInInspector] public Length inventorySlotWidth;  //The physical size a slot should be, this value is generated automatically, and is only public to be exposed to the ui document
    const float SHAKE_DURATION = 1f;
    const float SHAKE_AMOUNT = 0.1f;
    float ACTIVATION_DELAY = 1f;
    IInteractable.STitleAndBodyTextForUI tileBodyText = new IInteractable.STitleAndBodyTextForUI();
    [SerializeField] EnemyDropTable enemyDropTable;
    WeaponObject spawnedWeapons;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        WeaponCompactorUIDoc = GetComponent<UIDocument>();
        SetTitleAndBodyText(new IInteractable.STitleAndBodyTextForUI());
        
        WeaponCompactorUICont = WeaponCompactorUIDoc.rootVisualElement.Q("WeaponCompactorContainer");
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
        gameUIController = FindAnyObjectByType(typeof(GameUIController)) as GameUIController;
        NumInventoryRows = gameUIController.NumInventoryRows;
        NumInventorySlotsPerRow = gameUIController.NumInventorySlotsPerRow;
        InventorySlotUXML = gameUIController.InventorySlotUXML;
        InventoryItemUXML = gameUIController.InventoryItemUXML;
        BuildInventoryGrid();
        WeaponCompactorUICont.AddToClassList("Active");
        WeaponCompactorUICont.RemoveFromClassList("Inactive");
        WeaponCompactorUICont.Q<Button>("CompactBnt").RegisterCallback<ClickEvent>(evt=>StartCoroutine(Shake()));   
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
    //creates the inventory ui grid, and assigns the players inventory to it.
    void BuildInventoryGrid()
    {
        bool slotFocused = false;
        //get container
        var InventoryGrid = WeaponCompactorUIDoc.rootVisualElement.Q("InventoryGrid");
        InventoryGrid.Clear();
        //loop to create row
        for (int i = 0; i < NumInventoryRows; i++)
        {
            //loop inside to fill row
            for (int j = 0; j < NumInventorySlotsPerRow; j++)
            {
                int gridPos = i * NumInventorySlotsPerRow + j;
                var slot = InventorySlotUXML.Instantiate().Q("InventorySlot");

                //the slot's data source is set to the controller, but the child of the slot is set to the item
                //this is a small workaround to get the slots to scale properly based on how many you want per row
                //you can't assign them a size at creation, but you can bind that size to a variable, for some reason
                //-Felix Turgeon
                slot.dataSource = this;
                if (GameManager.Instance.PlayerInstance.inventory.InventorySize > gridPos && GameManager.Instance.PlayerInstance.inventory.Contents.Count > gridPos)
                {
                    var inventorySlot = GameManager.Instance.PlayerInstance.inventory.Contents.ElementAt(gridPos);
                    slot.Q("Background").dataSource = inventorySlot;

                    var slotItem = InventoryItemUXML.Instantiate().Q("InventoryItem");
                    slotItem.dataSource = this;
                    slotItem.Q("ItemIcon").dataSource = inventorySlot.StoredItem();
                    slot.Q("Background").Add(slotItem);
                    InventoryGrid.Add(slot);

                    //DragAndDropInventoryManipulator manipulator = new(slotItem, this, false);
                    slotItem.RegisterCallback<PointerDownEvent>(delegate
                    {
                        SetSelectedItem(inventorySlot, false);
                    });
                    //handling controller input
                    slot.RegisterCallback<FocusEvent>(delegate
                    {
                        Debug.Log("Slot focused");
                        SetSelectedItem(inventorySlot, false);
                    });
                    slot.RegisterCallback<NavigationSubmitEvent>(delegate
                    {
                        Debug.Log("Slot selected");
                        SetSelectedItem(inventorySlot, false);

                    });

                    if (PlayerInputManager.Instance.controllerType == ControllerType.Controller && inventorySlot == SelectedItem)
                    {
                        slot.Focus();
                        slotFocused = true;
                    }
                }
                else
                {
                    InventoryGrid.Add(slot);
                }
            }
        }
        //Setting the size of the slots based on desired configuration
        //Casting them to ints is INTentional, as it cuts off the fractionals
        //-FT
        float widthRatio = 1.0f / NumInventorySlotsPerRow;
        float widthPct = (int)Mathf.Lerp(0, 100, widthRatio);
        inventorySlotWidth = Length.Percent(widthPct);

        float heightRatio = 1.0f / NumInventoryRows;
        float heightPct = (int)Mathf.Lerp(0, 100, heightRatio);
        inventorySlotHeight = Length.Percent(heightPct);
    }
    //Sets the selected item in the inventory screen
    void SetSelectedItem(InventorySlot slot, bool FromEquipmentSlot)
    {
        if (slot.isOccupied())
        {
            SelectedItem = slot;
        }
        else
        {
            SelectedItem = null;
        }
    }
    private IEnumerator Shake()
    {
        Vector3 OGPOS = transform.localPosition;
        float time = 0f;
        WeaponCompactorUICont.AddToClassList("Inactive");
        WeaponCompactorUICont.RemoveFromClassList("Active");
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
    }
}