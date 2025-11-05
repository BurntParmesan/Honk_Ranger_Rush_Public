// File Created: 11/05/2025
// Author: Patrick McLaren
// A scriptable object to hold the data relating to audio clips

// Ver. 0.0.1: Patrick McLaren
// + Initial Implemenation

using UnityEngine;
using AudioEnums;

[CreateAssetMenu(fileName = "AudioClipScriptableObject", menuName = "Scriptable Objects/AudioClipScriptableObject")]
public class HonkSound : ScriptableObject
{
    [Header("Audio Information")]
    public AudioClip AudioClip;
    public EAudioType AudioType;
    public float defaultVolume = 1.0f;
}
