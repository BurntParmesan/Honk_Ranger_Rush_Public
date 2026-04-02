using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;


public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }
    public enum ETutorialType
    {
        Moving = 0,
        CameraRotate,
        CameraZoom,
        Dash,
        Attack,
        RangedAttack,
        Shield,
        Consumable,
        Inventory,
        Recycling,
        TrashCompactor,
        Done,
    }

    [System.Serializable]
    public class TutorialEnemyInfo
    {
        public Transform enemyLocation;
        public EnemyDefinition enemyDefinition;
    }

    public List<TutorialEnemyInfo> tutorialEnemyInfo = new List<TutorialEnemyInfo>();
    [Header("Tutorials"), Tooltip("Set tutorial scriptable objects")]
    [NonSerialized] public Dictionary<ETutorialType, TutorialScriptableObject> tutorials;
    public TutorialUI tutorialUI;

    public GameObject RockSpawner;

    public List<ItemSpawner> itemSpawners;

    public RabbitGroup rabbitGroup;

    private void Awake()
    {
        tutorials = new Dictionary<ETutorialType, TutorialScriptableObject>();
    }

    private void OnEnable()
    {
        //Set this instance of the GameManager as the primary
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void RemoveUI()
    {
        Destroy(tutorialUI.gameObject);
    }
    public void ActivateTutorial(ETutorialType type)
    {
        TutorialScriptableObject currentTutorial = tutorials[type];
        currentTutorial.IsActive = true;
        tutorialUI.SetActiveTutorial(currentTutorial);

        if (currentTutorial.tutorialType == ETutorialType.RangedAttack)
        {
            RockSpawner.SetActive(true);
        }
    }

    public void CompleteTutorial(ETutorialType type)
    {
        TutorialScriptableObject currentTutorial = tutorials[type];
        currentTutorial.IsActive = false;
        currentTutorial.TutorialCompleted = true;
        currentTutorial.TimesRepeated = currentTutorial.TimesToRepeat;
        tutorialUI.UpdateTimesCompleted();
        tutorialUI.ClearActiveTutorial(currentTutorial);

        if (currentTutorial.NextTutorial != null)
        {
            ActivateTutorial(currentTutorial.NextTutorial.tutorialType);
        }

        if (currentTutorial.skillGate != null)
        {
            LowerSkillGate(currentTutorial.skillGate);
        }
    }

    private void LowerSkillGate(GameObject gate)
    {
        Animator anim = gate.GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetBool("SkillGateComplete", true);
        }
    }
}