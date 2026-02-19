// File Created: 11/02/2026
// Author: Felix Turgeon
// A manager to handle tracking the player's score through events

//Ver. 0.0.1: 17/02/2026: Felix Turgeon
// + Added new attribute to hold score valeu and name of an entry
// + added GetFinalScore to get the final score.

//Ver. 0.0.2: 18/02/2026: Felix Turgeon
// + Merged event manager into branch and tested functionality with this system

using SavingInterfaces;
using System;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;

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
        GameManager.Instance.HonkEventManager.enemyKilledEvent.AddListener(delegate { AddToScoreHandler("enemiesDefeated", 1); });
        GameManager.Instance.HonkEventManager.playerPickedUpItemEvent.AddListener(delegate { AddToScoreHandler("itemsCollected", 1); });
        GameManager.Instance.HonkEventManager.playerDamagedEvent.AddListener((HonkEventType et, string s, HonkObject obj, object val) => { AddToScoreHandler("damageTaken",Convert.ToInt32(val));});
        GameManager.Instance.HonkEventManager.enemyDamagedEvent.AddListener((HonkEventType et, string s, HonkObject obj, object val) => { AddToScoreHandler("damageDealt", Convert.ToInt32(val));});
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
            if (propField.FieldType == typeof(T) || propField.FieldType.IsConvertibleTo(typeof(T),false))
            {
                double newVal = Convert.ToDouble(propField.GetValue(runScoreData));
                newVal += Convert.ToDouble(value);
                T castNewVal = (T)Convert.ChangeType(newVal, typeof(T), System.Globalization.CultureInfo.InvariantCulture);
                propField.SetValueDirect(structRef, castNewVal);
                Debug.Log(castNewVal);

            }
        }
    }

    public void OnDeath()
    {
        //Not sure what needs to happen here to be honest
        //need to calculate the final score based on the stats, and put it somewhere the UI can access

    }
    public int GetFinalScore()
    {
        double finalScore = 0;
        Type ScoreDataType = typeof(ScoreData);
        FieldInfo[] fields = ScoreDataType.GetFields();
        TypedReference structRef = __makeref(runScoreData);

        foreach (FieldInfo field in fields)
        {
            finalScore += Convert.ToDouble(field.GetValue(runScoreData)) * field.GetCustomAttribute<ScoreDataAttribute>().PointsPerValue;
        }

        return Convert.ToInt32(finalScore);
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
    [ScoreData(Name = "Enemies Defeated",PointsPerValue = 10)]
    public int enemiesDefeated;
    [ScoreData(Name = "Items Collected", PointsPerValue = 1)]
    public int itemsCollected;
    [ScoreData(Name = "Damage Taken", PointsPerValue = 5)]
    public int damageTaken;
    [ScoreData(Name = "Damage Dealt", PointsPerValue = 5)]
    public int damageDealt;
    [ScoreData(Name = "Levels Beat", PointsPerValue = 25)]
    public int levelsBeat;
    [ScoreData(Name = "Consumables Consumed", PointsPerValue = 5)]
    public int consumablesUsed;
    [ScoreData(Name = "Buffs Collected", PointsPerValue = 5)]
    public int buffsCollected;
    [ScoreData(Name = "Time in levels", PointsPerValue = 1)]
    public int timeInLevels;
    [ScoreData(Name = "Angels on a satellite", PointsPerValue = 10)]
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

public class ScoreDataAttribute : Attribute
{
    public string Name;
    public int PointsPerValue = 1;
}