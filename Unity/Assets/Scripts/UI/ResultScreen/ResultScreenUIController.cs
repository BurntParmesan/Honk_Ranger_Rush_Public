using HonkSceneTools;
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Button = UnityEngine.UIElements.Button;

// File Created: ??
// Author: Felix Turgeon
// A controller for the results screen
//
// Ver 0.1: 11/03/2026: Felix Turgeon
// + Added support for victory screen
//
// Ver 0.1: 05/04/2026: Felix Turgeon
// + fixed saving bug. is anyone even gonna read this? like it's the last day of the project? why bother writing these anymore?
public class ResultScreenUIController : MonoBehaviour
{
    private UIDocument ResultScreenUI;
    VisualElement DeathScreenV2;
    bool comicInProgress = false;
    VisualElement InteractionKeybind;
    InputAction InteractAction;
    InputAction AttackAction;
    bool hasButtonBeenPressed = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    void OnEnable()
    {
        if (TryGetComponent<UIDocument>(out ResultScreenUI))
        {
            DeathScreenV2 = ResultScreenUI.rootVisualElement.Q("DeathScreenV2");

            ResultScreenUI.rootVisualElement.Q<Button>("NewRunButton").clicked += StartNewRun;
            ResultScreenUI.rootVisualElement.Q<Button>("BackToMenuButton").clicked += ReturnToMainMenu;
            ResultScreenUI.rootVisualElement.Q<Button>("ContinueButton").clicked += ShowEndComic;
            InteractionKeybind = ResultScreenUI.rootVisualElement.Q("InteractionKeybind");

        }

    }
    // Update is called once per frame
    void Update()
    {
        if (comicInProgress)
        {
            if (InteractAction.WasPerformedThisFrame() || AttackAction.WasPressedThisFrame())
            {
                comicInProgress = false;
                GameManager.Instance.LoadScene(HonkSceneTools.HonkScenes.Menu, false, SaveBeforeLoad: true);
            }
        }
    }

    public void ShowDeathScreen(bool victory = false)
    {
        SaveManager.Instance.TrySaveData("SaveData", "RunInProgress", false);
        SaveManager.Instance.TriggerSaveData(true, true);
        DeathScreenV2.AddToClassList("VisibleScreen");
        ResultScreenUI.rootVisualElement.Q("GreyOverlay").AddToClassList("VisibleOverlay");
        var Headline = (DeathScreenV2.Q("Headline") as Label);
        var Subtitle = (DeathScreenV2.Q("SubtitleText") as Label);

        var otherHeadline = (DeathScreenV2.Q("AltHeadline") as Label);
        var otherSubtitle = (DeathScreenV2.Q("AltBody") as Label);
        var allMainHeadlines = Resources.LoadAll<NewsHeadlineDefinition>("").Where(x => x.isMain && x.isVictorious == victory).ToArray();
        var allSubHeadlines = Resources.LoadAll<NewsHeadlineDefinition>("").Where(x => x.isMain == false && x.isVictorious == victory).ToArray();
        NewsHeadlineDefinition mainHeadline = allMainHeadlines[UnityEngine.Random.Range(0, (allMainHeadlines.Length))];
        NewsHeadlineDefinition subHeadline = allSubHeadlines[UnityEngine.Random.Range(0, (allSubHeadlines.Length))];
        
        string Biome = GameManager.Instance.currentBiome.ToString();
        Headline.text = StringFormat(mainHeadline.headline, new { Biome }).ToUpper();
        Subtitle.text = StringFormat(mainHeadline.bodyText, new { Biome });

        otherHeadline.text = StringFormat(subHeadline.headline, new { Biome }).ToUpper();
        otherSubtitle.text = StringFormat(subHeadline.bodyText, new { Biome });

        StartCoroutine(ResizeFontSizes(Headline,Subtitle));
        //iterate through every score in the scoreList and check if it is a new highscore or not
        //add a new item to the list for the score entry, with the deets
        Type ScoreDataType = typeof(ScoreData);
        FieldInfo[] fields = ScoreDataType.GetFields();
        TypedReference structRef = __makeref( ScorekeeperManager.Instance.runScoreData);

        foreach (FieldInfo field in fields)
        {
            ScoreboardEntryControl entry = new ScoreboardEntryControl();
            entry.ScoreDisplayName = field.GetCustomAttribute<ScoreDataAttribute>().Name;
            entry.ScoreValue =  Convert.ToString(field.GetValueDirect(structRef));
            entry.ScorePoints = Convert.ToString(Convert.ToDouble(field.GetValueDirect(structRef)) * field.GetCustomAttribute<ScoreDataAttribute>().PointsPerValue);
            if (ScorekeeperManager.Instance.hasHighscore)
            {
                TypedReference highscoreStructRef = __makeref(ScorekeeperManager.Instance.HighScoreData);

                entry.IsBest = Convert.ToDouble(field.GetValueDirect(structRef)) > Convert.ToDouble(field.GetValueDirect(highscoreStructRef));

            }
            DeathScreenV2.Q("ScoreList").Add(entry);
        }
        (DeathScreenV2.Q("FinalScore") as Label).text = Convert.ToString(ScorekeeperManager.Instance.GetFinalScore());
        //show player stats in second panel
        DeathScreenV2.Q("StatsWindowContainer").dataSource = GameManager.Instance.PlayerInstance.entityStats;

        if (victory)
        {
            ResultScreenUI.rootVisualElement.Q<Button>("NewRunButton").style.display = DisplayStyle.None;
            ResultScreenUI.rootVisualElement.Q<Button>("BackToMenuButton").style.display = DisplayStyle.None;
            ResultScreenUI.rootVisualElement.Q<Button>("ContinueButton").style.display = DisplayStyle.Flex;
            ResultScreenUI.rootVisualElement.Q<VisualElement>("VictoryComicPanelContainer").style.display = DisplayStyle.Flex;
            ResultScreenUI.rootVisualElement.Q<VisualElement>("VictoryComicPanelContainer").RemoveFromClassList("ComicContainerHidden");
            ResultScreenUI.rootVisualElement.Q<VisualElement>("VictoryComicPanelContainer").AddToClassList("ComicContainerVisible");
        }
        else
        {
            ResultScreenUI.rootVisualElement.Q<Button>("NewRunButton").style.display = DisplayStyle.Flex;
            ResultScreenUI.rootVisualElement.Q<Button>("BackToMenuButton").style.display = DisplayStyle.Flex;
            ResultScreenUI.rootVisualElement.Q<Button>("ContinueButton").style.display = DisplayStyle.None;
            ResultScreenUI.rootVisualElement.Q<VisualElement>("VictoryComicPanelContainer").style.display = DisplayStyle.None;
        }
    }

