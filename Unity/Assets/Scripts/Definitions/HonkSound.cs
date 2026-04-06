// File Created: 11/05/2025
// Author: Patrick McLaren
// A scriptable object to hold the data relating to audio clips

// Ver. 0.0.1: Patrick McLaren
// + Initial Implemenation

using UnityEngine;
using AudioEnums;

[CreateAssetMenu(fileName = "HonkSound", menuName = "Game Data/HonkSound")]
public class HonkSound : ScriptableObject
{
    [Header("Audio Information")]
    public AudioClip audioClip;
    public EAudioAction audioTagAction;
    public EAudioCategory audioTagCategory;
    public EAudioEntity audioTagEntity;
    public float defaultVolume = 1.0f;
    public bool isEnabled = true;
}