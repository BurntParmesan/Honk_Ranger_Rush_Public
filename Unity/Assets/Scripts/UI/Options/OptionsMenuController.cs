using HonkSettings;
using SavingInterfaces;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static HonkSettings.RuntimeGameSettings;
// File Created: 10/11/2025
// Author: F�lix Turgeon
// Handles the Options UI
//
// Ver 0.01: 12/11/2025: Felix Turgeon
// + added several manual bindings, as the editor ones weren't working
//
// Ver 0.02: 13/11/2025: Felix Turgeon
// + added navigation event handling, for controller supports
//
// Ver 0.03: 25/11/2025: Felix Turgeon
// + added support for new difficulty Override controls
//
// Ver 0.04: 26/11/2025: Felix Turgeon
// + added overall difficulty buttons
// + Updated how difficulty override controls are managed
//
// Ver 0.05: 27/11/2025: Felix Turgeon
// + added inventory pauses game, auto aim, and auto attack checks
//
// Ver 0.05: 28/11/2025: Felix Turgeon
// + added setting for displaying health and stamina value text 
//
// Ver 0.06: 29/11/2025: Felix Turgeon
// + Moved accessibility settings to game settings
//
// Ver 0.07: 29/11/2025: Felix Turgeon
// + added gameplay volume slider
//
// Ver 0.08: 02/12/2025: Felix Turgeon
// + added control layout images
//
// Ver 0.09: 03/12/2025: Felix Turgeon
// + added camera sensitivity slider

// Ver 0.10: 03/12/2025: Felix Turgeon
// + added brightnesss slider

// Ver 0.11: 04/12/2025: Felix Turgeon
// + Disabled ability to change auto attack settings when in game
//
// Ver 0.12: 24/01/2026: Felix Turgeon
// + Added call to save settings to file when save button is pressed
//
// Ver 0.13: 06/02/2026: Felix Turgeon
// + Moved setup logic to start
// Ver 0.14: 16/02/2026: Felix Turgeon
// + split difficulty settings into subcategories
// + merged audio and video sections into one

// Ver 0.15: 30/03/2026: Patrick McLaren
// + Added labels to the sliders
//
// Ver. 0.1.2: 30/03/2026: Samuel Hogan
// + Changed AutoAim to be set to the value of itself instead of AutoAttack (this was a holdover from before).
public class OptionsMenuController : MonoBehaviour
{
    private UIDocument OptionsUI;
    private VisualElement container;
    public bool isActive = false;
    private RuntimeGameSettings mySettings;
    private bool IsDifficultyDirty;
    private DifficultyDefinitionScriptableObject newDifficulty;

