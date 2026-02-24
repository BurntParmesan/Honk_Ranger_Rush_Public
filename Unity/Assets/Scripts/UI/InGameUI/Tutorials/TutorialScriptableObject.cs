using System;
using System.Collections.Generic;
using UnityEngine;
using static TutorialManager;

// File Created: 10/11/2025
// Author: Daniel Azevedo
// Creates the scriptable object for the tutorials

//Ver. 0.0.1 10/11/2025: Daniel Azevedo
// + Setup the tutorials objects with everything they might need


[CreateAssetMenu(fileName = "TutorialScriptableObject", menuName = "Game Data/Misc/Tutorials")]
public class TutorialScriptableObject : ScriptableObject
{
    [Header("TutorialSettings")]
    public ETutorialType tutorialType;
    public float WidgetWidth = 200.0f;
    public float WidgetHeight = 100.0f;
    public string TutorialTitle;
    public string TutorialKeyboardText;
    public string TutorialControllerText;
    public List<string> InputActionTexts;
    public Sprite KeyboardImage;
    public Sprite ControllerImage;
    public bool IsActive = false;
    public bool TutorialCompleted = false;
    //If a tutorial action needs to be done multiple times
    public int TimesToRepeat = 0;
    public int TimesRepeated = 0;
    //Leave null if this shouldnt go into another tutorial
    public TutorialScriptableObject? NextTutorial;
    //Tutorials have the option to have a skill gate 
    [NonSerialized]
    public GameObject? skillGate;
}
