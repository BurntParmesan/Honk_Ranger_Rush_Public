// File Created: 27/01/2026
// Author: Felix Turgeon
// A scriptable object to display information on the loading screen

using UnityEngine;

[CreateAssetMenu(fileName = "LoadingScreenContentDefinition", menuName = "Scriptable Objects/LoadingScreenContentDefinition")]
public class LoadingScreenContentDefinition : ScriptableObject
{
    public string TitleText;
    public string DescriptionText;
    public bool ShowImage;
    public Sprite Image;
}
