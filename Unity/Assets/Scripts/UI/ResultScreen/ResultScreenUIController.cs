using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;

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
        //show buffs acquired in third panel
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
}
