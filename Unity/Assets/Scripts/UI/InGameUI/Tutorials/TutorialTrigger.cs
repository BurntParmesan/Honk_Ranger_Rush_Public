using System;
using UnityEngine;
using static TutorialManager;


public class TutorialTrigger : MonoBehaviour
{
    public TutorialScriptableObject tutorialObject;

    private TutorialManager tutorialManager;
    private ETutorialType type;

    private void Start()
    {
        try
        {
            tutorialManager = TutorialManager.Instance;
            if (tutorialObject != null)
            {
                type = tutorialObject.tutorialType;
                tutorialObject.TutorialCompleted = false;
                tutorialObject.IsActive = false;
                tutorialManager.tutorials.Add(type, tutorialObject);
            }
            else
            {
                Debug.LogError("Erm no tutorial scriptable object");
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Tutorial trigger could not find Tutorial manager. Details: " + e.Message);
        }      
    }

    private void OnTriggerEnter(Collider overlapper)
    {
        Debug.Log(type + " tutorial activated");
        tutorialManager.ActivateTutorial(type);
    }
}

