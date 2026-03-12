// File created: 11/03/2026:
// Author: Thomas Rozon
// Controls a goose drone spawned by GooseWarriors
//
// Ver 0.01: 23/09/2025: Thomas Rozon
// + Creation of script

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

        inventorySlot.StoreItem(SharedTools.CreateWeaponInstance(hand.GetComponent<Hand>().attack));
        inventorySlot.EquipItem(hand.GetComponent<Hand>());
        (inventorySlot.StoredItem() as WeaponInstance).myHand = hand.GetComponent<Hand>();
        (inventorySlot.StoredItem() as WeaponInstance).DamageData.attackOrigin = (inventorySlot.StoredItem() as WeaponInstance);

        damage = (inventorySlot.StoredItem() as WeaponInstance).DamageData;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnCollisionEnter(UnityEngine.Collision other)
    {       
        HonkObject? hitEntity = null;

        if (other.gameObject.TryGetComponent<HonkObject>(out hitEntity))
        {
            if (hitEntity as PlayerObject || other.collider.CompareTag("Player"))
            {
                hitEntity.honkEntity.ReceiveAttack(damage);
                this.gameObject.GetComponent<BoxCollider>().enabled = false;
            }
        }
    }
}
