using ItemsGeneric;
using PrimordialInterfaces;
using UnityEngine;

// File Created: 15/10/2025
// Author: Felix Turgeon
// Item instance subclass with functionality unique to consumables 

// Ver 0.0.2: 17/10/2025: Felix Turgeon
// +Reworked to fit new Item system

// Ver 0.0.3: 21/10/2025: Felix Turgeon
// +Reworked again! now has Data function
// +Updated use function to fit rework

// Ver 0.0.4: 06/11/2025: Felix Turgeon
// +Added ApplyDifficultyModifiers function to apply difficulty settings to consumable

// Ver 0.0.5: 02/02/2026: Felix Turgeon
// +Added support for stamina consumable

// Ver 0.0.6: 11/02/2026: Filipe B
// +Added GooseScroll to E_ConsumableType

[System.Serializable]
public class ConsumableInstance : ItemInstance
{
    // the value that the consumable affects
    public enum E_ConsumableType
    { 
        unknown = 0,
        Health = 1,
        Stamina = 2,
        GooseScroll
    }

    // consumable definition parameters
    [SerializeField]
    public ConsumableDefinition consumableDefinition;


    //Constructor
    public ConsumableInstance(ConsumableDefinition consumableDefinition) : base(consumableDefinition)
    {
        Init(consumableDefinition);
    }

    public void Init(ConsumableDefinition consumableDefinition)
    {
        base.Init(consumableDefinition);
        itemType = EItemType.Consumable;
        this.consumableDefinition = consumableDefinition;
    }

    public override void Use(GameObject target = null)
    {
        //targets owner if no target is provided
        GameObject internalTarget = target;
        if (internalTarget == null)
        {
            if( Owner == null)
            {
                Debug.LogWarning("No target or owner!! who am I supposed to use this on!!!");
                return;
            }
            else
            {
                internalTarget = Owner;
            }
          
        }
        HonkObject obj = internalTarget.GetComponent<HonkObject>();

        switch (consumableDefinition.consumableType)
        {

            case E_ConsumableType.Health:
                if (obj != null)
                {
                    obj.honkEntity.SetHealth(obj.honkEntity.GetHealth() + (int)(((float)consumableDefinition.consumableValue) * GetConsumableValueModifier()));
                    Debug.Log("Get healed " + obj.GetType().Name);
                }
                else
                {
                    Debug.Log("Not a HonkObject thing!!!" + internalTarget.GetType());
                }
                break;
            case E_ConsumableType.Stamina:
                if (obj != null)
                {
                    obj.honkEntity.entityStats.stamina = Mathf.Clamp((obj.honkEntity.entityStats.stamina + (int)(((float)consumableDefinition.consumableValue) * GetConsumableValueModifier())),0, obj.honkEntity.entityStats.staminaMax);
                    Debug.Log("Get staminaed " + obj.GetType().Name);
                }
                else
                {
                    Debug.Log("Not a HonkObject thing!!!" + internalTarget.GetType());
                }
                break;
            default:
                Debug.LogError("Consumable used, but has no consumableType set in definition!");
                break;

        }
    }
        public override ItemInstance Data()
    {
        return new ConsumableInstance(this.consumableDefinition);
    }

    float GetConsumableValueModifier()
    {
        switch (consumableDefinition.consumableType)
        {
            case E_ConsumableType.Health:
                return (float)GameManager.Instance.DifficultyManager.GetValue<float>("CombatDifficultySettings", "HealthConsumableStrength");
            case E_ConsumableType.Stamina:
                return (float)GameManager.Instance.DifficultyManager.GetValue<float>("CombatDifficultySettings", "StaminaConsumableStrength");
            case E_ConsumableType.unknown:
                return 1.0f;
        }
        return 1.0f;
    } 
}
