using System;
using System.Collections.Generic;
using System.Linq;
using AudioEnums;
using Unity.Behavior;
using UnityEngine;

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

// Ver 0.1.0: 04/12/2025: Michael Vogl
// + Added HonkAudioMixer class
// + Stripped out old sound source players and duplicated code, amalgamating them into HonkAudioMixer
// + Rewrote fading logic to take the master volume into account
// + Changed volumeSFX, volumeMuisc and volumeUI to { get; set; } which set the volume of their respective audio mixers to value * volumeMaster
// + Switched EFadeState to EPlayState
// - Removed old UpdateSoundPlayer() function
// - Removed fadePct from legacy audio manager
// - Removed SetVolumeBySource
// - Removed StopUISound, PlayUISound, PlayUISound, StopMusic, PlayMusic, PlayMusic and PlaySoundEffect
// + Added comments to all new functions
// + Advanced version number since this is a complete rewrite
// + Made three AudioSource components required under RequireComponent
// + Added inspector headers

// Ver 0.1.1: 03/27/2026: Michael Vogl
// + Audio lookup now takes from the correct list
// + Audio lookup picks a random sound effect if the lambda returns multiple

// Ver 0.1.3: 03/31/2026: Michael Vogl
// + Added PlaySoundRecursive function and PlaySoundEffectRecursive functions
// + Rewrote LookupAudio function to properly look through the sounds
// + PlaySound now modulates the pitch randomly
// + Wrote GetStepSoundPerBiome function

