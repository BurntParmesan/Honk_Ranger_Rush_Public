using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TutorialScriptableObject", menuName = "Game Data/Misc/Tutorials")]
public class TutorialScriptableObject : ScriptableObject
{
    [Header("TutorialSettings")]
    public float WidgetWidth = 200.0f;
    public float WidgetHeight = 100.0f;
    public string TutorialTitle;
    public string TutorialKeyboardText;
    public string TutorialControllerText;
    public List<string> InputActionTexts;
    public Sprite KeyboardImage;
    public Sprite ControllerImage;
    public bool TutorialCompleted = false;

}
