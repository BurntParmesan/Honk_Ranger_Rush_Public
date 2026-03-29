// File created: 02/12/2025:
// Author: Thomas Rozon
// This script is responsible for the movement of GroundItems
//
// Ver 0.01: 02/12/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.01: 03/02/2025: Filipe Botelho
// + added SetAuraColor() to change the color of the effect based on rarity
//
// Ver. 0.02: 02/09/2026: Michael Vogl
// + Now attempts to intiialize an object if it is dropped. This assumes the "isDropped" flag is properly set when thrown or spawned
//
// Ver 0.03: 03/02/2025: Filipe Botelho
// + added SetAuraColor() to change the color of the effect based on
// 
// Ver 0.04: 13/02/2025: Filipe Botelho
// + added RequireComponent
// + added logic to apply aura effect without moving the object

// Ver 0.05: 13/02/2026: Felix Turgeon
// -removed usings that broke build
//
// Ver 0.06: 28/03/2026: Filipe Botelho
// -removed isDropped check in Start function to fix issue with spawing items in the game and the UI showing 0 stats

using System.Collections.Generic;
using UnityEngine;
using InstanceTools;
using UnityEngine.VFX;

[RequireComponent(typeof(VisualEffect))]
public class GroundItem : MonoBehaviour
{
    //Pickup movement
    public bool isDropped;
    [SerializeField] bool forcedAura;
    [SerializeField] Color forcedAuraColor;
    [SerializeField] bool forceNoMovement;
    [SerializeField] float auraScale = .1f;
    private bool auraColorIsSet = false;
    private float startingYPos = 0.0f;
    private float pickupSpeed = 2.0f;
    private float pickupVariance = 0.5f;
    private float yIncrease = 1.0f;
    private float rotationSpeed = 75.0f;
    private float timeOffset = 0.0f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HonkObject myObject = gameObject.GetComponent<HonkObject>();

        //if (!isDropped)
        //{

        //    if ((WeaponObject)myObject)
        //    {
        //        ((WeaponObject)myObject).Init(SharedTools.CreateWeaponInstance((WeaponDefinition)myObject._InitDefinition));
        //    }
        //    else if ((ItemObject)myObject)
        //    {
        //        ((ItemObject)myObject).Init(SharedTools.CreateItemInstance((ItemDefinition)myObject._InitDefinition));
        //    }
        //    else if ((BuffObject)myObject)
        //    {
        //        ((BuffObject)myObject).Init(SharedTools.CreateBuffInstance((BuffDefinition)myObject._InitDefinition));
        //    }
        //    else
        //    {
        //        //Damn...
        //        Debug.LogWarning("[GroundItem + " + gameObject.name + "]: Could not initialize this object as a WeaponObject, ItemObject or BuffObject.");
        //    }
        //}

        startingYPos = transform.position.y + yIncrease;
        timeOffset = Random.Range(0, 1000) / 1000.0f;
    }

    private void FixedUpdate()
    {
        if (isDropped && forceNoMovement == false)
        {
            if (!auraColorIsSet) auraColorIsSet = SetAuraColor();
            //Sin movement and rotation for the pickup          
            Vector3 pos = GetComponentInChildren<MeshFilter>().gameObject.transform.position;
            pos.y = Mathf.Sin(pickupSpeed * (Time.time + timeOffset)) * pickupVariance + startingYPos;
            GetComponentInChildren<MeshFilter>().gameObject.transform.position = pos;

            Vector3 rot = GetComponentInChildren<MeshFilter>().gameObject.transform.rotation.eulerAngles;
            rot.y += Time.fixedDeltaTime * rotationSpeed;
            GetComponentInChildren<MeshFilter>().gameObject.transform.rotation = Quaternion.Euler(rot);
        }
        else if(isDropped)
        {
            if (!auraColorIsSet)auraColorIsSet = SetAuraColor();
        }
    }

    bool SetAuraColor()
    {
        if (TryGetComponent<VisualEffect>(out VisualEffect visualEffect))
        {
            if (visualEffect.visualEffectAsset.name.Contains("VFX_GroundItem"))
            {
                visualEffect.SendEvent("OnStart");
                if (forcedAura)
                {
                    visualEffect.SetVector4("AuraColor", forcedAuraColor);
                }
                else
                {
                    if (TryGetComponent<ItemObject>(out ItemObject itemobject))
                    {
                        List<int> rgbColorVals = new List<int>();
                        //parse enum to a rgb color val
                        string rgbColorStr = ((int)(itemobject.honkEntity.itemRarity)).ToString("000");
                        foreach (char digit in rgbColorStr)
                        {
                            rgbColorVals.Add(int.Parse(digit.ToString()));
                        }
                        visualEffect.SetVector4("AuraColor", new Vector4(rgbColorVals[0], rgbColorVals[1], rgbColorVals[2], 1));
                    }
                    else
                    {
                        visualEffect.SetVector4("AuraColor", forcedAuraColor);//default
                    }
                }
                visualEffect.SetFloat("ScaleMulti", auraScale);
                return true;
            }
        }
        return false;
    }
}
