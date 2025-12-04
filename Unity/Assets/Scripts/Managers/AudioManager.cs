using System.Collections.Generic;
using System.Linq;
using AudioEnums;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Assertions.Must;

// File Created: November 4th, 2025
// Author: Patrick McLaren
// This file will handle audio input and output in regards to sound effects, music, etc.
// This is a singleton and will persist throughout the game.

// Ver 0.0.1: 04/11/2025: Patrick McLaren
// + Created Audio Manager, PlaySoundEffect

// Ver 0.0.2: 05/11/2025: Patrick McLaren
// + Added PlaySoundEffect overload
// + Created AudioClipScriptableObject

// Ver 0.0.3: 06/11/2025: Patrick McLaren
// - Removed all three Lookup functions for each list and combined them into a generic function called LookupAudio()

// Ver 0.0.4: 02/12/2025: Michael Vogl
// + Looked through script and determined what logic was missing to prevent audio adjustment from working
// + Began stripping out half-implemented implementation falling back on a single audio source

// Ver 0.0.5: 03/12/2025: Michael Vogl
// + Wrote code to set the volume of the audio source based on the audio category
// + Fixed bug where audio volume was being recursively set to three different values in three different places per frame
// + 


[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public enum EFadeState
    {
        Mute,
        FadeIn,
        Playing,
        FadeOut
    }

    [SerializeField]private float fadeInDuration = 3.0f;
    [SerializeField]private float fadeOutDuration = 3.0f;
    public static AudioManager AudioInstance { get; private set; }

    public List<HonkSound> sfxList;
    public List<HonkSound> musicList;
    public List<HonkSound> uiList;

    public AudioSource sfxSource;
    public AudioSource musicSource;
    public AudioSource uiSource;

    private EFadeState sfxFadeState = EFadeState.Mute;
    private EFadeState musicFadeState = EFadeState.Mute;
    private EFadeState uiFadeState = EFadeState.Mute;

    public float volumeSFX { get; set; }
    public float volumeMusic { get; set; }
    public float volumeUI { get; set; }

    private float fadePct = 0.0f;

    public class HonkAudioMixer
    {
        public float volumeCurrent;
        public float volumeMax;
        public AudioSource audioSource;

        float fadePercent;
        protected EFadeState fadeState;
        EAudioCategory audioCategory;

        public HonkAudioMixer(AudioSource newSource)
        {
            fadeState = EFadeState.Mute;
            fadePercent = 0.0f;
            volumeCurrent = 1.0f;
            volumeMax = 1.0f;
            audioSource = newSource;
        }

        void UpdateFadeSate()
        {

        }

        public void SetFadeState(EFadeState newState)
        {
            
        }
    }

    private void Awake()
    {
        HonkAudioMixer themix = new HonkAudioMixer(sfxSource);

        if (AudioInstance != null && AudioInstance != this)
        {
            Destroy(this);
        }
        else
        {
            AudioInstance = this;
        }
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
                source.Stop();
                Fade(0.0f, source);
                break;
            case EFadeState.FadeIn:
                if (source.isPlaying == false) { source.Play(); }
                fadePct = Mathf.Clamp(fadePct, 0.0f, 1.0f);
                Fade(fadePct, source);
                fadePct += Time.deltaTime * (1 / fadeInDuration);
                if (fadePct >= 1.0f) { fadeState = EFadeState.Playing; }
                break;
            case EFadeState.FadeOut:
                fadePct = Mathf.Clamp(fadePct, 0.0f, 1.0f);
                Fade(fadePct, source);
                fadePct -= Time.deltaTime * (1 / fadeOutDuration);
                if (fadePct <= 0.0f) { fadeState = EFadeState.Mute; }
                break;
            case EFadeState.Playing:
                Fade(1.0f, source);
                break;
        }
    }

    private void Fade(float pct, AudioSource source, float maxVolume = 1.0f)
    {
        source.volume = Mathf.Lerp(0.0f, maxVolume, pct);
    }

    public void PlaySoundEffect(HonkSound audio, AudioSource audioSource = null)
    {
        Debug.Log("Start Sound Efffect");
        // First check if an audio source was passed into the function. If not, use the default source.
        if (!audioSource)
        {
            audioSource = sfxSource;
            Debug.Log("Using Default Audio Source");
        }
        // Play the sound effect
        audioSource.enabled = true;
        
        sfxFadeState = EFadeState.Playing;
        audioSource.clip = audio.audioClip;
        audioSource.Play();
        Debug.Log("Played Sound Effect");
    }

    public void PlaySoundEffect(AudioLookupData audioLookupData, bool fadeIn = false)
    {
        
        HonkSound audio = LookupAudio(audioLookupData, sfxList);

        if (!audio)
        {
            Debug.LogError("Audio Manager Error: Audio Clip not found for " + audioLookupData.ToString());
            return;
        }

        AudioSource audioSource = GetAudioSource(audioLookupData);

        if (!audioSource)
        {
            Debug.LogError("Audio Manager Error: No Audio Source found for " + audioLookupData.ToString());
            return;
        }

        if (fadeIn)
        {
            sfxFadeState = EFadeState.FadeIn;
        }

        PlaySoundEffect(audio, audioSource);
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

    //Checks which audio source to use based on the category of sound effect
    AudioSource GetAudioSource(AudioLookupData audioLookupData)
    {
        switch (audioLookupData.audioCategory)
        {
            case EAudioCategory.Music:
                return musicSource;
            case EAudioCategory.UI:
                return uiSource;
            case EAudioCategory.SFX:
            default:
                return sfxSource;
        }
    }

    void SetVolumeBySource(AudioSource audioSource, float audioClipVolume = 1.0f)
    {
        if (audioSource == uiSource)
        {
            audioSource.volume = audioClipVolume * volumeUI;
        }
        else if (audioSource == musicSource)
        {
            audioSource.volume = audioClipVolume * volumeMusic;
        }
        else
        {
            audioSource.volume = audioClipVolume * volumeSFX;
        }
    }

    /*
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
        HonkSound music = LookupAudio(audioType, musicList);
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
    */
    /*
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
        HonkSound ui = LookupAudio(audioType, uiList);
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
    */

    private HonkSound? LookupAudio(AudioLookupData audioLookupData, List<HonkSound> sounds)
    {
        HonkSound sound = null;

        var categorySoundList = sounds.Where(x => x.audioTagCategory == audioLookupData.audioCategory);
        if (!categorySoundList.Any())
            return null;

        var entitySoundList = sounds.Where(x => x.audioTagEntity == audioLookupData.audioEntity);
        if (!entitySoundList.Any())
            return null;

        var actionSoundList = sounds.Where(x => x.audioTagAction == audioLookupData.audioAction);
        if (!actionSoundList.Any())
            return null;

        sound = actionSoundList.First();

        return sound;
    }
}
