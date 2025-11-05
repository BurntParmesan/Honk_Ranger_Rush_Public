// File Created: 11/05/2025
// Author: Patrick McLaren
// A scriptable object to hold the data relating to audio clips

// Ver. 0.0.1: Patrick McLaren
// + Initial Implemenation

using UnityEngine;

[CreateAssetMenu(fileName = "AudioClipScriptableObject", menuName = "Scriptable Objects/AudioClipScriptableObject")]
public class AudioClipScriptableObject : ScriptableObject
{
    public enum EAudioType
    {
        SFX,
        UI,
        AMBIENCE,
        MUSIC
    }
    [Header("Audio Information")]
    public string AudioClipName;
    public AudioClip AudioClip;
    public EAudioType AudioType;
    public float defaultVolume = 1.0f;
}
