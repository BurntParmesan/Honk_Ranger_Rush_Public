using System.Collections.Generic;
using System.Linq;
using AudioEnums;
using HonkSettings;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Audio;

// File Created: November 4th, 2025
// Author: Patrick McLaren
// This file will handle audio input and output in regards to sound effects, music, etc.
// This is a singleton and will persist throughout the game.

// Ver 0.0.1: 04/11/2025: Patrick McLaren
// + Created Audio Manager, PlaySoundEffect

// Ver 0.0.2: 05/11/2025: Patrick McLaren
// + Added PlaySoundEffect overload
// + Created AudioClipScriptableObject

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager AudioInstance { get; private set; }
    public List<HonkSound> sfxList;
    public List<HonkSound> musicList;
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
    public void PlaySoundEffect(HonkSound audio, AudioSource otherSource = null, float volume = 1)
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
        otherSource.PlayOneShot(audio.AudioClip, volume);
        Debug.Log("Played Sound Effect");
    }

    public void PlaySoundEffect(EAudioType audioType, AudioSource otherSource = null, float volume = 1)
    {
        HonkSound audio = LookupAudio(audioType);
        if (audio)
        {
            PlaySoundEffect(audio, otherSource, volume * audio.defaultVolume);
        }
        else
        {
            Debug.LogError("Error: Audio Type Not Found");
        }
    }

    public void PlayMusic(HonkSound audio, float volume = 1, bool fadeIn = false)
    {
        if (source.isPlaying)
        {
            source.Stop();
        }
        source.clip = audio.AudioClip;
        source.Play();
        if (fadeIn)
        {
            float volumeLerp = 0.0f;
            while (volumeLerp < volume * audio.defaultVolume)
            {
                volumeLerp = MathUtils.LerpTo(2.0f, 0.0f, volume * audio.defaultVolume, Time.deltaTime);
                source.volume = volumeLerp;
            }
        }
        else
        {
            source.volume = volume * audio.defaultVolume;
        }
    }

    public void PlayMusic(EAudioType audioType, float volume = 1, bool fadeIn = false)
    {
        HonkSound music = LookupMusic(audioType);
        if (music)
        {
            PlayMusic(music, volume * music.defaultVolume, fadeIn);
        }
        else
        {
            Debug.LogError("Error: Music Type Not Found");
        }
    }

    public void StopMusic(bool fadeOut = false)
    {
        if (fadeOut)
        {
            source.volume = MathUtils.LerpTo(2.0f, source.volume, 0.0f, Time.deltaTime);
        }
        source.Stop();
    }

    private HonkSound LookupAudio(EAudioType audioType)
    {
        HonkSound audio = null;
        var audioList = sfxList.Where(x => x.AudioType == audioType);
        if (audioList.Any())
        {
            audio = audioList.First();
        }
        return audio;
    }

    private HonkSound LookupMusic(EAudioType audioType)
    {
        HonkSound music = null;
        var musList = musicList.Where(x => x.AudioType == audioType);
        if (musList.Any())
        {
            music = musList.First();
        }
        return music;
    }
}
