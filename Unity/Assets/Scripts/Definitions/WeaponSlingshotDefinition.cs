// File Created: 02/09/2026
// Author: Michael Vogl
// A derivative class for slingshot weapons with special sling-shotting functionality

// Ver 0.0.1: 02/09/2025: Michael Vogl
// + Initial implementaion
// + Added variables to store the line renderer data
// + Created function to compute line renderer position
//
// Ver 0.0.2: 02/20/2025: Michael Vogl
// + Fixed slingshot band transform computation by switching to Transform.TransformPoint
// + Slingshot band now jiggles and wiggles
// + Updated explanitory comments
// + Renamed FireRepeatedly to ChargeAndFire in the slingshot definition 
// - Renamed slingshotCurrentPullPercent to slingshotChargeLevel
// + Added slingshotMaxChargeTime
//
// Ver 0.0.3: 02/23/2025: Michael Vogl
// + Fixed the wiggle and jiggle of the slingshot band and resolved NaN errors
// + Added lineRendererTargets variable to update outside of the function call
// - Removed the Charge function as it is now depricated 
// + Added variables to track HonkObject, HonkDefinition and HonkInstance

using AudioEnums;
using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using AudioEnums;

[CreateAssetMenu(fileName = "WeaponSlingshotDefinition", menuName = "Game Data/Item Definitions/WeaponSlingshot")]
public class WeaponSlingshotDefinition : WeaponDefinition
{
    [Header("Slingshot Configuration")]
    public float lineRendererOffsetX = -0.08f;          //How far left and right the line renderer will appear. Align this to the mesh
    public float lineRendererOffsetY = 0.3f;            //How far up the line renderer will appear. Align this to the mesh
    public float lineRendererMaxZ = 0.3f;               //How far back you can visually pull the slingshot
    public float slingshotChargeSpeed = 1.0f;           //Multiplier for how fast the slingshot will charge. 1 (100%) is the default
    public float slingshotMaxChargeTime = 2.0f;         //The longest a player can hold down the button before they're wasting their time
    public float weaponSprayPercentage = 0.025f;        //Adds inaccuracy

    //Runtime, stuff
    private LineRenderer myLineRenderer;
    private float lineRendererCurrentZ = 0;
    private float slingshotCurrentPullPercent = 0;

    private Vector3 centerVelocity = new Vector3(0,0,0);
    public float bandStrength = 200f;
    public float bandDamping = 10f; 
    private Vector3[] lineRendererTargets = new Vector3[3];
    private Vector3[] lineRendererPositions = new Vector3[3];

    bool isArmed;
    HonkObject honkObject;
    WeaponDefinition myDefinition;
    WeaponInstance myInstance;

    //Yes, we do have some special stuff here
    public override bool OverrideWeaponBehavior()
    {
        return true;
    }

    /* Function to compute line renderer positions
     * -Grabs the transforms of the line renderer
     * -Offsets the position of the left band origin to follow the player's position
     * -Makes the middle of the band bounce
     * -Offsets the position of the right band origin to follow the player's position
     */
    private void ComputelineRendererTargets()
    {
        lineRendererPositions[0] = myLineRenderer.GetPosition(0);
        lineRendererPositions[1] = myLineRenderer.GetPosition(1);
        lineRendererPositions[2] = myLineRenderer.GetPosition(2);
        Transform t = myLineRenderer.transform;

        lineRendererTargets[0] = t.TransformPoint(new Vector3(-lineRendererOffsetX, lineRendererOffsetY, 0));
        
        lineRendererTargets[1] = t.TransformPoint(new Vector3(0, lineRendererOffsetY, lineRendererCurrentZ));
        
        Vector3 middleBandcurrent = lineRendererPositions[1];
        Vector3 middleBandtarget = lineRendererTargets[1];

        Vector3 displacement = middleBandcurrent - middleBandtarget;
        Vector3 springForce = -bandStrength * displacement - bandDamping * centerVelocity;
        centerVelocity += springForce * Time.deltaTime;
        middleBandcurrent += centerVelocity * Time.deltaTime;
    
        lineRendererTargets[1] = middleBandcurrent;

        lineRendererTargets[2] = t.TransformPoint(new Vector3(lineRendererOffsetX, lineRendererOffsetY, 0));
    }

