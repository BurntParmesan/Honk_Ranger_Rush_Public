using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

// File Created: 25/11/2025
// Author: Felix Turgeon
// A custom UI Toolkit control that handles the overriding of a difficulty option
// To use, place it in any UI toolkit document, and configure the attributes to match the names of a DifficultyDefinition property.
// This control doesn't actually set any overrides, you must read the values and set them manually. See OptionsMenuController.cs for an example on how to do that.

[UxmlElement]
public partial class DifficultyOptionOverriderControl : VisualElement
{
    //to be displayed to the user
    string _OptionDisplayName = "";
    string _OptionDisplayDescription = "";

    //to send to difficulty manager
    string _OptionCategoryName = "";
    string _OptionName = "";
    [SerializeField]
    bool _IsOverridden = false;
    public DifficultyDefinitionScriptableObject SelectedDifficulty; // should only be set by the the game manager

    [UxmlAttribute]
    public string OptionDisplayName
    {
        get => _OptionDisplayName;
        set
        {
            _OptionDisplayName = value;
            OptionDisplayNameLabel.text = _OptionDisplayName;
        }
    }

    [UxmlAttribute]
    public string OptionDisplayDescription
    {
        get => _OptionDisplayDescription;
        set
        {
            _OptionDisplayDescription = value;
            OptionDisplayDescriptionLabel.text = _OptionDisplayDescription;
        }
    }

    [UxmlAttribute]
    public string OptionCategoryName
    {
        get => _OptionCategoryName;
        set
        {
            _OptionCategoryName = value;
        }
    }

    [UxmlAttribute]
    public string OptionName
    {
        get => _OptionName;
        set
        {
            _OptionName = value;
        }
    }
    [UxmlAttribute]
    public bool IsOverridden
    {
        get => _IsOverridden;
        set
        {
            _IsOverridden = value;
        }
    }


    Label OptionDisplayNameLabel;
    Label OptionDisplayDescriptionLabel;

    Toggle OptionOverrideToggle;

    VisualElement DifficultyButtonContainer;


    public DifficultyOptionOverriderControl()
    {
        OptionDisplayNameLabel = new Label();
        OptionDisplayNameLabel.name = "OptionDisplayName";
        Add(OptionDisplayNameLabel);

        OptionDisplayDescriptionLabel = new Label();
        OptionDisplayDescriptionLabel.name = "OptionDescription";
        Add(OptionDisplayDescriptionLabel);

        
        OptionOverrideToggle = new Toggle();
        OptionOverrideToggle.name = "OptionOverrideToggle";
        OptionOverrideToggle.label = "Override?";
        OptionOverrideToggle.RegisterValueChangedCallback(evt => {
            DifficultyButtonContainer.SetEnabled(evt.newValue);
            _IsOverridden = evt.newValue;
            PullGameData(!_IsOverridden);
        });

        Add(OptionOverrideToggle);

        DifficultyButtonContainer = new VisualElement();
        DifficultyButtonContainer.name = "DifficultyButtonContainer";
        DifficultyButtonContainer.SetEnabled(_IsOverridden);
        Add(DifficultyButtonContainer);
    }

    public void PullGameData(bool OverrideIsOverridden = false)
    {
        DifficultyButtonContainer.Clear();

        if (GameManager.Instance)
        {
            if (OverrideIsOverridden)
            {
                foreach (DifficultyDefinitionScriptableObject diff in GameManager.Instance.Difficulties)
                {
                    var btn = new Button();
                    btn.text = diff.DifficultyName;
                        if (diff == SelectedDifficulty)
                        {
                            btn.AddToClassList("SelectedDifficulty");
                        }
                    DifficultyButtonContainer.Add(btn);
                }
            }
            else
            {
                bool alreadyOverridden = GameManager.Instance.DifficultyManager.CheckIfOverridden(_OptionCategoryName, _OptionName, out string sourceName);
                if (alreadyOverridden)
                {
                    OptionOverrideToggle.value = true;
                }
                else
                {
                    SelectedDifficulty = GameManager.Instance.DifficultyManager.BaseDifficultyDefinition;
                }

                foreach (DifficultyDefinitionScriptableObject diff in GameManager.Instance.Difficulties)
                {
                    //create button
                    var btn = new Button();
                    //bind difficulty name to button label
                    btn.text = diff.DifficultyName;
                    //bind event to press
                    btn.RegisterCallback<ClickEvent>((evt) =>
                    {
                        SelectedDifficulty = diff;
                        DifficultyButtonContainer.Children().ToList().ForEach(x => x.RemoveFromClassList("SelectedDifficulty"));
                        btn.AddToClassList("SelectedDifficulty");
                    });
                    if (alreadyOverridden)
                    {
                        if (diff.DifficultyName == sourceName)
                        {
                            SelectedDifficulty = diff;
                            btn.AddToClassList("SelectedDifficulty");
                        }
                    }
                    else
                    {
                        if (diff == SelectedDifficulty)
                        {
                            btn.AddToClassList("SelectedDifficulty");
                        }
                    }

                    DifficultyButtonContainer.Add(btn);
                }
            }
        }
    }
}
