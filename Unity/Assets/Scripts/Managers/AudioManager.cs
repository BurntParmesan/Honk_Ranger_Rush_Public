using System.Collections.Generic;
using System.Linq;
using AudioEnums;
using HonkSettings;
using NUnit.Framework;
using UnityEditor.Rendering.HighDefinition;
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
    private enum EFadeState
    {
        Mute,
        FadeIn,
        Playing,
        FadeOut
    }

    public float fadeInDuration = 3.0f;
    public float fadeOutDuration = 3.0f;
    public static AudioManager AudioInstance { get; private set; }
    public List<HonkSound> sfxList;
    public List<HonkSound> musicList;
    public List<HonkSound> uiList;
    public AudioSource sfxSource;
    private EFadeState sfxFadeState = EFadeState.Mute;
    public AudioSource musicSource;
    private EFadeState musicFadeState = EFadeState.Mute;
    public AudioSource uiSource;
    private EFadeState uiFadeState = EFadeState.Mute;

    private float fadePct = 0.0f;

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
        Debug.Log("Created audio manager");
    }

    private void Update()
    {
        UpdateSoundPlayer(sfxFadeState, sfxSource);
        UpdateSoundPlayer(musicFadeState, musicSource);
        UpdateSoundPlayer(uiFadeState, uiSource);
    }
    private void UpdateSoundPlayer(EFadeState fadeState, AudioSource source)
    {
        switch (fadeState)
        {
            case EFadeState.Mute:
                Debug.Log("Muted");
                source.Stop();
                source.volume = 0;
                break;
            case EFadeState.FadeIn:
                if (source.isPlaying == false) { source.Play(); }
                Debug.Log("Fade In" + fadePct);
                fadePct = Mathf.Clamp(fadePct, 0.0f, 1.0f);
                Fade(fadePct, source);
                fadePct += Time.deltaTime * (1 / fadeInDuration);
                if (fadePct >= 1.0f) { fadeState = EFadeState.Playing; }
                break;
            case EFadeState.FadeOut:
                Debug.Log("Fade Out");
                fadePct = Mathf.Clamp(fadePct, 0.0f, 1.0f);
                Fade(fadePct, source);
                fadePct -= Time.deltaTime * (1 / fadeOutDuration);
                if (fadePct <= 0.0f) { fadeState = EFadeState.Mute; }
                break;
            case EFadeState.Playing:
                Debug.Log("Playing");
                Fade(1.0f, source);
                break;
        }
    }

    private void Fade(float pct, AudioSource source, float maxVolume = 1.0f)
    {
        source.volume = Mathf.Lerp(0.0f, maxVolume, pct);
    }
    public void PlaySoundEffect(HonkSound audio, AudioSource otherSource = null, float volume = 1)
    {
        Debug.Log("Start Sound Efffect");
        // First check if an audio source was passed into the function. If not, use the default source.
        if (!otherSource)
        {
            otherSource = sfxSource;
            Debug.Log("Using Default Audio Source");
        }
        // Play the sound effect
        otherSource.enabled = true;
        otherSource.volume = volume;
        otherSource.clip = audio.AudioClip;
        otherSource.Play();
        Debug.Log("Played Sound Effect");
    }

    public void PlaySoundEffect(EAudioType audioType, AudioSource otherSource = null, float volume = 1, bool fadeIn = false)
    {
        HonkSound audio = LookupAudio(audioType);
        if (audio)
        {
            if (fadeIn)
            {
                sfxFadeState = EFadeState.FadeIn;
            }
            PlaySoundEffect(audio, otherSource, volume * audio.defaultVolume);
        }
        else
        {
            Debug.LogError("Error: Audio Type Not Found");
        }
    }

    public void StopSoundEffect(bool fadeIn)
    {
        if (fadeIn)
        {
            sfxFadeState = EFadeState.FadeOut;
        }
        else
        {
            sfxFadeState = EFadeState.Mute;
        }
    }

    public void PlayMusic(HonkSound audio, float volume = 1, bool fadeIn = false)
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
        }
        musicSource.clip = audio.AudioClip;
        if (fadeIn)
        {
            musicFadeState = EFadeState.FadeIn;
        }
        else
        {
            musicSource.volume = volume * audio.defaultVolume;
            musicFadeState = EFadeState.Playing;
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
            musicFadeState = EFadeState.FadeOut;
        }
        else
        {
            musicFadeState = EFadeState.Mute;
        }
    }

    // there probably won't ever be a time where we have to fade in/out a UI sound but whatever -Patrick M.
    public void PlayUISound(HonkSound audio, float volume = 1, bool fadeIn = false)
    {
        if (uiSource.isPlaying)
        {
            uiSource.Stop();
        }
        uiSource.clip = audio.AudioClip;
        if (fadeIn)
        {
            uiFadeState = EFadeState.FadeIn;
        }
        else
        {
            uiSource.volume = volume * audio.defaultVolume;
            uiFadeState = EFadeState.Playing;
        }
    }

    public void PlayUISound(EAudioType audioType, float volume = 1, bool fadeIn = false)
    {
        HonkSound ui = LookupMusic(audioType);
        if (ui)
        {
            PlayMusic(ui, volume * ui.defaultVolume, fadeIn);
        }
        else
        {
            Debug.LogError("Error: UISFX Type Not Found");
        }
    }

    public void StopUISound(bool fadeOut = false)
    {
        if (fadeOut)
        {
            uiFadeState = EFadeState.FadeOut;
        }
        else
        {
            uiFadeState = EFadeState.Mute;
        }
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

    private HonkSound LookupUI(EAudioType audioType)
    {
        HonkSound uiSound = null;
        var uiSoundList = uiList.Where(x => x.AudioType == audioType);
        if (uiSoundList.Any())
        {
            uiSound = uiSoundList.First();
        }
        return uiSound;
    }
}
