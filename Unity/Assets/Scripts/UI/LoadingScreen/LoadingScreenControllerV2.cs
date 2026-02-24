// File Created: 27/01/2026
// Author: Felix Turgeon
// Controls the revamped loading screen

// Ver 0.1: 31/01/2026: Felix Turgeon
// +Expanded class to include logic from ComicBookManager and LoadingScreenController

// Ver 0.2: 04/02/2026: Felix Turgeon
// +updated logic for picking biome

// Ver 0.3: 04/02/2026: Felix Turgeon
// +updated logic for picking biome
// +Moved things around to show comic after loading is done

// Ver 0.4: 13/02/2026: Patrick McLaren
// +Fixed bug where the comic can be fully skipped before the level is finished loading

// Ver 0.5: 16/02/2026: Felix Turgeon
// +added ability to continue cutscene with mouse click
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class LoadingScreenControllerV2 : MonoBehaviour
{
    UIDocument LoadingScreenDoc;
    LoadingScreenContentDefinition selectedDef;
    Label loadingText;
    VisualElement InteractionKeybind;
    InputAction InteractAction;
    InputAction SkipAction;
    InputAction AttackAction;
    bool IsLoadingComplete;
    bool WasActionPressed;
    bool SkipConfirmation;
    public float loadingDotBuffferMax = 5.0f;
    float loadingDotBuffer;
    int totalDots;
    public List<BiomeLoadingScreenInfo> biomeInfo;
    bool comicInProgress = false;
    bool showComicAfterLoad = false;
    BiomeLoadingScreenInfo currBiome;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    private void OnEnable()
    {
        TryGetComponent<UIDocument>(out LoadingScreenDoc);
        IsLoadingComplete = false;
        WasActionPressed = false;
        LoadingScreenDoc.rootVisualElement.Q("ContentContainer").dataSource = selectedDef;
        loadingText = LoadingScreenDoc.rootVisualElement.Q("LoadingText") as Label;
        InteractionKeybind = LoadingScreenDoc.rootVisualElement.Q("InteractionKeybind");
        InteractAction = PlayerInputManager.Instance.PlayerInputComponent.actions["Interact"];
        SkipAction = PlayerInputManager.Instance.PlayerInputComponent.actions["OpenInventory"];
        AttackAction = PlayerInputManager.Instance.PlayerInputComponent.actions["SlotA"];


        if (!InteractAction.enabled)
        {
            InteractAction.Enable();
        }
        if (!SkipAction.enabled)
        {
            SkipAction.Enable();
        }

    }
    // Update is called once per frame
    void Update()
    {
        if (IsLoadingComplete)
        {
            if (!WasActionPressed)
            {
                if (InteractAction.WasPerformedThisFrame() || AttackAction.WasPressedThisFrame())
                {
                    if (comicInProgress)
                    {
                        ShowNextComicPanel();
                    }
                    else
                    {
                        WasActionPressed = true;
                        DisableLoadingScreen();
                    }
                }
                if (SkipAction.WasPerformedThisFrame())
                {
                    if (IsLoadingComplete)
                    {
                        WasActionPressed = true;
                        DisableLoadingScreen();
                    }
                }
            }
        }
        else
        {
            loadingDotBuffer -= Time.deltaTime;
            if (loadingDotBuffer <= 0.0f)
            {
                if (totalDots < 3)
                {
                    totalDots++;
                    loadingText.text += ".";
                }
                else
                {
                    totalDots = 0;
                    loadingText.text = "Loading";
                }
                loadingDotBuffer = loadingDotBuffferMax;
            }
        }
    }
    public void EnableLoadingScreen(bool skipConfirmation = false, bool ShowBiomeCutscene = false)
    {
        loadingDotBuffer = loadingDotBuffferMax;
        SkipConfirmation = skipConfirmation;
        totalDots = 0;
        currBiome = biomeInfo.Where(x => x.biome == GameManager.Instance.currentBiome).FirstOrDefault();

        if(ShowBiomeCutscene)
        {
            //we're leaving a boss level, and headed to a new thang, get the next biome 
            currBiome = biomeInfo.Where(x => x.biome == GameManager.Instance.availableBiomeList.First()).FirstOrDefault();
        }

        LoadingScreenDoc.rootVisualElement.Q("BackgroundContainer").AddToClassList("BackgroundContainerActive");
        LoadingScreenDoc.rootVisualElement.Q("BackgroundContainer").RemoveFromClassList("BackgroundContainerInactive");
        showComicAfterLoad = ShowBiomeCutscene;
        comicInProgress = ShowBiomeCutscene;

        LoadingScreenDoc.rootVisualElement.Q("BackgroundContainer").style.backgroundImage = new StyleBackground(currBiome.background);

        loadingText.text = "Loading";
        InteractionKeybind.visible = false;

        //find a content, any content
        var allFacts = Resources.LoadAll<LoadingScreenContentDefinition>("");
        LoadingScreenDoc.rootVisualElement.Q("ContentContainer").dataSource = allFacts[Random.Range(0, (allFacts.Length - 1))];
        //make visible and trigger animations

        LoadingScreenDoc.rootVisualElement.Q("Header").AddToClassList("ContentHeaderActive");
        LoadingScreenDoc.rootVisualElement.Q("Header").RemoveFromClassList("ContentHeaderInactive");
        LoadingScreenDoc.rootVisualElement.Q("Body").AddToClassList("ContentBodyActive");
        LoadingScreenDoc.rootVisualElement.Q("Body").RemoveFromClassList("ContentBodyInactive");
        LoadingScreenDoc.rootVisualElement.Q("ContinueButton").AddToClassList("ContinueButtonActive");
        LoadingScreenDoc.rootVisualElement.Q("ContinueButton").RemoveFromClassList("ContinueButtonInactive");
        LoadingScreenDoc.rootVisualElement.Q("PhotoContainer").AddToClassList("PhotoActive");
        LoadingScreenDoc.rootVisualElement.Q("PhotoContainer").RemoveFromClassList("PhotoInactive");

        SetKeybind();
    }

    private void ShowNextComicPanel()
    {
        if (comicInProgress)
        {
            var inactivePanels = LoadingScreenDoc.rootVisualElement.Query(className: "ComicPanelInactive").ToList();
            if (inactivePanels.Any())
            {
                var target = inactivePanels.First();
                target.AddToClassList("ComicPanelActive");
                target.RemoveFromClassList("ComicPanelInactive");
                //move keybind to corner of panel

                //check if complete
                if (inactivePanels.Count() <= 1)
                {
                    comicInProgress = false;
                    if (IsLoadingComplete)
                    {
                        loadingText.text = "Start";
                    }
                    else
                    {
                        loadingText.text = "Loading";
                        InteractionKeybind.visible = false;
                    }
                }
            }
            else
            {
                comicInProgress = false;
                if (IsLoadingComplete)
                {
                    loadingText.text = "Start";

                }
                else
                {
                    loadingText.text = "Loading";
                    InteractionKeybind.visible = false;

                }
            }
        }
    }

    //call to tell loading screen that the loading is done, and that the prompt to start can appear
    public void LoadingComplete()
    {
        if (SkipConfirmation)
        {
            WasActionPressed = true;
            DisableLoadingScreen();
        }
        else
        {
            GameManager.Instance.PauseGame();

            if (showComicAfterLoad)
            {
                //show comic before unpausing


                comicInProgress = true;
                LoadingScreenDoc.rootVisualElement.Q("PhotoContainer").schedule.Execute(() =>
                {
                    LoadingScreenDoc.rootVisualElement.Q("ComicContainer").AddToClassList("ComicContainerActive");
                LoadingScreenDoc.rootVisualElement.Q("ComicContainer").RemoveFromClassList("ComicContainerInactive");
                LoadingScreenDoc.rootVisualElement.Q("ContinueButton").AddToClassList("ContinueButtonActive");
                LoadingScreenDoc.rootVisualElement.Q("ContinueButton").RemoveFromClassList("ContinueButtonInactive");
                LoadingScreenDoc.rootVisualElement.Q("Header").AddToClassList("ContentHeaderInactive");
                LoadingScreenDoc.rootVisualElement.Q("Header").RemoveFromClassList("ContentHeaderActive");
                LoadingScreenDoc.rootVisualElement.Q("Body").AddToClassList("ContentBodyInactive");
                LoadingScreenDoc.rootVisualElement.Q("Body").RemoveFromClassList("ContentBodyActive");
                LoadingScreenDoc.rootVisualElement.Q("PhotoContainer").AddToClassList("PhotoInactive");
                LoadingScreenDoc.rootVisualElement.Q("PhotoContainer").RemoveFromClassList("PhotoActive");
                LoadingScreenDoc.rootVisualElement.Q("BackgroundContainer").style.backgroundImage = new StyleBackground(currBiome.background);
                    loadingText.text = "Next page";
                    InteractionKeybind.visible = true;
                }).ExecuteLater(500);
                //load comic panels with data from currbiome, and set them to all be invisible
                LoadingScreenDoc.rootVisualElement.Query(className: "ComicPage").ForEach(x => { x.AddToClassList("ComicPanelInactive"); x.RemoveFromClassList("ComicPanelActive"); });
                for (int i = 0; i < currBiome.BiomeCutscene.Count; i++)
                {
                    if (LoadingScreenDoc.rootVisualElement.Q($"ComicPanel{i + 1}") != null)
                    {
                        LoadingScreenDoc.rootVisualElement.Q($"ComicPanel{i + 1}").style.backgroundImage = new StyleBackground(currBiome.BiomeCutscene[i]);
                    }
                }
                ShowNextComicPanel();
            }
            else
            {
                loadingText.text = "Start";
                InteractionKeybind.visible = true;
            }

            IsLoadingComplete = true;
        }
    }
    public void DisableLoadingScreen()
    {
        GameManager.Instance.UnpauseGame();
        GameManager.Instance.sceneLoaded = true;
        LoadingScreenDoc.rootVisualElement.Q("PhotoContainer").schedule.Execute(() =>
        {
            LoadingScreenDoc.rootVisualElement.Q("BackgroundContainer").AddToClassList("BackgroundContainerInactive");
            LoadingScreenDoc.rootVisualElement.Q("BackgroundContainer").RemoveFromClassList("BackgroundContainerActive");
            LoadingScreenDoc.rootVisualElement.Q("Header").AddToClassList("ContentHeaderInactive");
            LoadingScreenDoc.rootVisualElement.Q("Header").RemoveFromClassList("ContentHeaderActive");
            LoadingScreenDoc.rootVisualElement.Q("Body").AddToClassList("ContentBodyInactive");
            LoadingScreenDoc.rootVisualElement.Q("Body").RemoveFromClassList("ContentBodyActive");
            LoadingScreenDoc.rootVisualElement.Q("ContinueButton").AddToClassList("ContinueButtonInactive");
            LoadingScreenDoc.rootVisualElement.Q("ContinueButton").RemoveFromClassList("ContinueButtonActive");
            LoadingScreenDoc.rootVisualElement.Q("PhotoContainer").AddToClassList("PhotoInactive");
            LoadingScreenDoc.rootVisualElement.Q("PhotoContainer").RemoveFromClassList("PhotoActive");
            LoadingScreenDoc.rootVisualElement.Q("ComicContainer").AddToClassList("ComicContainerInactive");
            LoadingScreenDoc.rootVisualElement.Q("ComicContainer").RemoveFromClassList("ComicContainerActive");
        }).ExecuteLater(50);

        //disable this object
        LoadingScreenDoc.rootVisualElement.Q("PhotoContainer").schedule.Execute(() =>
        {
            gameObject.SetActive(false);
        }).ExecuteLater(500);
    }
    public void SetKeybind()
    {
        var bindingIndex = InteractAction.GetBindingIndex(InputBinding.MaskByGroup(PlayerInputManager.Instance.PlayerInputComponent.currentControlScheme));
        if (InteractAction != null)
        {
            string deviceLayout = "";
            string controlPath = "";
            var bindingStr = InteractAction.GetBindingDisplayString(bindingIndex, out deviceLayout, out controlPath);
            if (controlPath != null)
            {
                InteractionKeybind.Q<Label>("KeybindText").text = $"<sprite name=\"{controlPath}\" tint=1>";
            }
        }
    }

    [System.Serializable]
    public class BiomeLoadingScreenInfo
    {
        public EBiome biome;
        public Texture2D background;
        public List<Texture2D> BiomeCutscene;
    }
}

