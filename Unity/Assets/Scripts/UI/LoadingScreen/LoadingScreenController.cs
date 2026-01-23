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

// Version 0.0.4: 21/01/2026
// Author: Patrick McLaren
// + Comics now fade in instead of just appearing
// + Cleaned up and simplified code, making the panels an array instead of four seperate variables

// Version 1.0.0: 23/01/2026
// Author: Patrick McLaren
// + Loading screen now auto-loads if there is no comic to display

public class LoadingScreenController : MonoBehaviour
{
    private ComicCutsceneManager comicManager;
    private InputAction interaction;

    private UIDocument LoadingBarUI;
    private VisualElement LoadingBarMask;
    private VisualElement ComicImage;
    private VisualElement[] ComicPanels = new VisualElement[4];
    private VisualElement ComicPromptLabel;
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
            ComicPanels[0] = LoadingBarUI.rootVisualElement.Q("ComicTopLeft");
            ComicPanels[1] = LoadingBarUI.rootVisualElement.Q("ComicTopRight");
            ComicPanels[2] = LoadingBarUI.rootVisualElement.Q("ComicBottomLeft");
            ComicPanels[3] = LoadingBarUI.rootVisualElement.Q("ComicBottomRight");
            ComicPromptLabel = LoadingBarUI.rootVisualElement.Q("ControlGlyph");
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
        if (GameManager.Instance.GetPlayer == null)
        {
            ComicPromptLabel.style.backgroundImage = null;
        }
        else if (ComicPromptLabel != null && comicManager.shouldImageBeLoaded)
        {
            ComicPromptLabel.style.backgroundImage = Background.FromSprite(comicManager.GetPanelAdvanceGlyph(GameManager.Instance.GetPlayer.controllerType == PlayerObject.ControllerType.KeyboardMouse));
        }
    }

    private void UpdateLoadingScreenComic()
    {
        if (ComicImage != null && comicManager.shouldImageBeLoaded)
        {
            // load first image
            UpdateLoadingScreenPanel(0);
            if (comicManager.currentImageIndex >= 1)
            {
                UpdateLoadingScreenPanel(1);
            }
            if (comicManager.currentImageIndex >= 2)
            {
                UpdateLoadingScreenPanel(2);
            }
            if (comicManager.currentImageIndex >= 3)
            {
                UpdateLoadingScreenPanel(3);
            }
        }
        else if (!comicManager.shouldImageBeLoaded)
        {
            for (int i = 0; i < ComicPanels.Length; i++)
            {
                ComicPanels[i].style.backgroundImage = null;
            }
        }

        if (interaction.WasPressedThisFrame() && comicManager.shouldImageBeLoaded)
        {
            comicManager.AdvancePage();
            if (GameManager.Instance != null && comicManager.shouldAdvanceToLevel)
            {
                GameManager.Instance.OnSceneLoaded();
            }
        }
    }

    private void UpdateLoadingScreenPanel(int panelIndex)
    {
        VisualElement panel = ComicPanels[panelIndex];
        IStyle style = panel.style;
        style.backgroundImage = comicManager.currentImageList[panelIndex];
        style.opacity = comicManager.AnimateImageOpacity(panelIndex);
    }

}
