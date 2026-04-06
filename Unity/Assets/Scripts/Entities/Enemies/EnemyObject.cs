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
// Ver 0.08: 05/02/2026: Aimee Shields
// ++Added reference to event manager to be able to send custom events

// Ver 0.9: 06/02/2026: Felix Turgeon
// + Removed usings for build

// Ver 1.00: 06/02/2026: Patrick McLaren
// + Changed ReceiveDamage() to SpawnDamageNumbers()
// + Uses VFXTransform instead of transform.position
// + Applies offset of damage numbers after instantiation
// + VFXTransform is set in init instead of every time the SpawnDamageNumbers() function is called

// Ver 1.01: 09/02/2026: Patrick McLaren
// + Added colour change for critical hits
// + Damage numbers now use goose font

// Ver 1.02: 12/02/2026: Patrick McLaren
// + Damage numbers are no longer automatically parented to the VFXTransform

// Ver 1.03: 27/03/2026: Daniel Azevedo
// + Added colour outline
// - Removed colour outline flash (see note in CheckForFlash() function)

using InstanceTools;
using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.AI;

public class EnemyObject : HonkObject
{
    public GameObject cleansedVariant;
    public GameObject damageNumber;
    NavMeshAgent navAgent;
    const int UPPER_BODY_LAYER = 0;
    const int LOWER_BODY_LAYER = 1;
    Animator myAnimator;
    private Transform VFXTransform;
    HonkEventManager honkEventManager;
    [SerializeField] VisualEffect hitEffectVE;
    public float outlineWidth;
    public GameObject meshObject;

    private bool playHitEffect = false;
    private bool outlineRed = false;
    private Color desiredColour = Color.black;
    private Material outlineMaterial = null;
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
        if (hitEffectVE != null)
        {
            if (hitEffectVE.name == "VFX_HitEffects")
            {
                honkEntity.hitEffect = hitEffectVE;
            }

        }
        if (cleansedVariant)
        {
            cleansedVariant = GameObject.Instantiate(cleansedVariant, transform);
            foreach (var skin in cleansedVariant.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                skin.enabled = false;
            }
            //cleansedVariant.GetComponentInChildren<SkinnedMeshRenderer>().enabled = false;
        }
        if (this.TryGetComponent<Animator>(out myAnimator))
        {
            InitAnimatorManager(EAnimation.Idle1, myAnimator);
        }

        this.TryGetComponent<NavMeshAgent>(out navAgent);

        VFXTransform = transform.Find("OverheadVFXTransform");
        OverrideAnimatorController(honkEntity.myDefinition.AnimatorOverride);
        try
        {
            Material[] mat = null;

            if (meshObject.TryGetComponent<MeshRenderer>(out MeshRenderer mesh))
            {
                mat = mesh.materials;
            }
            else
            {
                SkinnedMeshRenderer meshRenderer = meshObject.GetComponent<SkinnedMeshRenderer>();
                mat = meshRenderer.materials;
            }
            //Change to outline layer
            meshObject.layer = LayerMask.NameToLayer("Outline");

            //In the case where an object has multipl materials look for outline
            foreach (Material material in mat)
            {
                if (material.shader.name == "Shader Graphs/OutLineCel")
                {
                    outlineMaterial = material;
                    break;
                }
            }
            outlineMaterial.SetFloat("_Outline_Thickness", outlineWidth);
        }
        catch
        {
            Debug.LogError("Error with " + this.name + "'s outline");
        }
    }

    public void SpawnDamageNumbers(int damage, bool isCrit = false, float yValue = 1.0f)
    {
        Debug.Log("Enemy hit for: " + damage);

        GameObject damageNumberPrefab = GameObject.Instantiate(damageNumber, VFXTransform.transform.position, Quaternion.identity);
        Vector3 offset = new Vector3(Random.Range(-0.3f, 0.3f), yValue, Random.Range(-0.3f, 0.3f));
        damageNumberPrefab.transform.position += offset;
        DamageNumberScript script = damageNumberPrefab.GetComponent<DamageNumberScript>();
        Color textColor = Color.white;
        if (isCrit)
        {
            textColor = Color.red;
        }
        else
        {
            textColor = Color.yellow;
        }

        if (script)
        {
            script.Init(damage, textColor);
        }
    }

    public void CheckForFlash()
    {
        //Currently not being used: the bears flash nicely because their model is so big
        //because the others are so small they cant show the red flash enough, more testing needed
        //(also there are 2 outlines because the porcupine cant have an outline regardless)

        if (outlineMaterial == null || desiredColour == Color.black)
            return;

        Color colour = outlineMaterial.GetColor("_Outline_Colour");
        colour = Color.Lerp(colour, desiredColour, 0.9f);
        outlineMaterial.SetColor("_Outline_Colour", desiredColour);

        desiredColour = Color.Lerp(desiredColour, Color.black, 0.05f);
    }

    public void TriggerRedOutline()
    {
        desiredColour = new Color(0.8207f, 0.4897027f, 0.4897027f);
    }

    //When you set the enemies current weapon out of a list of weapons, call [theweapon].equipitem(mouth);

    ///                 Unity Functions                 ///
    public override void Start()
    {
        if (honkEntity == null)
            Init(SharedTools.CreateEnemyInstance(honkEntity.myDefinition));
        honkEventManager = GameObject.FindFirstObjectByType<GameManager>().HonkEventManager;
    }
    public override void Update()
    {
        //The mesh needs to be outlined
        if (meshObject.layer != LayerMask.NameToLayer("Outline"))
            meshObject.layer = LayerMask.NameToLayer("Outline");

        base.Update();
        CheckMovementAnimations(UPPER_BODY_LAYER);
        if(honkEntity.myDefinition.entityName== "Raccoon")//TODO not the best way to do this check but it works for now
            CheckMovementAnimations(LOWER_BODY_LAYER);
        //CheckForFlash();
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
        if (moveVec.z > 0 && GetComponent<Rigidbody>().linearVelocity.magnitude > 0)//w
        {
            Play(EAnimation.MoveForward, layer);
        }
        else if (moveVec.z < 0 && GetComponent<Rigidbody>().linearVelocity.magnitude > 0)//s
        {
            Play(EAnimation.MoveBackward, layer);
        }
        else if (moveVec.x > 0 && GetComponent<Rigidbody>().linearVelocity.magnitude > 0)//d
        {
            Play(EAnimation.MoveRight, layer);
        }
        else if (moveVec.x < 0 && GetComponent<Rigidbody>().linearVelocity.magnitude > 0)//a
        {
            Play(EAnimation.MoveLeft, layer);
        }
        else
        {
            //Play(EAnimation.Idle1, layer);
        }
    }
}