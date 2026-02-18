using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

// File Created: 17/02/2025
// Author: Felix Turgeon
// A custom UI Toolkit control that handles an entry in the score page

[UxmlElement]
public partial class ScoreboardEntryControl : VisualElement
{
    //to be displayed to the user
    string _ScoreDisplayName = "";
    string _ScoreValue = "";
    string _ScorePoints = "";


    [UxmlAttribute]
    public string ScoreDisplayName
    {
        get => _ScoreDisplayName;
        set
        {
            _ScoreDisplayName = value;
            ScoreNameLabel.text = ScoreDisplayName;
        }
    }
    [UxmlAttribute]
    public string ScoreValue
    {
        get => _ScoreValue;
        set
        {
            _ScoreValue = value;
            ScoreValueLabel.text = ScoreValue;
        }
    }
    [UxmlAttribute]
    public string ScorePoints
    {
        get => _ScorePoints;
        set
        {
            _ScorePoints = value;
            ScorePointsLabel.text = ScorePoints;
        }
    }

    Label ScoreNameLabel;
    Label ScoreValueLabel;
    Label ScorePointsLabel;
    VisualElement HorizContainer;
    VisualElement HorizSubContainer;


    public ScoreboardEntryControl()
    {
        HorizContainer = new VisualElement();
        HorizContainer.name = "HorizContainer";

        HorizSubContainer = new VisualElement();
        HorizSubContainer.name = "HorizSubContainer";

        ScoreNameLabel = new Label();
        ScoreNameLabel.name = "ScoreNameLabel";
        HorizSubContainer.Add(ScoreNameLabel);

        ScoreValueLabel = new Label();
        ScoreValueLabel.name = "ScoreValueLabel";
        HorizSubContainer.Add(ScoreValueLabel);

        HorizContainer.Add(HorizSubContainer);

        ScorePointsLabel = new Label();
        ScorePointsLabel.name = "ScorePointsLabel";
        HorizContainer.Add(ScorePointsLabel);

        Add(HorizContainer);
    }
}
