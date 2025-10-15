// File Created: 06/10/2025
// Author: Daniel Azevedo
// A script that has a abstract default class and child classes.
// Each child class contain its own stats, the class name, and class colour

//Ver. 0.0.1: 06/10/2025: Félix Turgeon
// + Added update and fixedUpdate functions to playerClass
// + Began implementation for Parry ability

using UnityEngine;
using StatList;
using Unity.VisualScripting;
using Unity.Behavior.GraphFramework;

public abstract class PlayerClass
{
    public EntityStats myStats;
    public string className;
    public ClassColours classColour;
    public PlayerClassScriptableObject scriptableObject;
    protected PlayerScript player;
    public PlayerScript SetPlayer { set { player = value; } }

    public PlayerClass(PlayerClassScriptableObject scriptableClass)
    {
        InitStats(scriptableClass);
    }

    public void InitStats(PlayerClassScriptableObject scriptableClass)
    {
        scriptableObject = scriptableClass;
        myStats = new EntityStats();
        if (scriptableClass != null)
        {
            myStats.health += scriptableClass.healthBoost;
            myStats.attack += scriptableClass.attackBoost;
            myStats.stamina += scriptableClass.staminaBoost;
            myStats.healthRegenRate += scriptableClass.healthRegenRateBoost;
            myStats.staminaRegenRate += scriptableClass.staminaRegenRateBoost;
            myStats.attackSpeed += scriptableClass.attackSpeedBoost;
            myStats.criticalHitChance += scriptableClass.criticalHitChance;
            myStats.movementSpeed += scriptableClass.movementSpeedBoost;
            myStats.defence += scriptableClass.defenceBoost;

            className = scriptableClass.className;
            classColour = scriptableClass.classColour;
        }
    }
    public abstract void Init();
    public abstract void UseAbility();
    public abstract void EndAbility();

    //these should be called by the owning player's update and fixed update functions, though we could just make PlayerClass inherit from MonoBehavior? -FT
    public abstract void Update();
    public abstract void FixedUpdate();
}

public class DashClass : PlayerClass
{
    public DashClass(PlayerClassScriptableObject scriptableClass) : base(scriptableClass)
    {
        InitStats(scriptableClass);
    }

    public override void Update()
    {

    }
    public override void FixedUpdate()
    {

    }

    public override void UseAbility()
    {
        Debug.Log("Use Dash Ability");
    }
    public override void EndAbility()
    {

    }

    public override void Init()
    {
    }
}
public class ShieldClass : PlayerClass
{
    public ShieldClass(PlayerClassScriptableObject scriptableClass) : base(scriptableClass)
    {
        InitStats(scriptableClass);
        shieldPrefab = scriptableClass.shieldPrefab;
    }

    //Class Specific Things
    private bool holdingShield;
    private Shield shield;
    private GameObject shieldPrefab;
    private Vector3 shieldOffset = new Vector3(0, 0.5f, 0.5f);
    private Vector3 shieldBack = new Vector3(0, 0.5f, -0.5f);
    public override void Update()
    {
      
    }
    public override void FixedUpdate()
    {

    }
    public override void UseAbility()
    {
        holdingShield = true;
        shield.Enable();
        //TODO Slow player while using shield
    }
    public override void EndAbility()
    {
        holdingShield = false;
        shield.Disable();
        //TODO undo Slow player while using shield
    }

    public override void Init()
    {
        player = GameManager.instance.GetPlayer;
        if (player != null && shield == null)
        {
            Vector3 shieldPos = player.transform.position + shieldBack;
            GameObject shieldObj = Object.Instantiate(shieldPrefab, shieldPos, Quaternion.Euler(new Vector3(90, 0, 0)), player.transform.GetChild(0));
            shield = shieldObj.GetComponent<Shield>();
            if (shield != null)
            {
                shield.Init(player);
            }
        }
    }
}
public class StealthClass : PlayerClass
{
    public StealthClass(PlayerClassScriptableObject scriptableClass) : base(scriptableClass)
    {
        InitStats(scriptableClass);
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
    public override void EndAbility()
    {

    }

    public override void Init()
    {
    }
}
public class ParryClass : PlayerClass
{
    public ParryClass(PlayerClassScriptableObject scriptableClass) : base(scriptableClass)
    {
        InitStats(scriptableClass);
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
            isParryActive = true;
            parryTimer = parryWindowLength;
        }

    }
    public override void EndAbility()
    {

    }

    public override void Init()
    {
    }
}
