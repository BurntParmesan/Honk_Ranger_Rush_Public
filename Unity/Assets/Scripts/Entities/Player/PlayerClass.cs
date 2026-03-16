// File Created: 06/10/2025
// Author: Daniel Azevedo
// A script that has a abstract default class and child classes.
// Each child class contain its own stats, the class name, and class colour

//Ver. 0.0.1: 06/10/2025: F�lix Turgeon
// + Added update and fixedUpdate functions to playerClass
// + Began implementation for Parry ability

// Ver 0.0.2: 10/10/2025: Patrick McLaren
// + Began work on implementing the dash ability in this script

// Ver 0.0.3: 11/10/2025: Patrick McLaren
// + Continued to port over code from PlayerObject to here

// Ver 0.0.4: 13/10/2025: Michael Vogl
// + Updated variable names to support the updates made to EntityStats
// + Tabbed the scriptableClass variables so they're nicely aligned

// Ver 0.0.5: 14/10/2025: Patrick McLaren
// + Continued work on dash- added dash variables over here

// Ver 0.0.6: 15/10/2025: Patrick McLaren
// + Continued work on dash- fixed bug relating to dash timer

// Ver 0.0.7: 20/10/2025: Michael Vogl
// + Added reference to Player and removed GetComponent() in DashAbility
// + Fixed casting and references in the dash class
// + Added playerInstance initialization to constructors

// Ver 0.0.8: 26/10/2025: Michael Vogl
// + Switched classColor to classType

// Ver 0.0.9: 27/10/2025: Daniel Azevedo
// + Added TODO in dash class and lowered cooldown for test
// + Moved all dash stuff into dash class


// Ver 0.0.10: 27/10/2025: Felix Turgeon
// + Moved TriggerParryAttack from PlayerObject to this script
// + Parry checking re-implemented in parry class Update function

// Ver 0.0.11: 27/10/2025: Felix Turgeon
// + Added starting weapon defined in PlayerClassDefinition

// Ver 0.0.12: 01/11/2025: Felix Turgeon
// + added call to parry effect controller in triggerParryAttack
// + made parry knockback a bit less aggressive

// Ver 0.0.13: 06/11/2025: Daniel Azevedo
// + added on ability finish
// + added shield code

// Ver 0.0.14: 05/11/2025: Patrick McLaren
// + Sound Effects now play when ability is used.

// Ver 0.0.15: 08/11/2025: Felix Turgeon
// + Changed health boost to apply to max health instead of regular health// Ver 0.0.16: 26/11/2025: Michael Vogl
// + Removed references to AttackID since it was never actually being used to check for duplicate attacks

// Ver 0.0.16: 05/12/2025: Michael Vogl
// + Added abilityActive bool for all Player Classes
// + Replaced holidngShield with abilityActive
// + Replaced isParryActive with abilityActive
// + Stamina regen is now casted to floats during math as ints were being rounded to 0
// + Stamina no longer regenerates when abilities are active
// + Added a call to drain stamina in the Dash Class

// Ver 0.0.17: 02/27/2025: Daniel Azevedo
// + Merged all classes together
// + Added tutorial support

//Referenced videos/files
//https://www.youtube.com/watch?v=dQw4w9WgXcQ

using AudioEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static TutorialManager;

public class PlayerClass
{
    public string className;

    public PlayerInstance player;

    protected bool parryActive;
    protected bool shieldActive;
    public enum EClassLevel
    {
        Bronze,
        Silver,
        Gold,
        Max,
    }

    public enum EAbilities
    {
        Dash,
        Shield,
    }

    public EClassLevel DashLevel { get { return dashLevel; } }
    private EClassLevel dashLevel = EClassLevel.Bronze;
    public EClassLevel ShieldLevel { get { return shieldLevel; } }
    private EClassLevel shieldLevel = EClassLevel.Bronze;

    //Dash
    public float dashTimerCooldown = 2.0f;

    private int dashStaminaDrain = 20;

    private float dashDistance = 6.0f;
    private float dashTimer = 0.0f;

    //Shield
    private float shieldDefenceRadius = 90;

    private Shield shield;
    private PlayerObject playerObject;

    private LayerMask dashIgnoreMask;
    private Vector3 shieldBackOffset = new Vector3(0, 2.5f, -0.0f);

    public bool ShieldActive { get { return shieldActive; } }

    //Parry
    public bool canParry = false;
    private int parryStaminaDrain = 30;

    public float parryDamageModifier = 0.25f;

    private float parryWindowLength = 0.25f;
    private float parryTimer = 0.0f;
    private float parryCooldownLength = 2.0f;
    private float parryCooldownTimer = 0.0f;

