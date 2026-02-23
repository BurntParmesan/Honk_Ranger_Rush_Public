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
    public List<TutorialScriptableObject> tutorialScriptableObjects;
    public bool enableTutorials = true;

    public Dictionary<ETutorialType, bool> tutorialComplete = new Dictionary<ETutorialType, bool>();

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

    }
}