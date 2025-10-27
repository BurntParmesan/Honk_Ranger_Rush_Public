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

// Ver 0.0.9: 27/10/2025: Felix Turgeon
// + Moved TriggerParryAttack from PlayerObject to this script
// + Parry checking re-implemented in parry class Update function

using UnityEngine;
using StatList;
using Unity.VisualScripting;
using System.Collections.Generic;

public abstract class PlayerClass
{
    public PlayerInstance player;

    public string className;
    public PlayerClassType classType;
    public PlayerClassScriptableObject scriptableObject;
    public PlayerClass(PlayerClassScriptableObject scriptableClass, PlayerInstance myPlayer)
    {
        Init(scriptableClass, myPlayer);
    }

    public void Init(PlayerClassScriptableObject scriptableClass, PlayerInstance myPlayer)
    {
        scriptableObject = scriptableClass;
        player = myPlayer;

        if (scriptableClass != null)
        {
            player.entityStats.health                  += scriptableClass.healthBoost;
            player.entityStats.attackDamage            += scriptableClass.attackBoost;
            player.entityStats.stamina                 += scriptableClass.staminaBoost;
            player.entityStats.healthRegenRate         += scriptableClass.healthRegenRateBoost;
            player.entityStats.staminaRegenRate        += scriptableClass.staminaRegenRateBoost;
            player.entityStats.attackSpeed             += scriptableClass.attackSpeedBoost;
            player.entityStats.attackCriticalHitChance += scriptableClass.criticalHitChance;
            player.entityStats.movementSpeed           += scriptableClass.movementSpeedBoost;
            player.entityStats.defence                 += scriptableClass.defenceBoost;

            className = scriptableClass.className;
            classType = scriptableClass.classType;
        }
    }
    public abstract void UseAbility();

    //these should be called by the owning player's update and fixed update functions, though we could just make PlayerClass inherit from MonoBehavior? -FT
    public abstract void Update();
    public abstract void FixedUpdate();
}

public class DashClass : PlayerClass
{
    public float dashDistance = 6.0f;
    public float dashTimerCooldown = 1.0f;
    private float dashTimer = 0.0f;

    private LayerMask dashIgnoreMask;
    
    public DashClass(PlayerClassScriptableObject scriptableClass, PlayerInstance myPlayer) : base(scriptableClass, myPlayer)
    {
        Init(scriptableClass, myPlayer);
        dashIgnoreMask = LayerMask.GetMask("Obstruct");
    }
    
    public override void Update()
    {

    }
    public override void FixedUpdate()
    {
        if (dashTimer > 0.0f)
        {
            dashTimer -= Time.fixedDeltaTime;
        }
        Debug.Log("Dash Timer: " + dashTimer);

        RaycastHit hit;
        Vector3 dashPosition = player.honkObject.transform.position + player.honkObject.PlayerForwardVector * dashDistance;
        if (Physics.Raycast(player.honkObject.transform.position, player.honkObject.PlayerForwardVector, out hit, dashDistance, dashIgnoreMask))
        {
            dashPosition = hit.point;
        }
        Debug.DrawLine(player.honkObject.transform.position, dashPosition, Color.red);
    }

    public override void UseAbility()
    {
        Debug.Log("Use Dash Ability");
        
        RaycastHit hit;
        Vector3 dashPosition = player.honkObject.transform.position + player.honkObject.PlayerForwardVector * player.honkObject.dashDistance;
        if (Physics.Raycast(player.honkObject.transform.position, player.honkObject.PlayerForwardVector, out hit, player.honkObject.dashDistance))
        {
            if (dashTimer <= 0.0f)
            {
                PlayerObject player = GameObject.FindFirstObjectByType<PlayerObject>();

                if (Physics.Raycast(player.transform.position, player.PlayerForwardVector, out hit, dashDistance, dashIgnoreMask))
                {
                    dashPosition = hit.point;
                }
                if (Physics.Raycast(dashPosition, Vector3.down, 1.0f) == false)
                {
                    return;
                }
                // Teleport the player to the dash position
                player.transform.position = dashPosition;
                Debug.Log("Use Dash Ability");
                dashTimer = dashTimerCooldown;
            }
        }
    }
}

public class ShieldClass : PlayerClass
{
    public ShieldClass(PlayerClassScriptableObject scriptableClass, PlayerInstance myPlayer) : base(scriptableClass, myPlayer)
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
        Debug.Log("Use Shield Ability" + className);

    }
}
public class StealthClass : PlayerClass
{
    public StealthClass(PlayerClassScriptableObject scriptableClass, PlayerInstance myPlayer) : base(scriptableClass, myPlayer)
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

        GameObject.FindFirstObjectByType<EnemyManager>().ResetAggression();
    }
}

public class ParryClass : PlayerClass
{
    public ParryClass(PlayerClassScriptableObject scriptableClass, PlayerInstance myPlayer) : base(scriptableClass, myPlayer)
    {
        Init(scriptableClass, myPlayer);
    }
    public bool isParryActive = false;
    public bool canParry = false;
    float parryWindowLength = 1.0f;
    float parryTimer = 0.0f;

    float parryCooldownLength = 2.0f;
    float parryCooldownTimer = 0.0f;
    public float parryDamageModifier = 0.25f;
    public override void Update()
    {
        if (isParryActive)
        {
            parryTimer -= Time.deltaTime;
            if (parryTimer <= 0.0f)
            {
                isParryActive = false;
                Debug.Log("Parry is over, you can take damage now");
                parryCooldownTimer = parryCooldownLength;
            }
            else
            {
                List<DamageData> damageToRemove = new List<DamageData>();
                if(player.entityStats.activeAttacks != null && player.entityStats?.activeAttacks.Count > 0)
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
                            player.entityStats.activeAttacks.RemoveAll(x => x.attackID == removeMe.attackID);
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
        if(canParry)
        {
            canParry = false;
            isParryActive = true;
            parryTimer = parryWindowLength;
        }
    }

    public void TriggerParryAttack(DamageData data)
    {
        Debug.Log("Get Parried Bozo");
        //push back a lil bit
        Vector3 playerForward = player.honkObject.transform.forward;
        data.attackOrigin.Owner.GetComponent<Rigidbody>().AddForce(playerForward * 1000.0f);
        //send the attack back
        //do I need to switch the sources n stuff?
        data.attackOrigin.Owner.GetComponent<HonkObject>()?.honkEntity.ReceiveAttack(data.CreateCopy());
        
    }
}