    public PlayerClass(PlayerObject playerObj)
    {
        //Only called once keep player class throughout
        player = playerObj.honkEntity;
        playerObject = playerObj;

        dashIgnoreMask = LayerMask.GetMask("Obstruct");
        dashLevel = EClassLevel.Bronze;
        shieldLevel = EClassLevel.Bronze;

        playerObj.classScript.Init();

        if (!player.playerInventory.slotA.isOccupied())
            player.playerInventory.slotA.StoreItem(new WeaponInstance(playerObject.startingWeapon));
    }

    public void Init(PlayerObject playerObj)
    {
        //Called start of every level
        playerObject = playerObj;
        EquipShield(playerObj);
    }


    public void Update()
    {
        //Shield
        OnShieldActive();
        //Parry
        OnParryActive();
    }

    public void UpgradeAbility(EAbilities abilityType)
    {
        if (abilityType == EAbilities.Dash)
        {
            SetDashUpgrade(IncrementLevel(dashLevel));
        }
        else if (abilityType == EAbilities.Shield)
        {
            SetShieldUpgrade(IncrementLevel(shieldLevel));
        }
    }

    private void SetDashUpgrade(EClassLevel level = EClassLevel.Bronze)
    {
        //if dashLevel == Gold Already give random buff

        dashLevel = level;
        switch (dashLevel)
        {
            case EClassLevel.Bronze:
                dashStaminaDrain = 20;
                break;
            case EClassLevel.Silver:
                dashStaminaDrain = 10;
                break;
            case EClassLevel.Gold:
                dashStaminaDrain = 5;
                break;
            default:
                break;
        }
    }
    public void SetShieldUpgrade(EClassLevel level = EClassLevel.Bronze)
    {
        shieldLevel = level;
        switch (shieldLevel)
        {
            case EClassLevel.Bronze:
                parryDamageModifier = 0.25f;
                shieldDefenceRadius = 90.0f;
                break;
            case EClassLevel.Silver:
                parryDamageModifier = 0.5f;
                shieldDefenceRadius = 135.0f;
                break;
            case EClassLevel.Gold:
                parryDamageModifier = 0.75f;
                shieldDefenceRadius = 180.0f;
                break;
            default:
                break;
        }
    }

    private EClassLevel IncrementLevel(EClassLevel curLevel)
    {
        if (curLevel == EClassLevel.Bronze)
            return EClassLevel.Silver;
        if (curLevel == EClassLevel.Silver)
            return EClassLevel.Gold;

        return EClassLevel.Max;
    }

    private void OnParryActive()
    {
        if (parryActive)
        {
            parryTimer -= Time.deltaTime;
            if (parryTimer <= 0.0f)
            {
                parryActive = false;
                Debug.Log("Parry is over, you can take damage now");
                parryCooldownTimer = parryCooldownLength;
            }
            else
            {
                List<DamageData> damageToRemove = new List<DamageData>();
                if (player.entityStats.activeAttacks != null)
                {
                    foreach (DamageData attack in player.entityStats.activeAttacks)
                    {
                        TriggerParryAttack(attack);
                        damageToRemove.Add(attack);
                    }
                    //reworked how attacks are removed from the list, as they werent being removed beforehand -FT
                    if (damageToRemove.Count > 0)
                    {
                        foreach (DamageData removeMe in damageToRemove)
                        {
                            player.entityStats.RemoveAttack(removeMe);
                        }
                    }
                }
            }
        }
        else
        {
            if (!canParry)
            {
                if (parryCooldownTimer > 0.0f)
                {
                    parryCooldownTimer -= Time.deltaTime;
                }
                else
                {
                    canParry = true;
                }
            }
        }
    }

    private void OnShieldActive()
    {
        if (shieldActive && playerObject != null)
        {
            List<DamageData> damageToRemove = new List<DamageData>();
            if (player.entityStats.activeAttacks != null)
            {
                foreach (DamageData attack in player.entityStats.activeAttacks)
                {
                    GameObject attacker = attack.attackOrigin.weaponHolder.honkObject.gameObject;

                    Vector3 enemyLocation = attacker.transform.position;
                    Vector3 targetDirection = enemyLocation - playerObject.transform.position;
                    float angle = Vector3.Angle(targetDirection, playerObject.transform.forward);

                    if (Mathf.Abs(angle) <= shieldDefenceRadius)
                    {
                        damageToRemove.Add(attack);
                        shield.DrainStaminaOnHit();
                        TutorialCheck();
                    }
                    else
                    {
                        if (player.hitEffect != null)
                            player.hitEffect.SendEvent("OnPlay");
                    }
                }
                //reworked how attacks are removed from the list, as they werent being removed beforehand -FT
                if (damageToRemove.Count > 0)
                {
                    foreach (DamageData removeMe in damageToRemove)
                    {
                        player.entityStats.RemoveAttack(removeMe);
                    }
                }
            }
        }
    }