    public IEnumerator ResizeFontSizes(Label Headline,Label Subtitle)
    {
        while(Headline.contentRect.width <= 0.0f)
        {
            yield return null;
        }
        Headline.style.fontSize = 100;
        //gayass check to check if the font size needs to be changed
        while (Headline.worldBound.width > Headline.parent.worldBound.width)
        {
            Headline.style.fontSize = Headline.style.fontSize.value.value - 10;
            yield return null;
        }

        Subtitle.style.fontSize = 60;
        Subtitle.style.marginTop = Headline.style.fontSize.value.value;
        while (Subtitle.worldBound.width > Subtitle.parent.worldBound.width)
        {
            Subtitle.style.fontSize = Subtitle.style.fontSize.value.value - 10;
            yield return null;
        }
        DeathScreenV2.Q("StatWindowContainer").style.marginTop = Subtitle.style.fontSize.value.value + Headline.style.fontSize.value.value;

    }
    void ReturnToMainMenu()
    {
        if (!hasButtonBeenPressed)
        {
            ScorekeeperManager.Instance.OnAfterDeath();
            GameManager.Instance.LoadScene(HonkSceneTools.HonkScenes.Menu, false, SaveBeforeLoad: false);
            hasButtonBeenPressed = true;
        }
    }

    void StartNewRun()
    {
        if (!hasButtonBeenPressed)
        {
            ScorekeeperManager.Instance.OnAfterDeath();
            //im doing some workarounds here sorry
            GameManager.Instance.SetGameState(EGameState.MainMenu);
            GameManager.Instance.LoadScene(HonkScenes.Game, true, false);
        hasButtonBeenPressed = true;
        }

    }
    void ShowEndComic()
    {
        if (!hasButtonBeenPressed)
        {
            ScorekeeperManager.Instance.OnAfterDeath();
            ResultScreenUI.rootVisualElement.Q<VisualElement>("VictoryComicPanelContainer").AddToClassList("ComicContainerActive");
            ResultScreenUI.rootVisualElement.Q<VisualElement>("ComicContinueButton").AddToClassList("ComicContinueButtonVisible");
            InteractAction = PlayerInputManager.Instance.PlayerInputComponent.actions["Interact"];
            AttackAction = PlayerInputManager.Instance.PlayerInputComponent.actions["SlotA"];
            SetKeybind();
            comicInProgress = true;

            hasButtonBeenPressed = true;
        }
    }
    //stolen from https://stackoverflow.com/questions/51242089/c-sharp-dynamic-string-interpolation
    public string StringFormat(string input, object parameters)
    {
        var properties = parameters.GetType().GetProperties();
        var result = input;

        foreach (var property in properties)
        {
            result = result.Replace(
                $"{{{{{property.Name}}}}}",
                property.GetValue(parameters).ToString());
        }

        return result;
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
}
