using System;
using UnityEngine;
using static TutorialManager;


public class TutorialTrigger : MonoBehaviour
{
    public ETutorialType type;
    private TutorialManager tutorialManager;

    private void Start()
    {
        try
        {
            tutorialManager = TutorialManager.Instance;
        }
        catch (Exception e)
        {
            Debug.LogError("Tutorial trigger could not find Tutorial manager. Details: " + e.Message);
        }
    }

    private void OnTriggerEnter(Collider overlapper)
    {
        tutorialManager.ActivateTutorial(type);
    }

}

