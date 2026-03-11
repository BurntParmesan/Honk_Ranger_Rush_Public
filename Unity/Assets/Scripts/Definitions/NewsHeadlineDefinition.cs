// File Created: 18/02/2026
// Author: Felix Turgeon
// contains text to display on the newspaper death screen
//
// Ver 0.1: 11/03/2026: Felix Turgeon
// + Added isVictorious property
using UnityEngine;

[CreateAssetMenu(fileName = "NewsHeadlineDefinition", menuName = "Scriptable Objects/NewsHeadlineDefinition")]
public class NewsHeadlineDefinition : ScriptableObject
{
    public string headline;
    public string bodyText;
    public bool isMain;
    public bool isVictorious;
}
