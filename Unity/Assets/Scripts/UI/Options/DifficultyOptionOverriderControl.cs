using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

// File Created: 25/11/2025
// Author: Felix Turgeon
// A custom UI Toolkit control that handles the overriding of a difficulty option
// To use, place it in any UI toolkit document, and configure the attributes to match the names of a DifficultyDefinition property.
// This control doesn't actually set any overrides, you must read the values and set them manually. See OptionsMenuController.cs for an example on how to do that.

// Ver 0.1: 06/02/2026: Felix Turgeon
// +complete overhaul to simplify front end
[UxmlElement]
public partial class DifficultyOptionOverriderControl : VisualElement
{
    //to be displayed to the user
    string _OptionDisplayName = "";
    string _OptionDisplayDescription = "";

    //to send to difficulty manager
    string _OptionCategoryName = "";
    string _OptionName = "";
    bool _IsOverridden = false;
    public DifficultyDefinitionScriptableObject SelectedDifficulty; // should only be set by the the game manager
    public EDifficultyDisplayType _DifficultyDisplayType;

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
    public EDifficultyDisplayType DifficultyDisplayType
    {
        get => _DifficultyDisplayType;
        set
        {
            _DifficultyDisplayType = value;
        }
    }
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

    VisualElement DifficultyButtonContainer;
    VisualElement HorizContainer;


    public DifficultyOptionOverriderControl()
    {
        OptionDisplayNameLabel = new Label();
        OptionDisplayNameLabel.name = "OptionDisplayName";
        Add(OptionDisplayNameLabel);

        HorizContainer = new VisualElement();
        HorizContainer.name = "HorizContainer";

        OptionDisplayDescriptionLabel = new Label();
        OptionDisplayDescriptionLabel.name = "OptionDescription";
        HorizContainer.Add(OptionDisplayDescriptionLabel);

        DifficultyButtonContainer = new VisualElement();
        DifficultyButtonContainer.name = "DifficultyButtonContainer";
        HorizContainer.Add(DifficultyButtonContainer);

        Add(HorizContainer);
    }

    public void PullGameData(DifficultyDefinitionScriptableObject selectedDiff,bool ResetOverrides = false)
    {
        DifficultyButtonContainer.Clear();

        if (GameManager.Instance)
        {
            SelectedDifficulty = selectedDiff;
            IsOverridden = GameManager.Instance.DifficultyManager.CheckIfOverridden(_OptionCategoryName, _OptionName, out string sourceName);

            if (ResetOverrides)
            {
                IsOverridden = false;
            }

            foreach (DifficultyDefinitionScriptableObject diff in GameManager.Instance.Difficulties)
            {
                //create button
                var btn = new Button();
                //bind difficulty name to button label
                btn.text = GetDisplayString(DifficultyDisplayType, diff);

                //bind event to press
                btn.RegisterCallback<ClickEvent>((evt) =>
                {
                    if(SelectedDifficulty != diff)
                    {
                        SelectedDifficulty = diff;
                        DifficultyButtonContainer.Children().ToList().ForEach(x => x.RemoveFromClassList("SelectedDifficulty"));
                        btn.AddToClassList("SelectedDifficulty");
                        IsOverridden = diff != selectedDiff;
                    }
                });
                if (IsOverridden)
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

    protected string GetDisplayString(EDifficultyDisplayType t, DifficultyDefinitionScriptableObject diff)
    {
        if (t == EDifficultyDisplayType.Default)
        {
            return diff.DifficultyName;
        }

        var def = diff.DisplayStrings.Where(x => x.DisplayType == t);
        if (def.Any())
        {
            return def.First().DisplayString;
        }
        else
        {
            return diff.DifficultyName;
        }
    }
}