    private Label cameraSensitivityLabel;
    private Label brightnessLabel;
    private Label masterVolumeLabel;
    private Label gameplayVolumeLabel;
    private Label musicVolumeLabel;
    private Label sfxVolumeLabel;
    private void OnEnable()
    {
        if (TryGetComponent<UIDocument>(out OptionsUI))
        {
            container = OptionsUI.rootVisualElement.Q("ScaleContainer");
            ((Button)container.Q("AudioVideoButton")).clicked += delegate { OnAudioVideoButtonPressed(); };
            ((Button)container.Q("AudioVideoButton")).RegisterCallback<NavigationSubmitEvent>(delegate { OnAudioVideoButtonPressed(); });
            ((Button)container.Q("AudioVideoButton")).RegisterCallback<NavigationCancelEvent>(delegate { container.Q("SaveCancelContainer").Children().First().Focus(); });
            ((Button)container.Q("AudioVideoButton")).RegisterCallback<FocusEvent>(delegate { OnAudioVideoButtonFocus(); });

            ((Button)container.Q("DifficultyButton")).clicked += delegate { OnDifficultyButtonPressed(); };
            ((Button)container.Q("DifficultyButton")).RegisterCallback<NavigationSubmitEvent>(delegate { OnDifficultyButtonPressed(); });
            ((Button)container.Q("DifficultyButton")).RegisterCallback<FocusEvent>(delegate { OnDifficultyButtonFocus(); });
            ((Button)container.Q("DifficultyButton")).RegisterCallback<NavigationCancelEvent>(delegate { container.Q("SaveCancelContainer").Children().First().Focus(); });

            //difficulty subcategories
            ((Button)container.Q("OverworldDifficultySettingsListButton")).clicked += delegate { OnOverworldDifficultyButtonPressed(); };
            ((Button)container.Q("OverworldDifficultySettingsListButton")).RegisterCallback<NavigationSubmitEvent>(delegate { OnOverworldDifficultyButtonPressed(); });
            ((Button)container.Q("OverworldDifficultySettingsListButton")).RegisterCallback<FocusEvent>(delegate { OnOverworldDifficultyButtonFocus(); });
            ((Button)container.Q("OverworldDifficultySettingsListButton")).RegisterCallback<NavigationCancelEvent>(delegate { OnDifficultyButtonFocus(); });

            ((Button)container.Q("LevelGenerationSettingsListButton")).clicked += delegate { OnLevelGenerationDifficultyButtonPressed(); };
            ((Button)container.Q("LevelGenerationSettingsListButton")).RegisterCallback<NavigationSubmitEvent>(delegate { OnLevelGenerationDifficultyButtonPressed(); });
            ((Button)container.Q("LevelGenerationSettingsListButton")).RegisterCallback<FocusEvent>(delegate { OnLevelGenerationDifficultyButtonFocus(); });
            ((Button)container.Q("LevelGenerationSettingsListButton")).RegisterCallback<NavigationCancelEvent>(delegate { OnDifficultyButtonFocus(); });

            ((Button)container.Q("PlayerEntityStatSettingsListButton")).clicked += delegate { OnPlayerDifficultyButtonPressed(); };
            ((Button)container.Q("PlayerEntityStatSettingsListButton")).RegisterCallback<NavigationSubmitEvent>(delegate { OnPlayerDifficultyButtonPressed(); });
            ((Button)container.Q("PlayerEntityStatSettingsListButton")).RegisterCallback<FocusEvent>(delegate { OnPlayerDifficultyButtonFocus(); });
            ((Button)container.Q("PlayerEntityStatSettingsListButton")).RegisterCallback<NavigationCancelEvent>(delegate { OnDifficultyButtonFocus(); });

            ((Button)container.Q("EnemyEntityStatSettingsListButton")).clicked += delegate { OnEnemyDifficultyButtonPressed(); };
            ((Button)container.Q("EnemyEntityStatSettingsListButton")).RegisterCallback<NavigationSubmitEvent>(delegate { OnEnemyDifficultyButtonPressed(); });
            ((Button)container.Q("EnemyEntityStatSettingsListButton")).RegisterCallback<FocusEvent>(delegate { OnEnemyDifficultyButtonFocus(); });
            ((Button)container.Q("EnemyEntityStatSettingsListButton")).RegisterCallback<NavigationCancelEvent>(delegate { OnDifficultyButtonFocus(); });


            ((Button)container.Q("ControlsButton")).clicked += delegate { OnControlsButtonPressed(); };
            ((Button)container.Q("ControlsButton")).RegisterCallback<NavigationSubmitEvent>(delegate { OnControlsButtonPressed(); });
            ((Button)container.Q("ControlsButton")).RegisterCallback<FocusEvent>(delegate { OnControlsButtonFocus(); });
            ((Button)container.Q("ControlsButton")).RegisterCallback<NavigationCancelEvent>(delegate { container.Q("SaveCancelContainer").Children().First().Focus(); });

            ((Button)container.Q("AccessibliltyButton")).clicked += delegate { OnAccessibilityButtonPressed(); };
            ((Button)container.Q("AccessibliltyButton")).RegisterCallback<NavigationSubmitEvent>(delegate { OnAccessibilityButtonPressed(); });
            ((Button)container.Q("AccessibliltyButton")).RegisterCallback<FocusEvent>(delegate { OnAccessibilityButtonFocus(); });
            ((Button)container.Q("AccessibliltyButton")).RegisterCallback<NavigationCancelEvent>(delegate { container.Q("SaveCancelContainer").Children().First().Focus(); });

            ((Button)container.Q("CancelButton")).clicked += delegate { CloseMenu(); };
            ((Button)container.Q("SaveButton")).clicked += delegate { CloseMenu(true); };
            container.dataSource = mySettings;

            // Set slider text to their appropriate settings
            cameraSensitivityLabel = OptionsUI.rootVisualElement.Q("CameraSensitivitySliderAmount") as Label;
            masterVolumeLabel = OptionsUI.rootVisualElement.Q("MasterVolumeSliderLabel") as Label;
            gameplayVolumeLabel = OptionsUI.rootVisualElement.Q("GameplayVolumeSliderLabel") as Label;
            musicVolumeLabel = OptionsUI.rootVisualElement.Q("MusicVolumeSliderLabel") as Label;
            sfxVolumeLabel = OptionsUI.rootVisualElement.Q("SFXVolumeSliderLabel") as Label;
            brightnessLabel = OptionsUI.rootVisualElement.Q("BrightnessSliderLabel") as Label;

            //I can't get the databinding to work with the sliders, so I'm manually binding them - FT
            ((Slider)container.Q("MasterVolumeSlider")).RegisterCallback<ChangeEvent<float>>((evt) =>
            {
                mySettings.VolumeMaster = evt.newValue;
                masterVolumeLabel.text = (evt.newValue * 100).ToString("F0");
            });

            ((Slider)container.Q("MusicVolumeSlider")).RegisterCallback<ChangeEvent<float>>((evt) =>
            {
                mySettings.VolumeMusic = evt.newValue;
                musicVolumeLabel.text = (evt.newValue * 100).ToString("F0");
            });

            ((Slider)container.Q("SFXVolumeSlider")).RegisterCallback<ChangeEvent<float>>((evt) =>
            {
                mySettings.VolumeSFX = evt.newValue;
                sfxVolumeLabel.text = (evt.newValue * 100).ToString("F0");
            });
            ((Slider)container.Q("GameplayVolumeSlider")).RegisterCallback<ChangeEvent<float>>((evt) =>
            {
                mySettings.VolumeGameplay = evt.newValue;
                gameplayVolumeLabel.text = (evt.newValue * 100).ToString("F0");
            });
            ((Slider)container.Q("CameraSensitivitySlider")).RegisterCallback<ChangeEvent<float>>((evt) =>
            {
                mySettings.CameraSensitivity = evt.newValue;
                cameraSensitivityLabel.text = (evt.newValue*100).ToString("F0");
            });
            ((Slider)container.Q("BrightnessSlider")).RegisterCallback<ChangeEvent<float>>((evt) =>
            {
                mySettings.Brightness = evt.newValue;
                brightnessLabel.text = ((evt.newValue+1)*100).ToString("F0");
            });
            DropdownField ResSelector = ((DropdownField)container.Q("WindowResolutionSelector"));
            foreach (Vector2 res in HonkSettings.ScreenResolutions.SupportedResolutions)
            {
                ResSelector.choices.Add(res.ToString("F0"));
            }
            ResSelector.RegisterCallback<ChangeEvent<string>>((evt) =>
            {
                mySettings.DisplayResolution = HonkSettings.ScreenResolutions.SupportedResolutions[ResSelector.choices.IndexOf(evt.newValue)];
            });

            ((EnumField)container.Q("WindowModeSelector")).RegisterCallback<ChangeEvent<Enum>>((evt) =>
            {
                mySettings.DisplayMode = (HonkSettings.RuntimeGameSettings.EDisplayMode)evt.newValue;
            });


            foreach (VisualElement v in container.Q("AudioVideoSettingsList").Query("List").ToList())
            {
                v.RegisterCallback<NavigationCancelEvent>(delegate { container.Q("AudioVideoButton").Focus(); });
            }
            foreach (VisualElement v in container.Q("DifficultySettingsList").Query("List").ToList())
            {
                v.RegisterCallback<NavigationCancelEvent>(delegate { container.Q("DifficultyButton").Focus(); });
            }
            foreach (VisualElement v in container.Q("AccessibilitySettingsList").Query("List").ToList())
            {
                v.RegisterCallback<NavigationCancelEvent>(delegate { container.Q("AccessibliltyButton").Focus(); });
            }




            var invPausesGameToggle = container.Q("AccessibilitySettingsList").Q("InventoryPausesGameToggle") as Toggle;

            invPausesGameToggle.RegisterCallback<ChangeEvent<bool>>((evt) =>
            {
                mySettings.InventoryPausesGame = evt.newValue;
            });

            var AutoAttackToggle = container.Q("AccessibilitySettingsList").Q("AutoAttackToggle") as Toggle;

            AutoAttackToggle.RegisterCallback<ChangeEvent<bool>>((evt) =>
            {
                mySettings.AutoAttack = evt.newValue;
            });

            var AutoAimToggle = container.Q("AccessibilitySettingsList").Q("AutoAimToggle") as Toggle;
            AutoAimToggle.RegisterCallback<ChangeEvent<bool>>((evt) =>
            {
                mySettings.AutoAim = evt.newValue;
            });
            //DisplayHealthBarNumbersToggle

            var DisplayHealthBarNumbersToggle = container.Q("AccessibilitySettingsList").Q("DisplayHealthBarNumbersToggle") as Toggle;
            DisplayHealthBarNumbersToggle.RegisterCallback<ChangeEvent<bool>>((evt) =>
            {
                mySettings.DisplayHealthBarNumbers = evt.newValue;
            });
            SetActive(false);
        }
    }