[RequireComponent(typeof(AudioSource), typeof(AudioSource), typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public enum EPlayState
    {
        Mute,
        FadeIn,
        Playing,
        FadeOut
    }

    public static AudioManager AudioInstance { get; private set; }

    [Header("Sound Definition Lists")]
    public List<HonkSound> sfxList;
    public List<HonkSound> musicList;
    public List<HonkSound> uiList;

    public float volumeMaster;
    public float volumeSFX      { get { return sfxMixer.volumeMax;      }   set { sfxMixer.volumeMax = value * volumeMaster;   } }
    public float volumeMusic    { get { return musicMixer.volumeMax;    }   set { musicMixer.volumeMax = value * volumeMaster; } }
    public float volumeUI       { get { return uiMixer.volumeMax;       }   set { uiMixer.volumeMax = value * volumeMaster;    } }

    [Header("Audio Mixers")]
    public HonkAudioMixer sfxMixer;
    public HonkAudioMixer musicMixer;
    public HonkAudioMixer uiMixer;

    [System.Serializable]
    public class HonkAudioMixer
    {
        public AudioSource audioSource;

        [HideInInspector] public EAudioCategory audioCategory { get; set; }
        [HideInInspector] public float volumeCurrent;
        [HideInInspector] public float lastPlayTime = -999f;
        [HideInInspector] public AudioClip lastClipPlayed = null;
        
        public float volumeMax;

        EPlayState myState;
        bool willFade;

        /* Constructor for an AudioMixer 
         * -The audioSource and audioCategory are the only things which have to be set in the inspector */
        public HonkAudioMixer(AudioSource newSource)
        {
            myState = EPlayState.Mute;
            volumeCurrent = 0.0f;
            volumeMax = 1.0f;
            audioSource = newSource;
            willFade = false;
        }

        /* Function to play the sound
         * -If we're fading the sound in, we've got to set the state to EPlayState.FadeIn so that the volume goes up smoothly
         * -Otherwise, set the volume to max and go straight to the playings state
         * -Modulates pitch for a little pizazz and hoo-ah
         * *Does not fade by default                                                                                        */
        public void PlaySound(AudioClip soundToPlay, bool fadeIn = false, float volume = 1.0f)
        {
            if (fadeIn)
            {
                myState = EPlayState.FadeIn;
                willFade = true;
            }
            else
            {
                myState = EPlayState.Playing;
                audioSource.volume = volumeMax;
                willFade = false;
            }

            audioSource.pitch = UnityEngine.Random.Range(0.80f,1.20f);;
            audioSource.PlayOneShot(soundToPlay, volume);
        }

        /* Plays a sound repeatedly at a controlled interval without overlapping every frame.
        * Returns true if the sound was actually played. */
        public bool PlaySoundRecursive(AudioClip soundToPlay, float repeatInterval, float volume = 1.0f, bool fadeIn = false)
        {
            if (soundToPlay == null)
                return false;

            if (Time.time < lastPlayTime + repeatInterval)
                return false;

            lastPlayTime = Time.time;
            lastClipPlayed = soundToPlay;

            PlaySound(soundToPlay, fadeIn, volume);
            return true;
        }

        /* Function to stop the sound
         * If the sound currently being played was faded in our the fadeOut flag is set, this sound will be faded out instead of muted */
        public void StopSound(bool fadeOut = false)
        {
            if (willFade || fadeOut)
            {
                myState = EPlayState.FadeOut;
            }
            else
            {
                audioSource.Stop();
                myState = EPlayState.Mute;
            }
        }

        /* Primary update function for the Audio Mixer 
         * -Fade in the Audio Source
         * -Fade out the Audio Source               */ 
        public void UpdateAudioMixer()
        {
            switch (myState)
            {
                //If the audio source's volume is within 5% of the max volume, then just set it to 1 and stop fading
                case EPlayState.FadeIn:

                    audioSource.volume = Mathf.Lerp(volumeCurrent, volumeMax, Time.deltaTime * 3.0f);

                    if (audioSource.volume > (volumeMax * 0.95f))
                    {
                        audioSource.volume = volumeMax;
                        myState = EPlayState.Playing;
                    }

                    if (!audioSource.isPlaying)
                        audioSource.Play();

                    break;

                //If the audio source's volume is within 5% of the min volume, then just set it to 0 and stop fading
                case EPlayState.FadeOut:

                    audioSource.volume = Mathf.Lerp(volumeCurrent, 0, Time.deltaTime * 3.0f);

                    if (audioSource.volume < 0.05f)
                    {
                        audioSource.volume = 0;
                        myState = EPlayState.Mute;

                        audioSource.Stop();
                    }

                    break;

                //Do nothing!
                case EPlayState.Mute:
                default:
                    break;
            }
        }
    }

    /* Awake() runs to prevent duplicate singleton isntances */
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

        sfxMixer.audioCategory = EAudioCategory.SFX;
        musicMixer.audioCategory = EAudioCategory.Music;
        uiMixer.audioCategory = EAudioCategory.UI;
    }

    /* Calls update on each of the audio sources */
    private void Update()
    {
        sfxMixer.UpdateAudioMixer();
        uiMixer.UpdateAudioMixer();
        musicMixer.UpdateAudioMixer();
    }

    public void PlaySoundEffect(AudioLookupData audioLookupData, bool fadeIn = false)
    {
        if (audioLookupData.audioEntity == EAudioEntity.Disabled)
            return;

        HonkSound audio;
        switch (audioLookupData.audioCategory)
        {
            case EAudioCategory.SFX:
                audio = LookupAudio(audioLookupData, sfxList);
                break;
            case EAudioCategory.UI:
                audio = LookupAudio(audioLookupData, uiList);
                break;
            case EAudioCategory.Music:
                audio = LookupAudio(audioLookupData, musicList);
                break;
            default:
                Debug.LogWarning("Y'all are impossible.\nNo audio category");
                audio = null;
                break;
        }

        if (!audio)
        {
            Debug.LogError("Audio Manager Error: Audio Clip not found for " + audioLookupData.ToString());
            return;
        }

        if (!audio.isEnabled)
            return;

        HonkAudioMixer audioSource = GetAudioSource(audioLookupData);

        audioSource.PlaySound(audio.audioClip, fadeIn, audio.defaultVolume);
    }

    public bool PlaySoundEffectRecursive(AudioLookupData audioLookupData, float repeatInterval, bool fadeIn = false)
    {
        if (audioLookupData.audioEntity == EAudioEntity.Disabled)
            return false;

        HonkSound audio;
        switch (audioLookupData.audioCategory)
        {
            case EAudioCategory.SFX:
                audio = LookupAudio(audioLookupData, sfxList);
                break;
            case EAudioCategory.UI:
                audio = LookupAudio(audioLookupData, uiList);
                break;
            case EAudioCategory.Music:
                audio = LookupAudio(audioLookupData, musicList);
                break;
            default:
                Debug.LogWarning("Y'all are impossible.\nNo audio category");
                return false;
        }

        if (!audio)
        {
            Debug.LogError("Audio Manager Error: Audio Clip not found for " + audioLookupData.ToString());
            return false;
        }

        if (!audio.isEnabled)
            return false;

        HonkAudioMixer audioSource = GetAudioSource(audioLookupData);
        return audioSource.PlaySoundRecursive(audio.audioClip, repeatInterval, audio.defaultVolume, fadeIn);
    }

    /* Function to stop a sound from plyaing */
    public void StopSoundEffect(EAudioCategory audioCategory, bool fadeOut = false)
    {
        switch (audioCategory)
        {
            case EAudioCategory.SFX:
                sfxMixer.StopSound(fadeOut);
                break;
            case EAudioCategory.Music:
                musicMixer.StopSound(fadeOut);
                break;
            case EAudioCategory.UI:
                uiMixer.StopSound(fadeOut);
                break;
            default:
                break;
        }
    }

    //Checks which audio source to use based on the category of sound effect
    HonkAudioMixer GetAudioSource(AudioLookupData audioLookupData)
    {
        switch (audioLookupData.audioCategory)
        {
            case EAudioCategory.Music:
                return musicMixer;
            case EAudioCategory.UI:
                return uiMixer;
            case EAudioCategory.SFX:
            default:
                return sfxMixer;
        }
    }

    private HonkSound? LookupAudio(AudioLookupData audioLookupData, List<HonkSound> sounds)
    {
        var matchingSounds = sounds.Where(x =>
        x.audioTagCategory == audioLookupData.audioCategory &&
        x.audioTagEntity == audioLookupData.audioEntity &&
        x.audioTagAction == audioLookupData.audioAction);

        if (!matchingSounds.Any())
            return null;

        int index = UnityEngine.Random.Range(0, matchingSounds.Count());
        return matchingSounds.ElementAt(index);
    }

    //Returns the AudioLookupData to get the step sound of a corresponding entity per biome
    public AudioLookupData GetStepSoundPerBiome(EAudioEntity entity)
    {
        switch (GameManager.Instance.currentBiome)
        {
            case EBiome.Tundra:
                return new AudioLookupData(entity, EAudioAction.StepSnow);
            case EBiome.StJohn:
                return new AudioLookupData(entity, EAudioAction.StepConcrete);
            case EBiome.Forest:
            case EBiome.MAX:
            default:
                return new AudioLookupData(entity, EAudioAction.StepGrass);
        }
    }

    //Plays the entity sound
    public void PlayEntitySound(BlackboardVariable<GameObject> Agent, EAudioEntity audioEntity, EAudioAction action)
    {
        EAudioEntity myAudioEntity = EAudioEntity.None;
        if (audioEntity == EAudioEntity.None)
        {
            myAudioEntity = Agent.Value.GetComponent<EnemyObject>().honkEntity.myDefinition.myAudioEntity;
            if (myAudioEntity != EAudioEntity.None && myAudioEntity != EAudioEntity.Disabled)
            {
                AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(myAudioEntity, action));
            }
        }
        else
        {
            AudioManager.AudioInstance.PlaySoundEffect(new AudioLookupData(audioEntity, action));
        }
        
        return;
    }

    public void PlayEntityFootstep(BlackboardVariable<GameObject> Agent, EAudioEntity audioEntity, float interval)
    {
        EAudioEntity myAudioEntity = EAudioEntity.None;
        if (audioEntity == EAudioEntity.None)
        {
            try
            {
                myAudioEntity = Agent.Value.GetComponent<EnemyObject>().honkEntity.myDefinition.myAudioEntity;    
            }
            catch (Exception e)
            {
                Debug.LogError(e + " | No go audio for " + Agent.Value.name);
            }
            
            if (myAudioEntity != EAudioEntity.None && myAudioEntity != EAudioEntity.Disabled)
            {
                AudioManager.AudioInstance.PlaySoundEffectRecursive(AudioManager.AudioInstance.GetStepSoundPerBiome(myAudioEntity), interval);
            }
            else
            {
                Debug.LogError("myAudioEntity and audioEntity was null");
            }
        }
        else
        {
            AudioManager.AudioInstance.PlaySoundEffectRecursive(AudioManager.AudioInstance.GetStepSoundPerBiome(audioEntity), interval);
        }
        
        return;
    }
}