// File Created: 25/09/2025
// Author: Michael Vogl
// Script to manage intro video playback.
//
// Ver. 0.01: 25/09/2025: Michael Vogl
// +Wrote struct for IntroVideo, containing a videoclip and a bool to check whether or not a video is skippable
// +Wrote coroutine to play videos
// +Wrote function to skip all

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using AudioEnums;
using UnityEngine.InputSystem;

[System.Serializable]
public struct IntroVideo
{
    public VideoClip video;
    //public bool skippable;
}

public class IntroManager : MonoBehaviour
{
    public List<IntroVideo> introVideos;
    public VideoPlayer videoPlayer;
    private InputAction SkipVideosAction;

    private void Start()
    {
        SkipVideosAction = PlayerInputManager.Instance.PlayerInputComponent.actions["Interact"];
        StartCoroutine(PlayVideos());
    }

    private void Update()
    {
        if (SkipVideosAction != null)
        {
            if (SkipVideosAction.WasPerformedThisFrame())
            {
                StopCoroutine(PlayVideos());
                SkipAll();
            }
        }
        else
        {
            Debug.Log("SkipAction isn't real");
        }
    }

    void SkipAll()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    IEnumerator PlayVideos()
    {
        yield return new WaitForSeconds(1.5f);

        foreach (IntroVideo video in introVideos)
        {
            videoPlayer.clip = video.video;
            videoPlayer.Play();

            Debug.Log("Playing video " + video.video.name + " for " + video.video.length + " seconds");

            yield return new WaitForSeconds((float)video.video.length);
        }

        yield return new WaitForSeconds(1.5f);

        SkipAll();
    }
}