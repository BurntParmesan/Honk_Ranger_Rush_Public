using UnityEngine;
using UnityEngine.UIElements;

public class ResultScreenUIController : MonoBehaviour
{
    private UIDocument ResultScreenUI;
    VisualElement DeathScreen;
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
        //until the revamp, this is going here
        SaveManager.Instance.TrySaveData("SaveData", "RunInProgress", false);
        SaveManager.Instance.TriggerSaveData(true, true);
        WinScreen.RemoveFromClassList("VisibleScreen");
        DeathScreen.AddToClassList("VisibleScreen");
        DeathScreen.dataSource = ScorekeeperManager.Instance.runScoreData;
        DeathScreen.Q("PrevMax").dataSource = ScorekeeperManager.Instance.HighScoreData;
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
