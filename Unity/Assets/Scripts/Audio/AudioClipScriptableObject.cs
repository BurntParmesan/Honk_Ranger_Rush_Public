// File Created: 11/05/2025
// Author: Patrick McLaren
// A scriptable object to hold the data relating to audio clips

// Ver. 0.0.1: Patrick McLaren
// + Initial Implemenation

// Ver. 0.0.2: Michael Vogl
// + Fixed location of scriptable object

using UnityEngine;
using AudioEnums;

[CreateAssetMenu(fileName = "AudioClipScriptableObject", menuName = "Game Data/HonkAudio")]
public class HonkSound : ScriptableObject
{
    [Header("Audio Information")]
    public AudioClip AudioClip;
    public EAudioType AudioType;
    public float defaultVolume = 1.0f;
}
