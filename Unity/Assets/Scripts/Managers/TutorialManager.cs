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
        Shield,
        Consumable,
        Inventory,
    }


    [Header("Tutorials"), Tooltip("Set tutorial scriptable objects")]
    [NonSerialized] public Dictionary<ETutorialType, TutorialScriptableObject> tutorials;
    public bool enableTutorials = true;

    public TutorialUI tutorialUI;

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

    public void ActivateTutorial(ETutorialType type)
    {
        tutorials[type].IsActive = true;
        tutorialUI.SetActiveTutorial(tutorials[type]);
    }

    public void CompleteTutorial(ETutorialType type)
    {
        tutorials[type].IsActive = false;
        tutorials[type].TutorialCompleted = true;

        tutorialUI.Com(tutorials[type]);
    }
}