// File created: 11/03/2026:
// Author: Thomas Rozon
// Controls a goose drone spawned by GooseWarriors
//
// Ver 0.01: 11/03/2026: Thomas Rozon
// + Creation of script
//
// Ver 0.02: 13/03/2026: Thomas Rozon
// + Forgot to Initialize the inventory.
// + Added call to Die() method everywhere
// + Added movement code in 
// + Added ToDie() method
// + Changed ToDie() to a Coroutine

using InstanceTools;
using System.Collections;
using UnityEngine;



public class GooseDrone : MonoBehaviour
{
    DamageData damage;
    InventorySlot inventorySlot;
    [SerializeField]
    GameObject hand;
    public Vector3 target;
    Vector3 startingPosition;
    float timer;
    bool lerpOut = false;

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

        startingPosition = transform.position;
    }

    void Update()
    {
        transform.position = Vector3.Lerp(startingPosition, target, timer / 5.0f);

        if (timer < 5.0f)
        {
            timer += Time.deltaTime * 4.0f;            
        }

        else
        {
            if (!lerpOut)
            {
                lerpOut = true;
                timer = 0.0f;
                Vector3 direction = target - startingPosition;
                direction.Normalize();
                direction *= 20.0f;
                target = startingPosition + direction;
                target.y = 3.0f;
                startingPosition = transform.position;
            }

            else
            {
                GetComponent<EnemyObject>().honkEntity.Die();
                timer = 0.0f;
            }
        }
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
                GetComponentInChildren<SkinnedMeshRenderer>().enabled = false;
                StartCoroutine(ToDie(0.1f));
            }
        }
    }

    IEnumerator ToDie(float t)
    {
        for(timer = 0; timer < t; timer += Time.deltaTime)
        {
            yield return null;
        }

        GetComponent<EnemyObject>().honkEntity.Die();        
    }
}
