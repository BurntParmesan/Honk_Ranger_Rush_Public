using HonkSettings;
using UnityEngine;
using UnityEngine.UIElements;
// File Created: 10/11/2025
// Author: Félix Turgeon
// Handles the Options UI
public class OptionsMenuController : MonoBehaviour
{
    private UIDocument OptionsUI;
    private VisualElement container;
    public bool isActive = false;
    private RuntimeGameSettings mySettings;

    private void OnEnable()
    {
        if (TryGetComponent<UIDocument>(out OptionsUI))
        {
            container = OptionsUI.rootVisualElement.Q("ScaleContainer");
            ((Button)container.Q("GraphicsButton")).clicked += delegate { OnGraphicsButtonPressed(); };
            ((Button)container.Q("AudioButton")).clicked += delegate { OnAudioButtonPressed(); };
            ((Button)container.Q("DifficultyButton")).clicked += delegate { OnDifficultyButtonPressed(); };
            ((Button)container.Q("AccessibliltyButton")).clicked += delegate { OnAccessibilityButtonPressed(); };
            ((Button)container.Q("CancelButton")).clicked += delegate { CloseMenu(); };
            ((Button)container.Q("SaveButton")).clicked += delegate { CloseMenu(true); };
            container.dataSource = mySettings;

            //I can't get the databinding to work, so I'm manually binding them - FT
            ((Slider)container.Q("MasterVolumeSlider")).RegisterCallback<ChangeEvent<float>>((evt) => {
                mySettings.VolumeMaster = evt.newValue;
            });

            ((Slider)container.Q("MusicVolumeSlider")).RegisterCallback<ChangeEvent<float>>((evt) => {
                mySettings.VolumeMusic = evt.newValue;
            });

            ((Slider)container.Q("SFXVolumeSlider")).RegisterCallback<ChangeEvent<float>>((evt) => {
                mySettings.VolumeSFX = evt.newValue;
            });

            SetActive(false);
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetActive(bool active)
    {
        if (isActive != active)
        {
            isActive = active;
            if (isActive)
            {
                mySettings = GameManager.Instance.gameSettings;
            ((Slider)container.Q("SFXVolumeSlider")).value = mySettings.VolumeSFX;
            ((Slider)container.Q("MusicVolumeSlider")).value = mySettings.VolumeMusic;
            ((Slider)container.Q("MasterVolumeSlider")).value = mySettings.VolumeMaster;
                container.AddToClassList("Active");
            }
            else
            {
                container.RemoveFromClassList("Active");
            }
        }
    }

    void OnGraphicsButtonPressed()
    {
        container.Q("GraphicsSettingsList").AddToClassList("ActiveCategory");
        container.Q("AudioSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("DifficultySettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("AccessibilitySettingsList").RemoveFromClassList("ActiveCategory");
    }

    void OnAudioButtonPressed()
    {
        container.Q("GraphicsSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("AudioSettingsList").AddToClassList("ActiveCategory");
        container.Q("DifficultySettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("AccessibilitySettingsList").RemoveFromClassList("ActiveCategory");
    }

    void OnDifficultyButtonPressed()
    {
        container.Q("GraphicsSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("AudioSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("DifficultySettingsList").AddToClassList("ActiveCategory");
        container.Q("AccessibilitySettingsList").RemoveFromClassList("ActiveCategory");
    }

    void OnAccessibilityButtonPressed()
    {
        container.Q("GraphicsSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("AudioSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("DifficultySettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("AccessibilitySettingsList").AddToClassList("ActiveCategory");
    }

    void CloseMenu(bool saveSettings = false)
    {
        //apply changes, do you need to apply changes?
        if (saveSettings)
        {
            GameManager.Instance.gameSettings = mySettings;
            GameManager.Instance.ReloadSettings(false);
        }
        SetActive(false);
    }
}