    void OnDifficultyChanged()
    {
        IsDifficultyDirty = true;
    }

    void Start()
    {
        GameManager.Instance.DifficultyManager.DifficultyUpdatedEvent.AddListener(OnDifficultyChanged);
        if (GameManager.Instance.GameState != EGameState.MainMenu)
        {
            container.Q("DifficultySettingsList").SetEnabled(false);
            //container.Q("AccessibilitySettingsList").SetEnabled(false);
            container.Q("AccessibilitySettingsList").Q("AutoAttackToggle").SetEnabled(false);
            container.Q("AccessibilitySettingsList").Q("AutoAimToggle").SetEnabled(false);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnDestroy()
    {
        GameManager.Instance.DifficultyManager.DifficultyUpdatedEvent.RemoveListener(OnDifficultyChanged);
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
                ((Slider)container.Q("GameplayVolumeSlider")).value = mySettings.VolumeGameplay;
                ((Slider)container.Q("CameraSensitivitySlider")).value = mySettings.CameraSensitivity;
                ((Slider)container.Q("BrightnessSlider")).value = mySettings.Brightness;

                //check to see if current resolution is one of he supported ones
                if (HonkSettings.ScreenResolutions.SupportedResolutions.IndexOf(mySettings.DisplayResolution) != -1)
                {
                    ((DropdownField)container.Q("WindowResolutionSelector")).index = HonkSettings.ScreenResolutions.SupportedResolutions.IndexOf(mySettings.DisplayResolution);
                }
                else
                {
                    ((DropdownField)container.Q("WindowResolutionSelector")).index = 1;
                }
                container.AddToClassList("Active");
                ((EnumField)container.Q("WindowModeSelector")).value = mySettings.DisplayMode;
                ((Button)container.Q("AudioVideoButton")).Focus();

                if (IsDifficultyDirty || container.Q("MasterDifficultyOptionsContainer").childCount == 0)
                {
                    newDifficulty = GameManager.Instance.DifficultyManager.BaseDifficultyDefinition;
                    container.Q("DifficultySettingsList").Query<DifficultyOptionOverriderControl>().ForEach(x => x.PullGameData(newDifficulty));

                    var masterDiffContainer = container.Q("MasterDifficultyOptionsContainer");
                    masterDiffContainer.Clear();
                    foreach (DifficultyDefinitionScriptableObject d in GameManager.Instance.Difficulties)
                    {
                        Button b = new Button();
                        b.text = d.DifficultyName;
                        b.clicked += delegate { newDifficulty = d; masterDiffContainer.Children().ToList().ForEach(x => x.RemoveFromClassList("SelectedDifficulty")); b.AddToClassList("SelectedDifficulty"); container.Q("DifficultySettingsList").Query<DifficultyOptionOverriderControl>().ForEach(x => x.PullGameData(newDifficulty,true)); };

                        if (d == GameManager.Instance.DifficultyManager.BaseDifficultyDefinition)
                        {
                            b.AddToClassList("SelectedDifficulty");
                        }
                        masterDiffContainer.Add(b);
                    }

                    var invPausesGameToggle = container.Q("AccessibilitySettingsList").Q("InventoryPausesGameToggle") as Toggle;
                    invPausesGameToggle.value = mySettings.InventoryPausesGame;

                    var AutoAttackToggle = container.Q("AccessibilitySettingsList").Q("AutoAttackToggle") as Toggle;
                    AutoAttackToggle.value = mySettings.AutoAttack;

                    var AutoAimToggle = container.Q("AccessibilitySettingsList").Q("AutoAimToggle") as Toggle;
                    AutoAimToggle.value = mySettings.AutoAim;

                    var DisplayHealthBarNumbersToggle = container.Q("AccessibilitySettingsList").Q("DisplayHealthBarNumbersToggle") as Toggle;
                    DisplayHealthBarNumbersToggle.value = mySettings.DisplayHealthBarNumbers;
                }
            }
            else
            {
                container.RemoveFromClassList("Active");
            }
        }
    }

