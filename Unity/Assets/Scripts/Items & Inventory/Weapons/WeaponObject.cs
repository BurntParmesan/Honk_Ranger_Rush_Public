using UnityEditor;
using UnityEngine;

public class WeaponObject : ItemObject
{
    WeaponInstance weaponInstance;

    public override void Start()
    {
        base.Start();

        weaponInstance.myDefinition = (WeaponDefinition)AssetDatabase.LoadAssetAtPath("Game Data/Item Definitions/Weapon Definitions/HatchetDefinition.asset", typeof(WeaponDefinition));
    }

    public WeaponObject(ItemInstance mySoul) : base(mySoul)
    {
        base.Init(mySoul);
        weaponInstance = (WeaponInstance)mySoul;
    }

    private void OnCollisionEnter(Collision collision)
    {

        // Check if the thing you hit is an entity
        HonkObject otherEntity;
        if (collision.gameObject.TryGetComponent<HonkObject>(out otherEntity))
        {
            if (otherEntity.honkEntity is PlayerInstance)
            {
                weaponInstance.OnHitTarget(otherEntity.honkEntity);
            }
        }
    }
}