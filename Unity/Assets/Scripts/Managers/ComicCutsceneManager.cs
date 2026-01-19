using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// File Created: 01/16/2026
// Author: Patrick McLaren
// This file will create and handle the logic for dealing with the comic cutscenes in loading screens.

public enum ECutsceneType
{
    Null,
    Intro,
    Forest,
    Tundra,
    City
}

public class ComicCutsceneManager : MonoBehaviour
{
    public static ComicCutsceneManager ComicInstance { get; private set; }

    [SerializeField] private List<Texture2D> introImageList;
    [SerializeField] private List<Texture2D> forestImageList;
    [SerializeField] private List<Texture2D> tundraImageList;
    [SerializeField] private List<Texture2D> cityImageList;
    private List<Texture2D> currentImageList;
    private List<bool> hasComicBeenLoaded = new List<bool>{ false, false, false, false };
    private ECutsceneType cutsceneType;
    public Texture2D currentImage { get; private set; }
    private int currentImageIndex;
    public bool shouldImageBeLoaded { get; private set; } = true;
    
    void Start()
    {
        UpdateCutsceneType(ECutsceneType.Intro);
    }

    public void UpdateCutsceneType(ECutsceneType newCutsceneType)
    {
        if (cutsceneType != newCutsceneType)
        {
            SetBiomeComicVisible(true);
            cutsceneType = newCutsceneType;

            switch (cutsceneType)
            {
                case ECutsceneType.Intro:
                    currentImageList = introImageList;
                    break;
                case ECutsceneType.Forest:
                    currentImageList = forestImageList;
                    break;
                case ECutsceneType.Tundra:
                    currentImageList = tundraImageList;
                    break;
                case ECutsceneType.City:
                    currentImageList = cityImageList;
                    break;
                default:
                    Debug.LogError("Error: Invalid Cutscene Type");
                    break;
            }

            currentImage = currentImageList[0];
        }
    }

    public void AdvancePage()
    {
        currentImageIndex++;
        if (currentImageIndex >= currentImageList.Count) { currentImageIndex = 0; }
        currentImage = currentImageList[currentImageIndex];
    }

    public void ResetComic()
    {
        currentImageIndex = 0;
        currentImage = currentImageList[currentImageIndex];
    }

    public void SetBiomeComicVisible(bool visible)
    {
        shouldImageBeLoaded = visible;
    }
}