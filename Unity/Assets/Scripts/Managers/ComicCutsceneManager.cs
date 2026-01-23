using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// File Created: 01/16/2026
// Author: Patrick McLaren
// This file will create and handle the logic for dealing with the comic cutscenes in loading screens.

// Ver 0.0.2: 19/01/2026
// Author: Patrick McLaren
// + Added code to unload the comic panels once they have already been seen.

// Ver 1.0.0: 23/01/2026
// Author: Patrick McLaren
// + Cleaned up redundant and useless code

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

    private InputAction advancePanel;

    [SerializeField] private Sprite advancePanelSpriteKeyboard;
    [SerializeField] private Sprite advancePanelSpriteController;

    [SerializeField] private List<Texture2D> introImageList;
    [SerializeField] private List<Texture2D> forestImageList;
    [SerializeField] private List<Texture2D> tundraImageList;
    [SerializeField] private List<Texture2D> cityImageList;
    public List<Texture2D> currentImageList { get; private set; }
    private ECutsceneType cutsceneType;
    public Texture2D currentImage { get; private set; }
    public int currentImageIndex { get; private set; }
    public float[] imageOpacities { get; private set; } = { 0, 0, 0, 0};
    public bool shouldImageBeLoaded { get; private set; } = true;
    public bool shouldAdvanceToLevel = false;
    public bool levelFinishedLoading = false;
    public bool comicCompleted = false;
    
    void Start()
    {
        UpdateCutsceneType(ECutsceneType.Intro);
        advancePanel = InputSystem.actions["Attack"];
    }

    void Update()
    {
        if (levelFinishedLoading && comicCompleted) { shouldAdvanceToLevel = true; } else { shouldAdvanceToLevel = false; }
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
        if (currentImageIndex >= currentImageList.Count) 
        { 
            currentImageIndex = currentImageList.Count - 1;
            comicCompleted = true;
        }
        currentImage = currentImageList[currentImageIndex];
        if (levelFinishedLoading && comicCompleted) { shouldAdvanceToLevel = true; } else { shouldAdvanceToLevel = false; }
    }

    public void ResetComic()
    {
        currentImageIndex = 0;
        currentImage = currentImageList[currentImageIndex];
        levelFinishedLoading = false;
    }

    public void ResetAllComics()
    {
        ResetComic();
        comicCompleted = false;
        for (int i = 0; i < imageOpacities.Length; i++)
        {
            imageOpacities[i] = 0;
        }
        SetBiomeComicVisible(true);
        UpdateCutsceneType(ECutsceneType.Intro);
    }
    public void SetBiomeComicVisible(bool visible)
    {
        shouldImageBeLoaded = visible;
    }

    public float AnimateImageOpacity(int panelIndex)
    {
        return imageOpacities[panelIndex] = Mathf.Lerp(imageOpacities[panelIndex], 1, Time.deltaTime);
    }

    public Sprite GetPanelAdvanceGlyph(bool isController)
    {
        if (isController)
        {
            return advancePanelSpriteController;
        }
        else
        {
            return advancePanelSpriteKeyboard;
        }
    }
}