using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

// File Created: 17/02/2026
// Author: Felix Turgeon
// A custom UI Toolkit control that handles an entry in the score page

[UxmlElement]
public partial class ScoreboardEntryControl : VisualElement
{
    //to be displayed to the user
    string _ScoreDisplayName = "";
    string _ScoreValue = "";
    string _ScorePoints = "";
    bool _IsBest = false;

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

    [UxmlAttribute]
    public bool IsBest
    {
        get => _IsBest;
        set
        {
            _IsBest = value;
            BestIndicator.visible = value;
        }
    }


    Label ScoreNameLabel;
    Label ScoreValueLabel;
    Label ScorePointsLabel;
    Label BestIndicatorLabel;
    VisualElement HorizContainer;
    VisualElement HorizSubContainer1;
    VisualElement HorizSubContainer2;
    VisualElement BestIndicator;

    public ScoreboardEntryControl()
    {
        HorizContainer = new VisualElement();
        HorizContainer.name = "HorizContainer";

        HorizSubContainer1 = new VisualElement();
        HorizSubContainer1.name = "HorizSubContainer1";

        ScoreNameLabel = new Label();
        ScoreNameLabel.name = "ScoreNameLabel";
        HorizSubContainer1.Add(ScoreNameLabel);

        ScoreValueLabel = new Label();
        ScoreValueLabel.name = "ScoreValueLabel";
        HorizSubContainer1.Add(ScoreValueLabel);

        HorizContainer.Add(HorizSubContainer1);

        HorizSubContainer2 = new VisualElement();
        HorizSubContainer2.name = "HorizSubContainer2";

        BestIndicator = new VisualElement();
        BestIndicator.name = "BestIndicator";

        BestIndicatorLabel = new Label();
        BestIndicatorLabel.name = "BestIndicatorLabel";
        BestIndicatorLabel.text = "!";
        BestIndicator.Add(BestIndicatorLabel);
        HorizSubContainer2.Add(BestIndicator);

        ScorePointsLabel = new Label();
        ScorePointsLabel.name = "ScorePointsLabel";
        HorizSubContainer2.Add(ScorePointsLabel);

        HorizContainer.Add(HorizSubContainer2);

        Add(HorizContainer);
    }
}
