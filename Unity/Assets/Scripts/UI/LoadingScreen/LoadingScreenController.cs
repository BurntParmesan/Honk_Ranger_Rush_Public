using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
// File Created: 17/10/2025
// Author: Félix Turgeon
// Handles the UI for the loading screen

// Version 0.0.2: 16/01/2026
// Author: Patrick McLaren
// Handles the comic panels that appear in the loading screen

// Version 0.0.3: 19/01/2026
// Author: Patrick McLaren
// Comics that have already been shown to the player no longer load.

public class LoadingScreenController : MonoBehaviour
{
    private ComicCutsceneManager comicManager;
    private InputAction interaction;

    private UIDocument LoadingBarUI;
    private VisualElement LoadingBarMask;
    private VisualElement ComicImage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interaction = InputSystem.actions["Attack"];
        comicManager = GameManager.Instance.gameObject.GetComponent<ComicCutsceneManager>();
    }
    private void OnEnable()
    {
        if (TryGetComponent<UIDocument>(out LoadingBarUI))
        {
            LoadingBarMask = LoadingBarUI.rootVisualElement.Q("Mask");
            ComicImage = LoadingBarUI.rootVisualElement.Q("ComicImage");
            if (comicManager != null) { comicManager.ResetComic(); }
        }
    }
    public void SetLoadingOperation(AsyncOperation op)
    {
        LoadingBarMask.dataSource = op;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateComic();
    }

    private void UpdateComic()
    {
        if (ComicImage != null && comicManager.currentImage != null && comicManager.shouldImageBeLoaded)
        {
            ComicImage.style.backgroundImage = comicManager.currentImage;
        }
        else if (!comicManager.shouldImageBeLoaded)
        {
            ComicImage.style.backgroundImage = null;
        }

        if (interaction.WasPressedThisFrame() && comicManager.shouldImageBeLoaded)
        {
            comicManager.AdvancePage();
        }
    }
}
