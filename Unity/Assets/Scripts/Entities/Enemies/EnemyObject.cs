// File created: 17/09/2025:
// Author: Thomas Rozon
// This script holds information about the enemy it is attached to
//
// Ver 0.01: 17/09/2025: Thomas Rozon
// + Creation and implementation of script
//
// Ver 0.02: 06/10/2025: Thomas Rozon
// + Added aggression meter
//
// Ver 0.03: 09/10/2025: Thomas Rozon
// + Added home location and modified health variables
//
// Ver 0.04: 11/10/2025: F�lix Turgeon
// + Updated Damage function to use new DamageData struct
//
// Ver 0.06: 14/10/2025: Michael Vogl
// + Added support for expanded IHealth implementation, with damageData attack management
//
// File created: 20/09/2025:
// Author: Michael
// A script for an enemy in the game world which an instance inhabits. Code migrated from EnemyInstance after refactor
// When an EnemyObject is instantiated into the world, it'll create it's own instance. We have no need for enemies to respawn and have persistent data so it's done lazily
// Enemy logic is primarily handled within the behavior tree
//
// Ver 0.01: 20/10/2025: Michael Vogl
// + Migrated code from EnemyInstance after refactor
//
// Ver 0.02: 22/10/2025: Michael Vogl
// + Added HonkObject constructor override
// + Added override for honkEntity in base class
//
// Ver 0.03: 23/10/2025: Michael Vogl
// + Removed Constructors and replaced them with Init()
// + Removed silly null check and replaced it wish a smaller, more sane one
// + Migrated initialization functions from Start() to Init()
//
// Ver 0.04: 24/10/2025: Michael Vogl
// + Start now overrides properly

// Ver 0.05: 27/10/2025: Felix Turgeon
// + Added LateUpdate function
//
// Ver 0.06: 05/11/2025: Thomas Rozon
// + Added cleansedVariant GameObject and instantiate it
//
// Ver 0.07: 31/01/2026: Filipe Botelho
// + Added Animator and CheckMovementAnimations to play movement animations
// + Added NavMeshAgent to help play the correct movement animations
//
//
// Ver 0.08: 06/02/2026: Felix Turgeon
// + Removed usings for build
//
// Ver 0.07: 05/02/2026: Aimee Shields
// ++Added reference to event manager to be able to send custom events

// Ver 0.07: 18/11/2025: Patrick McLaren
// + Added health bar functionality

// Ver 0.08: 20/11/2025: Patrick McLaren
// + Healthbar prefab is now automatically a child of the enemy instead of being instantiated when the enemy first gets hit
// + isHealthBarActive is now private

// Ver 0.09: 27/11/2025: Patrick McLaren
// - Removed healthbar functionality due to causing bugs regarding the health bar status

using InstanceTools;
using UnityEngine;
using NUnit.Framework;
using UnityEngine.VFX;
using UnityEngine.UIElements;
using StatList;
using UnityEngine.AI;

public class EnemyObject : HonkObject
{
    public GameObject cleansedVariant;
    public EnemyHealthbar healthBarComponent;

    public GameObject damageNumber;
    NavMeshAgent navAgent;
    const int UPPER_BODY_LAYER = 0;
    Animator myAnimator;
    HonkEventManager honkEventManager;

    ///                 Base Class Overrides            ///
    //Automatically cast honkEntity as an EnemyInstance
    public new EnemyInstance honkEntity
    {
        get => (EnemyInstance)base.honkEntity;
        set => base.honkEntity = value;
    }

    public void Init(EnemyInstance mySoul)
    {
        base.Init(mySoul);

        honkEntity.inventory.Init(this.honkEntity);
        honkEntity.honkObject = this;
        honkEntity.HomeLocation = transform.position;
        honkEntity.hitEffect = GetComponent<VisualEffect>();

        if (cleansedVariant)
        {
            cleansedVariant = GameObject.Instantiate(cleansedVariant, transform);
            cleansedVariant.GetComponent<MeshRenderer>().enabled = false;
        }
        if (this.TryGetComponent<Animator>(out myAnimator))
        {
            InitAnimatorManager(EAnimation.Idle1, myAnimator);
        }

        this.TryGetComponent<NavMeshAgent>(out navAgent);
        
    }

    public void ReceiveDamage(int damage, float yValue = 2.0f)
    {
        Debug.Log("Enemy hit for: " + damage);

        Vector3 offset = transform.position;
        offset += new Vector3(Random.Range(-0.3f, 0.3f), yValue, Random.Range(-0.3f, 0.3f));
        GameObject damageNumberPrefab = GameObject.Instantiate(damageNumber, offset, Quaternion.identity);
        DamageNumberScript script = damageNumberPrefab.GetComponent<DamageNumberScript>();
        if (script)
        {
            script.Init(damage);
        }

        //test event, leaving in as example.
        //honkEventManager.testEvent.Invoke(HonkEventType.EnemyDeathEvent, honkEntity.myDefinition.entityName, this, honkEntity);
    }

    //When you set the enemies current weapon out of a list of weapons, call [theweapon].equipitem(mouth);

    ///                 Unity Functions                 ///
    public override void Start()
    {
        if (honkEntity == null)
            Init(SharedTools.CreateEnemyInstance(honkEntity.myDefinition));

        if (healthBarComponent != null)
            healthBarComponent.SetHealthBarVisible(false);

        honkEventManager = GameObject.FindFirstObjectByType<GameManager>().HonkEventManager;
    }
    public override void Update()
    {
        base.Update();
        CheckMovementAnimations(UPPER_BODY_LAYER);
    }
    public override void LateUpdate()
    {
        if (honkEntity.entityStats.activeAttacks.Count > 0)
        {
            Debug.Log("WEESA UNDER ATTACK!");
        }

        base.LateUpdate();
    }
    //TODO this needs testing with real animations
    void CheckMovementAnimations(int layer)
    {
        if (navAgent == null || myAnimator == null) 
        {
            return;
        }
            
        Vector3 moveVec = navAgent.velocity;
        //TODO may switch from 0 to Mathf.Epsilon
        if (moveVec.z > 0)//w
        {
            Play(EAnimation.MoveForward, layer);
        }
        else if (moveVec.z < 0)//s
        {
            Play(EAnimation.MoveBackward, layer);
        }
        else if (moveVec.x > 0)//d
        {
            Play(EAnimation.MoveRight, layer);
        }
        else if (moveVec.x < 0)//a
        {
            Play(EAnimation.MoveLeft, layer);
        }
        else
        {
            Play(EAnimation.Idle1, layer);
        }
    }
}