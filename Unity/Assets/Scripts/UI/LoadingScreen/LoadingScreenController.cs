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
// + Comics that have already been shown to the player no longer load.
// + Displays comics in 2x2 instead of one after the other

public class LoadingScreenController : MonoBehaviour
{
    private ComicCutsceneManager comicManager;
    private InputAction interaction;

    private UIDocument LoadingBarUI;
    private VisualElement LoadingBarMask;
    private VisualElement ComicImage;
    private VisualElement ComicTopLeft;
    private VisualElement ComicBottomRight;
    private VisualElement ComicTopRight;
    private VisualElement ComicBottomLeft;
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
            ComicTopLeft = LoadingBarUI.rootVisualElement.Q("ComicTopLeft");
            ComicTopRight = LoadingBarUI.rootVisualElement.Q("ComicTopRight");
            ComicBottomLeft = LoadingBarUI.rootVisualElement.Q("ComicBottomLeft");
            ComicBottomRight = LoadingBarUI.rootVisualElement.Q("ComicBottomRight");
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
        UpdateLoadingScreenComic();
    }

    private void UpdateLoadingScreenComic()
    {
        if (ComicImage != null && comicManager.shouldImageBeLoaded)
        {
            // load first image
            ComicTopLeft.style.backgroundImage = comicManager.currentImageList[0];
            if (comicManager.currentImageIndex >= 1)
            {
                ComicTopRight.style.backgroundImage= comicManager.currentImageList[1];
            }
            if (comicManager.currentImageIndex >= 2)
            {
                ComicBottomLeft.style.backgroundImage = comicManager.currentImageList[2];
            }
            if (comicManager.currentImageIndex >= 3)
            {
                ComicBottomRight.style.backgroundImage = comicManager.currentImageList[3];
            }
        }
        else if (!comicManager.shouldImageBeLoaded)
        {
            ComicTopLeft.style.backgroundImage = null;
            ComicTopRight.style.backgroundImage = null;
            ComicBottomLeft.style.backgroundImage = null;
            ComicBottomRight.style.backgroundImage = null;
        }

        if (interaction.WasPressedThisFrame() && comicManager.shouldImageBeLoaded)
        {
            comicManager.AdvancePage();
        }
    }
}
