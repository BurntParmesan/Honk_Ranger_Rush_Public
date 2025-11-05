using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Audio;

// File Created: November 4th, 2025
// Author: Patrick McLaren
// This file will handle audio input and output in regards to sound effects, music, etc.
// This is a singleton and will persist throughout the game.

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager AudioInstance { get; private set; }
    [SerializeField] private List<AudioClip> sfxList;
    [SerializeField] private List<AudioClip> musicList;
    public AudioSource source;

    private void Awake()
    {
        if (AudioInstance != null && AudioInstance != this)
        {
            Destroy(this);
        }
        else
        {
            AudioInstance = this;
        }       
        source = GetComponent<AudioSource>();
        Debug.Log("Created audio manager");
    }
    public void PlaySoundEffect(int soundIndex, AudioSource otherSource = null, float volume = 1)
    {
        Debug.Log("Start Sound Efffect");
        // First check if an audio source was passed into the function. If not, use the default source.
        if (!otherSource)
        {
            otherSource = source;
            Debug.Log("Using Default Audio Source");
        }
        // Play the sound effect
        otherSource.enabled = true;
        otherSource.PlayOneShot(sfxList[soundIndex], volume);
        Debug.Log("Played Sound Effect");
    }

    public void PlayMusic(int musicIndex, float volume = 1)
    {
        if (source.isPlaying)
        {
            source.Stop();
        }
        source.clip = musicList[musicIndex];
        source.Play();
    }

    public void StopMusic()
    {

    }
}