    /* Initializes the slingshot
     * -Find the line renderer
     * -Set up its' positions so it can start updating visually
     */
    public override void OverrideInit(HonkObject honkObject)
    {
        myLineRenderer = honkObject.gameObject.GetComponentInChildren<LineRenderer>();
        centerVelocity = new Vector3(0,0,0);
        ComputelineRendererTargets();
    }

    /* Update the positions of the slingshot lines
     * -Index 0 is the left knot, Index 1 is the center, Index 2 is the right knot
     * -Compute the positions of the line renderers
     * -Set the positino of the edge knots
     * -Lerp the position of the center knot
     */
    public override void OverrideUpdate(HonkObject honkObject)
    {
        ComputelineRendererTargets();

        myLineRenderer.SetPosition(0, lineRendererTargets[0]);
        myLineRenderer.SetPosition(1, lineRendererTargets[1]);

        //myLineRenderer.SetPosition(1, Vector3.Lerp(myLineRenderer.GetPosition(1), lineRendererTargets[1], Time.deltaTime * 10));
        myLineRenderer.SetPosition(2, lineRendererTargets[2]);

        if (!isArmed) return;

        if (PlayerObject.playerObjectInstance.HoldingFire)
        {
        }

        if (PlayerObject.playerObjectInstance.HoldFireReleased)
        {
            slingshotCurrentPullPercent = Mathf.Clamp(slingshotMaxChargeTime / PlayerObject.playerObjectInstance.holdFireTime, 0.0f, 10.0f);
            Debug.Log(slingshotCurrentPullPercent + "%");
            FireSlingshot(honkObject, myDefinition, myInstance);
        }
    }

    //What we're doing instead of the default firing behaviour
    public override void Fire(HonkObject inHonkObject, WeaponDefinition inMyDefinition, WeaponInstance inMyWeaponInstance)
    {
        honkObject = inHonkObject;
        myDefinition = inMyDefinition;
        myInstance = inMyWeaponInstance;
        isArmed = true;
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Weapon, EAudioAction.WeaponSlingshotPull));
    }

    private void FireSlingshot(HonkObject honkObject, WeaponDefinition myDefinition, WeaponInstance myWeaponInstance)
    {
        RangedProjectile firedProjectile = GameObject.Instantiate(
            myDefinition.projectilePrefab,
            (honkObject as WeaponObject).firePosition.position,
            (honkObject as WeaponObject).firePosition.rotation
        ).GetComponent<RangedProjectile>();

        Vector3 projectileDirection = (honkObject as WeaponObject).transform.forward;

        Vector3 bulletSprayVector = new Vector3(Random.Range(-weaponSprayPercentage,weaponSprayPercentage), Random.Range(-weaponSprayPercentage,weaponSprayPercentage), Random.Range(-weaponSprayPercentage,weaponSprayPercentage));

        firedProjectile.Init(myWeaponInstance, (projectileDirection + new Vector3(0, myDefinition.projectileFiringAngle, 0) + bulletSprayVector) * (myDefinition.projectileSpeed * (Mathf.Clamp(PlayerObject.playerObjectInstance.heldFireTime, 0, slingshotMaxChargeTime) / slingshotMaxChargeTime)));
        
        if (myDefinition.projectileFireParticle)
            GameObject.Instantiate(myDefinition.projectileFireParticle, (honkObject as WeaponObject).firePosition.position, (honkObject as WeaponObject).firePosition.rotation);
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Attack));

        slingshotCurrentPullPercent = 0;

        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Weapon, EAudioAction.WeaponSlingshotFire));
    }
}