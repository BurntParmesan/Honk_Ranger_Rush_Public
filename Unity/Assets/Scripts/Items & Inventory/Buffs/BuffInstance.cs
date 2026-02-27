// File Created: 24/11/2025
// Author: Daniel Azevedo
// A script representing a buff pickup which exists in the world
//
// Ver. 0.01: 24/11/2025: Daniel Azevedo
// +Creating the class
//
// Ver. 0.02: 22/02/2026: Felix Turgeon
// +Added call to scoreboard manager

using StatList;
using System.Collections.Generic;
using UnityEngine;

public class BuffInstance : ItemInstance
{
    public BuffDefinition buffDefinition;
    private Dictionary<EStats, int> buffValue = new Dictionary<EStats, int>();

    //Item instance functions
    public new BuffDefinition myDefinition
    {
        get => (BuffDefinition)base.myDefinition;
        set => base.myDefinition = value;
    }
    override public ItemObject Spawn(bool dropped = true)
    {
        BuffObject newBuffObject = GameObject.Instantiate(myDefinition.prefab).GetComponent<BuffObject>();

        newBuffObject.Init(this);

        newBuffObject.honkEntity = this;
        this.honkObject = newBuffObject;

        isDropped = dropped;

        return newBuffObject;
    }

    public BuffInstance(BuffDefinition definition) : base(definition)
    {
        Init(definition);
    }

    public void Init(BuffDefinition definition)
    {
        base.Init(definition);

        itemType = ItemsGeneric.EItemType.Buff;
        this.buffDefinition = definition;

        if (buffDefinition)
        {
            foreach (BuffInitalization buff in buffDefinition.buffInitalizations)
            {
                buffValue.Add(buff.statToBuff, buff.buffAmount);
            }
        }
    }

    public override ItemInstance Data()
    {
        return new BuffInstance(this.myDefinition as BuffDefinition)
        {
            buffDefinition = this.buffDefinition,
            buffValue = this.buffValue,
        };
    }

    //Buff specific functions
    public void OnBuffPickUp(PlayerInstance player)
    {
        StatBuffs statBuffs = new StatBuffs();
        statBuffs.buffList = buffValue;
        player.AddBuff(statBuffs);
        ScorekeeperManager.Instance.AddToScoreHandler("buffsCollected", 1);

    }
}