    private void TutorialCheck()
    {
        if (GameManager.Instance.inTutorial)
        {
            if (TutorialManager.Instance == null)
            {
                Debug.LogWarning("In Tutorial but no tutorial :(");
            }
            else if (TutorialManager.Instance.tutorials[ETutorialType.Shield].IsActive)
            {
                TutorialManager.Instance.tutorials[ETutorialType.Shield].TimesRepeated++;
                TutorialManager.Instance.tutorialUI.UpdateTimesCompleted();
                if (TutorialManager.Instance.tutorials[ETutorialType.Shield].TimesToRepeat ==
                    TutorialManager.Instance.tutorials[ETutorialType.Shield].TimesRepeated)
                {
                    TutorialManager.Instance.CompleteTutorial(ETutorialType.Shield);
                    playerObject.honkEntity.SetHealth(playerObject.honkEntity.GetHealth() - 20);
                }
            }
        }
    }

    public void FixedUpdate()
    {
        dashTimer -= Time.fixedDeltaTime;
    }
    public void UseDash()
    {
        Debug.Log("Use Dash Ability");

        RaycastHit hit;
        Vector3 dashPosition = player.honkObject.transform.position + player.honkObject.transform.forward * dashDistance;

        if (dashTimer <= 0.0f)
        {
            //TODO make this move to the closest available position
            if (Physics.Raycast(player.honkObject.transform.position, player.honkObject.transform.forward, out hit, dashDistance, dashIgnoreMask))
            {
                dashPosition = hit.point;
            }

            if (Physics.Raycast(dashPosition, Vector3.down, 1.0f) == false)
            {
                return;
            }
            // Teleport the player to the dash position
            player.honkObject.transform.position = dashPosition;
            Debug.Log("Use Dash Ability");
            dashTimer = dashTimerCooldown;

            player.honkObject.DrainStamina(dashStaminaDrain);

            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Dash));

            //Stealth
            UseStealth();
        }
    }
    //triggers the short boost at the start of a dash
    public void StartDash()
    {

        RaycastHit hit;
        Vector3 dashPosition = player.honkObject.transform.position + player.honkObject.transform.forward * dashDistance;

        //start the dash coroutine here

            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Dash));
            //Stealth
            UseStealth();
    }
    private IEnumerator DashUpdate()
    {
        player.honkObject.DrainStamina(dashStaminaDrain);

        //continue to move the player in their vector, if the vector is zero, then use the last direction
        //this shouldn't be a 1-1 thing though, it lerp the player's direction towards 
        dashTimer = dashTimerCooldown;

        yield return null; 
    }

    public void EndDash()
    {
        dashTimer = dashTimerCooldown;
    }


    public void UseShield()
    {
        shieldActive = true;
        shield.Enable();
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Shield));
    }
    public void EndShield()
    {
        shieldActive = false;
        shield.Disable();
    }

    private void EquipShield(PlayerObject player)
    {
        if (playerObject == null)
            playerObject = player;

        if (playerObject != null && shield == null)
        {
            shield = player.shield;
            Vector3 shieldPos = playerObject.transform.position + shieldBackOffset;

            if (shield != null)
            {
                shield.Init(playerObject);
            }
        }
    }

    public void UseStealth()
    {
        if (dashLevel == EClassLevel.Bronze)
            return;

        //Stealth no work right now 

        //Debug.Log("Use Stealth Ability");
        //AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Stealth));
        //EnemyManager.Instance.ResetAggression(150, 5.0f);
    }
    public void EndStealth()
    {
    }

    public void UseParry()
    {
        if (shieldLevel == EClassLevel.Bronze)
            return;

        Debug.Log("Used Parry Ability");
        if (canParry)
        {
            canParry = false;
            parryActive = true;
            parryTimer = parryWindowLength;
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Parry));
            playerObject.DrainStamina(parryStaminaDrain);
        }
    }
    public void EndUseParry()
    {
        parryActive = false;
    }

    public void TriggerParryAttack(DamageData data)
    {
        Debug.Log("Get Parried Bozo");
        //trigger parry effect here
        //this isn't the best approach, but it works for the time being
        GameObject.FindAnyObjectByType<ParryEffectController>()?.TriggerEffect(data.attackOrigin.Owner);

        //push back a lil bit
        Vector3 playerForward = player.honkObject.transform.forward;
        data.attackOrigin.Owner.GetComponent<Rigidbody>().AddForce(playerForward * 200.0f);
        //send the attack back
        //do I need to switch the sources n stuff?
        data.attackOrigin.Owner.GetComponent<HonkObject>()?.honkEntity.ReceiveAttack(data);

    }

}

