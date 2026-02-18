using StatList;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.UIElements;
using Button = UnityEngine.UIElements.Button;

public class ResultScreenUIController : MonoBehaviour
{
    private UIDocument ResultScreenUI;
    VisualElement DeathScreen;
    VisualElement DeathScreenV2;
    VisualElement WinScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    void OnEnable()
    {
        if (TryGetComponent<UIDocument>(out ResultScreenUI))
        {
            DeathScreen = ResultScreenUI.rootVisualElement.Q("DeathScreen");
            DeathScreenV2 = ResultScreenUI.rootVisualElement.Q("DeathScreenV2");
            WinScreen = ResultScreenUI.rootVisualElement.Q("WinScreen");

            ResultScreenUI.rootVisualElement.Query<Button>("BackToMenuButton").ForEach(button => { button.clicked += ReturnToMainMenu; });
        }
    }
    // Update is called once per frame
    void Update()
    {

    }

    public void ShowDeathScreen()
    {
        SaveManager.Instance.TrySaveData("SaveData", "RunInProgress", false);
        SaveManager.Instance.TriggerSaveData(true, true);
        WinScreen.RemoveFromClassList("VisibleScreen");
        DeathScreenV2.AddToClassList("VisibleScreen");
        var Headline = (DeathScreenV2.Q("Headline") as Label);
        var Subtitle = (DeathScreenV2.Q("SubtitleText") as Label);

        var allMainHeadlines = Resources.LoadAll<NewsHeadlineDefinition>("").Where(x => x.isMain).ToArray();
        //var allSubHeadlines = Resources.LoadAll<NewsHeadlineDefinition>("").Where(x => x.isMain == false).ToArray();

        var mainHeadline = allMainHeadlines[UnityEngine.Random.Range(0, (allMainHeadlines.Length))];
        //var subHeadline = allSubHeadlines[UnityEngine.Random.Range(0, (allSubHeadlines.Length))];

        string KilledBy = "ENEMY NAME HERE";
        string Biome = GameManager.Instance.currentBiome.ToString().ToUpper();
        Headline.text = StringFormat(mainHeadline.headline, new { KilledBy, Biome });
        Subtitle.text = StringFormat(mainHeadline.bodyText, new { KilledBy, Biome });

        StartCoroutine(ResizeFontSizes(Headline,Subtitle));
        //iterate through every score in the scoreList and check if it is a new highscore or not
        //add a new item to the list for the score entry, with the deets
        Type ScoreDataType = typeof(ScoreData);
        FieldInfo[] fields = ScoreDataType.GetFields();
        TypedReference structRef = __makeref( ScorekeeperManager.Instance.runScoreData);
        TypedReference highscoreStructRef = __makeref( ScorekeeperManager.Instance.HighScoreData);

        foreach (FieldInfo field in fields)
        {
            ScoreboardEntryControl entry = new ScoreboardEntryControl();
            entry.ScoreDisplayName = field.GetCustomAttribute<ScoreDataAttribute>().Name;
            entry.ScoreValue =  Convert.ToString(field.GetValueDirect(structRef));
            entry.ScorePoints = Convert.ToString(Convert.ToDouble(field.GetValueDirect(structRef)) * field.GetCustomAttribute<ScoreDataAttribute>().PointsPerValue);
            //TODO: add new best indicator
            if (Convert.ToDouble(field.GetValueDirect(structRef)) > Convert.ToDouble(field.GetValueDirect(highscoreStructRef)))
            {

            }
            else
            {

            }

            DeathScreenV2.Q("ScoreList").Add(entry);
        }
        (DeathScreenV2.Q("FinalScore") as Label).text = Convert.ToString(ScorekeeperManager.Instance.GetFinalScore());
        //show player stats in second panel
        DeathScreenV2.Q("StatsWindowContainer").dataSource = GameManager.Instance.PlayerInstance.entityStats;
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
    public void ShowWinScreen()
    {
        DeathScreen.RemoveFromClassList("VisibleScreen");
        WinScreen.AddToClassList("VisibleScreen");

    }

    void ReturnToMainMenu()
    {
        ScorekeeperManager.Instance.OnAfterDeath();
        GameManager.Instance.LoadScene(HonkSceneTools.HonkScenes.Menu, false, SaveBeforeLoad: true);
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
}