    void OnAudioVideoButtonFocus()
    {
        container.Q("AudioVideoSettingsList").AddToClassList("ActiveCategory");
        container.Q("DifficultySettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("AccessibilitySettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("ControlsSettingsList").RemoveFromClassList("ActiveCategory");

    }
    void OnAudioVideoButtonPressed()
    {
        container.Q("AudioVideoSettingsList").Q("List").Children().First().Focus();
    }
    void OnDifficultyButtonFocus()
    {
        container.Q("AudioVideoSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("DifficultySettingsList").AddToClassList("ActiveCategory");
        container.Q("AccessibilitySettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("ControlsSettingsList").RemoveFromClassList("ActiveCategory");
    }
    void OnDifficultyButtonPressed()
    {
        container.Q("MasterDifficultyOptionsContainer").Children().First().Focus();
    }

    void OnOverworldDifficultyButtonFocus()
    {
        container.Q("OverworldDifficultySettingsList").AddToClassList("ActiveCategory");
        container.Q("LevelGenerationSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("PlayerEntityStatSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("EnemyEntityStatSettingsList").RemoveFromClassList("ActiveCategory");
    }
    void OnOverworldDifficultyButtonPressed()
    {
        container.Q("OverworldDifficultySettingsList").Children().First().Focus();
    }

    void OnLevelGenerationDifficultyButtonFocus()
    {
        container.Q("OverworldDifficultySettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("LevelGenerationSettingsList").AddToClassList("ActiveCategory");
        container.Q("PlayerEntityStatSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("EnemyEntityStatSettingsList").RemoveFromClassList("ActiveCategory");
    }
    void OnLevelGenerationDifficultyButtonPressed()
    {
        container.Q("LevelGenerationSettingsList").Children().First().Focus();
    }
    void OnPlayerDifficultyButtonFocus()
    {
        container.Q("OverworldDifficultySettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("LevelGenerationSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("PlayerEntityStatSettingsList").AddToClassList("ActiveCategory");
        container.Q("EnemyEntityStatSettingsList").RemoveFromClassList("ActiveCategory");
    }
    void OnPlayerDifficultyButtonPressed()
    {
        container.Q("PlayerEntityStatSettingsList").Children().First().Focus();
    }

    void OnEnemyDifficultyButtonFocus()
    {
        container.Q("OverworldDifficultySettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("LevelGenerationSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("PlayerEntityStatSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("EnemyEntityStatSettingsList").AddToClassList("ActiveCategory");
    }
    void OnEnemyDifficultyButtonPressed()
    {
        container.Q("EnemyEntityStatSettingsList").Children().First().Focus();
    }

    void OnControlsButtonFocus()
    {
        container.Q("AudioVideoSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("DifficultySettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("AccessibilitySettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("ControlsSettingsList").AddToClassList("ActiveCategory");
        if (Gamepad.current != null)
        {
            container.Q("ControllerLayoutImage").style.display = DisplayStyle.Flex;
            container.Q("ControllerLayoutImage").style.visibility = Visibility.Visible;
            container.Q("KeyboardayoutImage").style.display = DisplayStyle.None;
            container.Q("KeyboardayoutImage").style.visibility = Visibility.Hidden;
        }
        else
        {
            container.Q("KeyboardayoutImage").style.display = DisplayStyle.Flex;
            container.Q("KeyboardayoutImage").style.visibility = Visibility.Visible;
            container.Q("ControllerLayoutImage").style.display = DisplayStyle.None;
            container.Q("ControllerLayoutImage").style.visibility = Visibility.Hidden;
        }
    }
    void OnControlsButtonPressed()
    {
        if (Gamepad.current != null)
        {
            container.Q("ControllerLayoutImage").style.display = DisplayStyle.Flex;
            container.Q("ControllerLayoutImage").style.visibility = Visibility.Visible;
            container.Q("KeyboardayoutImage").style.display = DisplayStyle.None;
            container.Q("KeyboardayoutImage").style.visibility = Visibility.Hidden;
        }
        else
        {
            container.Q("KeyboardayoutImage").style.display = DisplayStyle.Flex;
            container.Q("KeyboardayoutImage").style.visibility = Visibility.Visible;
            container.Q("ControllerLayoutImage").style.display = DisplayStyle.None;
            container.Q("ControllerLayoutImage").style.visibility = Visibility.Hidden;
        }
        container.Q("ControlsSettingsList").Q("List").Children().First().Focus();

    }

    void OnAccessibilityButtonFocus()
    {
        container.Q("AudioVideoSettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("DifficultySettingsList").RemoveFromClassList("ActiveCategory");
        container.Q("AccessibilitySettingsList").AddToClassList("ActiveCategory");
        container.Q("ControlsSettingsList").RemoveFromClassList("ActiveCategory");

    }
    void OnAccessibilityButtonPressed()
    {
        container.Q("AccessibilitySettingsList").Q("List").Children().First().Focus();
    }


    void CloseMenu(bool saveSettings = false)
    {
        if (isActive)
        {
            //apply changes, do you need to apply changes?
            if (saveSettings)
            {
                mySettings.CameraFOV = 60;
                GameManager.Instance.gameSettings = mySettings;
                GameManager.Instance.ReloadSettings(false);

                if (newDifficulty != null)
                {
                    GameManager.Instance.DifficultyManager.SelectDifficulty(newDifficulty);
                }
                //setting difficulty overrides;

                GameManager.Instance.DifficultyManager.ClearOverrides();
                var overridden = container.Query<DifficultyOptionOverriderControl>().Where(x => x.IsOverridden);
                overridden.ForEach(x => GameManager.Instance.DifficultyManager.OverrideValueFromDifficulty(x.SelectedDifficulty, x.OptionCategoryName, x.OptionName));

                //save to file
                SaveManager.Instance.TrySaveData("SettingsData", "GameSettings", mySettings);
                GameManager.Instance.DifficultyManager.SaveAllData();
                SaveManager.Instance.TriggerSaveData(true, true);

            }
        }
        SetActive(false);

    }
}