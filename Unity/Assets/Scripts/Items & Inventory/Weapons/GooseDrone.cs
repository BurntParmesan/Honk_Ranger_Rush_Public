// File created: 11/03/2026:
// Author: Thomas Rozon
// Controls a goose drone spawned by GooseWarriors
//
// Ver 0.01: 11/03/2026: Thomas Rozon
// + Creation of script
//
// Ver 0.01: 13/03/2026: Thomas Rozon
// + Forgot to Initialize the inventory.
// + Added call to Die() method in LateUpdate()

using InstanceTools;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR;

public class GooseDrone : MonoBehaviour
{
    DamageData damage;
    InventorySlot inventorySlot;
    [SerializeField]
    GameObject hand;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hand.GetComponent<Hand>().honkEntity = GetComponent<EnemyObject>().honkEntity;

        inventorySlot = new InventorySlot(1);

        Hand wHand = hand.GetComponent<Hand>();
        WeaponDefinition wDef = wHand.attack;
        WeaponInstance wInstance = SharedTools.CreateWeaponInstance(wDef);
        inventorySlot.StoreItem(wInstance);
        inventorySlot.EquipItem(hand.GetComponent<Hand>());
        (inventorySlot.StoredItem() as WeaponInstance).myHand = hand.GetComponent<Hand>();
        (inventorySlot.StoredItem() as WeaponInstance).DamageData.attackOrigin = (inventorySlot.StoredItem() as WeaponInstance);

        damage = (inventorySlot.StoredItem() as WeaponInstance).DamageData;
    }

    void Update()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if(GetComponent<EnemyObject>().honkEntity.GetHealth() <= 0)
        {
            GetComponent<EnemyObject>().honkEntity.Die();
        }
    }

    public void OnCollisionEnter(UnityEngine.Collision other)
    {       
        HonkObject? hitEntity = null;

        if (other.gameObject.TryGetComponent<HonkObject>(out hitEntity))
        {
            if (hitEntity as PlayerObject || other.collider.CompareTag("Player"))
            {
                hitEntity.honkEntity.ReceiveAttack(damage);
                Destroy(this.gameObject);
            }
        }
    }
}
