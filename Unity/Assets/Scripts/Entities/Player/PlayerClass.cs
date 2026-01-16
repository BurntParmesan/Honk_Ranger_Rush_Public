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


using AudioEnums;
using StatList;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine;
using static AudioEnums.AudioLookupData;
using static UnityEngine.Rendering.DebugUI;

public abstract class PlayerClass
{
    public PlayerInstance player;

    public string className;
    public PlayerClassType classType;
    public PlayerClassDefinition scriptableObject;
    protected bool abilityActive;
    public PlayerClass(PlayerClassDefinition scriptableClass, PlayerInstance myPlayer)
    {
        //Init(scriptableClass, myPlayer);
    }

    public void Init(PlayerClassDefinition scriptableClass, PlayerInstance myPlayer)
    {
        scriptableObject = scriptableClass;
        player = myPlayer;

        if (scriptableClass != null)
        {
            player.entityStats.healthMax += scriptableClass.healthBoost;
            player.entityStats.health += scriptableClass.healthBoost;
            player.entityStats.attackDamage += scriptableClass.attackBoost;
            player.entityStats.stamina += scriptableClass.staminaBoost;
            player.entityStats.healthRegenRate += scriptableClass.healthRegenRateBoost;
            player.entityStats.staminaRegenRate += scriptableClass.staminaRegenRateBoost;
            player.entityStats.attackSpeed += scriptableClass.attackSpeedBoost;
            player.entityStats.attackCriticalHitChance += scriptableClass.criticalHitChance;
            player.entityStats.movementSpeed += scriptableClass.movementSpeedBoost;
            player.entityStats.defence += scriptableClass.defenceBoost;

            className = scriptableClass.className;
            classType = scriptableClass.classType;
            player.playerInventory.slotA.StoreItem(new WeaponInstance(scriptableClass.StartingWeapon));
        }
    }

    public abstract void SpawnClassObject(PlayerObject player);
    public abstract void UseAbility();
    public abstract void EndAbility();

    public bool AbilityActive() { return abilityActive; }

    //these should be called by the owning player's update and fixed update functions, though we could just make PlayerClass inherit from MonoBehavior? -FT
    public abstract void Update();
    public abstract void FixedUpdate();
}

public class DashClass : PlayerClass
{
    private float dashDistance = 6.0f;
    private float dashTimerCooldown = 0.0f;
    private float dashTimer = 0.0f;

    private LayerMask dashIgnoreMask;

    public DashClass(PlayerClassDefinition scriptableClass, PlayerInstance myPlayer) : base(scriptableClass, myPlayer)
    {
        Init(scriptableClass, myPlayer);
        dashIgnoreMask = LayerMask.GetMask("Obstruct");
    }

    public override void Update()
    {

    }
    public override void FixedUpdate()
    {
        dashTimer -= Time.fixedDeltaTime;
    }

    public override void UseAbility()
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

            player.honkObject.DrainStamina(20);

            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Dash));
        }
    }

    public override void EndAbility()
    {
    }

    public override void SpawnClassObject(PlayerObject player)
    {
    }
}

public class ShieldClass : PlayerClass
{
    public ShieldClass(PlayerClassDefinition scriptableClass, PlayerInstance myPlayer) : base(scriptableClass, myPlayer)
    {
        Init(scriptableClass, myPlayer);
        shieldPrefab = scriptableClass.ClassObjectPrefab;
    }

    //Class Specific 
    private Vector3 shieldBackOffset = new Vector3(0, 0.5f, -0.5f);

    private Shield shield;
    private GameObject shieldPrefab;
    private PlayerObject playerObject;
    public override void Update()
    {
        if (abilityActive && playerObject != null)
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

                    if (Mathf.Abs(angle) <= 90)
                    {
                        damageToRemove.Add(attack);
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

    public override void FixedUpdate()
    {

    }
    public override void UseAbility()
    {
        abilityActive = true;
        shield.Enable();
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Shield));
    }
    public override void EndAbility()
    {
        abilityActive = false;
        shield.Disable();
    }

    public override void SpawnClassObject(PlayerObject player)
    {
        if (playerObject == null)
            playerObject = player;

        if (playerObject != null && shield == null)
        {
            Vector3 shieldPos = playerObject.transform.position + shieldBackOffset;
            GameObject shieldObj = Object.Instantiate(shieldPrefab, shieldPos, Quaternion.Euler(new Vector3(0, 0, 0)), playerObject.transform.GetChild(0));
            shield = shieldObj.GetComponent<Shield>();
            if (shield != null)
            {
                shield.Init(playerObject);
            }
        }
    }

}
public class StealthClass : PlayerClass
{
    public StealthClass(PlayerClassDefinition scriptableClass, PlayerInstance myPlayer) : base(scriptableClass, myPlayer)
    {
        Init(scriptableClass, myPlayer);
    }

    public override void Update()
    {

    }
    public override void FixedUpdate()
    {

    }
    public override void UseAbility()
    {
        Debug.Log("Use Stealth Ability");
        AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Stealth));
        GameObject.FindFirstObjectByType<EnemyManager>().ResetAggression();
    }
    public override void EndAbility()
    {
    }
    public override void SpawnClassObject(PlayerObject player)
    {

    }
}

public class ParryClass : PlayerClass
{
    public ParryClass(PlayerClassDefinition scriptableClass, PlayerInstance myPlayer) : base(scriptableClass, myPlayer)
    {
        Init(scriptableClass, myPlayer);
    }
    public bool canParry = false;
    float parryWindowLength = 0.25f;
    float parryTimer = 0.0f;

    float parryCooldownLength = 2.0f;
    float parryCooldownTimer = 0.0f;
    public float parryDamageModifier = 0.25f;
    public override void Update()
    {
        if (abilityActive)
        {
            parryTimer -= Time.deltaTime;
            if (parryTimer <= 0.0f)
            {
                abilityActive = false;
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
    public override void FixedUpdate()
    {

    }
    public override void UseAbility()
    {
        Debug.Log("Used Parry Ability");
        if (canParry)
        {
            canParry = false;
            abilityActive = true;
            parryTimer = parryWindowLength;
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(EAudioEntity.Player, EAudioAction.Parry));
        }
    }
    public override void EndAbility()
    {
    }
    public override void SpawnClassObject(PlayerObject player)
    {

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
