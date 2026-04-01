using System;
using UnityEngine;
using static TutorialManager;


public class TutorialTrigger : MonoBehaviour
{
    public TutorialScriptableObject tutorialObject;
    public GameObject SkillGate;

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
                tutorialObject.TimesRepeated = 0;
                tutorialManager.tutorials.Add(type, tutorialObject);
                //If there is a subsequent tutorial, do the same steps
                if (tutorialObject.NextTutorial != null)
                {
                    TutorialScriptableObject nextTut = tutorialObject.NextTutorial;
                    nextTut.TutorialCompleted = false;
                    nextTut.IsActive = false;
                    nextTut.TimesRepeated = 0;
                    tutorialManager.tutorials.Add(nextTut.tutorialType, nextTut);

                    //Shouldve come up with a more elogant solution but this is an edge case and code lock is upon us :)
                    if (nextTut.NextTutorial != null)
                    {
                        TutorialScriptableObject nextTut2 = nextTut.NextTutorial;
                        nextTut2.TutorialCompleted = false;
                        nextTut2.IsActive = false;
                        nextTut2.TimesRepeated = 0;
                        tutorialManager.tutorials.Add(nextTut2.tutorialType, nextTut2);
                    }

                }

                //If there is a skill gate add it to the tutorial SO when it gets sent
                if (SkillGate != null)
                {
                    if (tutorialObject.NextTutorial != null)
                    {
                        if (tutorialObject.NextTutorial.NextTutorial != null)
                            tutorialObject.NextTutorial.NextTutorial.skillGate = SkillGate;
                        else
                            tutorialObject.NextTutorial.skillGate = SkillGate;
                    }
                    else
                        tutorialObject.skillGate = SkillGate;
                }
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
        if (!overlapper.CompareTag(("Player")))
            return;

        if (!tutorialObject.TutorialCompleted)
        {
            Debug.Log(type + " tutorial activated");
            tutorialManager.ActivateTutorial(type);
            BoxCollider boxCollider = this.GetComponent<BoxCollider>();
            
            if (boxCollider != null)
                Destroy(boxCollider);
        }
    }
}

