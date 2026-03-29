// File Created: 03/25/2026
// Author: Michael Vogl
// Modified version of the throwable weapon for rocks

// Ver 0.0.1: 03/25/2026: 
// +Automatically configures itself based on the biome
// +

using AudioEnums;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

[CreateAssetMenu(fileName = "WeaponRockDefinition", menuName = "Game Data/Item Definitions/WeaponRock")]
public class WeaponRockDefinition : WeaponThrowableDefinition
{
    [Header("Rock Biome Configuration")]
    private GameObject myMesh;
    public List<RangedProjectile> ForestVariants = new List<RangedProjectile>();
    public List<RangedProjectile> TundraVariants = new List<RangedProjectile>();
    public List<RangedProjectile> NormalVariants = new List<RangedProjectile>();

    void ConfigureUsingProjectilePrefab(RangedProjectile projectilePrefab)
    {
        //Find the child mesh of the projectile with the data we want to copy
        GameObject projectileChild = projectilePrefab.gameObject.GetComponentInChildren<MeshRenderer>().gameObject;
    
        //Get the stuff
        Mesh meshToUse = projectileChild.GetComponent<MeshFilter>().sharedMesh;
        Vector3 scaleToUse = projectileChild.transform.localScale;
        Material materialToUse = projectileChild.GetComponent<MeshRenderer>().sharedMaterial;

        //Apply the stuff
        myMesh.GetComponent<MeshRenderer>().sharedMaterial = materialToUse;
        myMesh.GetComponent<MeshFilter>().sharedMesh = meshToUse;
        myMesh.transform.localScale = scaleToUse;
    }

    /* Initializes the rock
     */
    public override void OverrideInit(HonkObject honkObject)
    {
        base.OverrideInit(honkObject);

        myMesh = honkObject.GetComponentInChildren<MeshRenderer>().gameObject;

        switch (GameManager.Instance.currentBiome)
        {
            case EBiome.Forest:
                ConfigureUsingProjectilePrefab(ForestVariants[Random.Range(0,ForestVariants.Count)]);
                break;
            case EBiome.Tundra:
                ConfigureUsingProjectilePrefab(TundraVariants[Random.Range(0,TundraVariants.Count)]);
                break;
            case EBiome.StJohn:
            case EBiome.MAX:
            default:
                ConfigureUsingProjectilePrefab(NormalVariants[Random.Range(0,NormalVariants.Count)]);
                break;
        }
    }
}