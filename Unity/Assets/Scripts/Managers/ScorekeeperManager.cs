// File Created: 11/02/2026
// Author: Felix Turgeon
// A manager to handle tracking the player's score through events


using SavingInterfaces;
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class ScorekeeperManager : MonoBehaviour, ISavable
{
    public static ScorekeeperManager Instance { get; private set; }

    public ScoreData runScoreData;
    public ScoreData HighScoreData;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        runScoreData = new ScoreData();
        runScoreData.Init();
        if (!SaveManager.Instance.TryLoadData("ScoreData", "HighScores", out HighScoreData))
        {
            HighScoreData = new ScoreData();
            HighScoreData.Init();
        }

        //sign up for events here
        //for each type of event, just add a delegate that calls add to score handler for the relevant property
    }

    public void ResetRunData()
    {
        runScoreData = new ScoreData();
        runScoreData.Init();
    }

    //must be a primitive type to work
    public void AddToScoreHandler<T>(string propName, T value) where T : struct, IConvertible
    {
        //if this works im kinda like the smartest person to ever exist ngl tbh fr ong
        //though I guess I could've just directly accessed the property through the delegate that calls this... hm
        Type ScoreDataType = typeof(ScoreData);
        FieldInfo propField = ScoreDataType.GetField(propName);
        TypedReference structRef = __makeref(runScoreData);
        if (propField != null)
        {
            if (propField.FieldType == typeof(T))
            {
                double newVal = Convert.ToDouble(propField.GetValue(runScoreData));
                newVal += Convert.ToDouble(value);
                T castNewVal = (T)Convert.ChangeType(newVal, typeof(T), System.Globalization.CultureInfo.InvariantCulture);
                propField.SetValueDirect(structRef, castNewVal);
            }
        }
    }

    public void OnDeath()
    {
        //Not sure what needs to happen here to be honest
    }

    public void OnAfterDeath()
    {
        //update highscore for all values
        Type ScoreDataType = typeof(ScoreData);
        FieldInfo[] fields = ScoreDataType.GetFields();
        TypedReference structRef = __makeref(HighScoreData);

        foreach (FieldInfo field in fields)
        {
            var runScoreValue = field.GetValue(runScoreData);
            var highScoreValue = field.GetValue(HighScoreData);
            if (Convert.ToDouble(runScoreValue) > Convert.ToDouble(highScoreValue))
            {
                field.SetValueDirect(structRef, runScoreValue);
            }
        }
    }

    void OnDisable()
    {
        //unbind from events here
    }

    public void LoadAllData()
    {
        SaveManager.Instance.TryLoadData("SaveData", "RunScore", out runScoreData);
        SaveManager.Instance.TryLoadData("ScoreData", "HighScores", out HighScoreData);
    }

    public void SaveAllData()
    {
        SaveManager.Instance.TrySaveData("SaveData", "RunScore",runScoreData);
        SaveManager.Instance.TrySaveData("ScoreData", "HighScores",HighScoreData);
    }
}

public struct ScoreData
{
    public int enemiesDefeated;
    public int itemsCollected;
    public int damageTaken;
    public int damageDealt;
    public int levelsBeat;
    public int consumablesUsed;
    public int buffsCollected;
    public int timeInLevels;
    public int timesPressedAttackButton;

    public void Init()
    {
        enemiesDefeated = 0;
        itemsCollected = 0;
        damageTaken = 0;
        damageDealt = 0;
        levelsBeat = 0;
        consumablesUsed = 0;
        buffsCollected = 0;
        timeInLevels = 0;
        timesPressedAttackButton = 0;
    }
}
