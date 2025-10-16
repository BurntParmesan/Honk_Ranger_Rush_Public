using UnityEngine;
using System;
using Unity.VisualScripting;
using ItemInterfaces;

// File Created: 15/10/2025
// Author: Felix Turgeon
// Item instance subclass with functionality unique to consumables 


[System.Serializable]
public class ConsumableInstance : ItemInstance
{
    // the value that the consumable affects
    public enum E_ConsumableType
    { 
        unknown = 0,
        Health = 1,
        Stamina = 2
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
        ItemType = E_ItemType.consumable;
        this.consumableDefinition = consumableDefinition;
    }

    public override void Use(object target = null)
    {
        if (target == null)
            return;

        switch (consumableDefinition.consumableType)
        {
            case E_ConsumableType.Health:
                //target.Heal(consumableDefinition.consumableValue);
                //GetComponents<MonoBehaviour>().OfType<IHealth>()?.First()

                if (target is IHealth)
                {
                    ((IHealth)target).Heal(consumableDefinition.consumableValue);
                    Debug.Log("Get healed " + target.GetType().Name);
                }
                else
                {
                    Debug.Log("Not an IHealth thing!!!" +  target.GetType());
                }

                    //IHealth healthVar = Owner.GetComponents<MonoBehaviour>().OfType<IHealth>()?.First();
                    //Owner.
                    //    healthVar.Heal(consumableDefinition.consumableValue);
                    //
                    break;
            case E_ConsumableType.Stamina:
                Debug.LogWarning("Stamina consumable used, but ConsumableInstance hasn't been configured for that yet!");

                break;
            default:
                Debug.LogError("Consumable used, but has no consumableType set in definition!");
                break;

        }
    }
}
