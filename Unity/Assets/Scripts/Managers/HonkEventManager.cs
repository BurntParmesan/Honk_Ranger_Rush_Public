using System.Collections.Generic;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using static HonkEvent;


// File Created: 16/01/2026
// Author: Aimee Shields
// A short description of the script's purpose and features
// 
//
// Ver. 0.01: 05/02/2026: Aimee Shields
// + Includes basic manager structure
// + Has HonkEvent and EnemyHonkEvent derivative classes.
//
public enum HonkEventType
{
    GameEvent,
    InputEvent,
    EnemyEvent
}


public class HonkEventManager : MonoBehaviour
{
    private Queue<HonkEvent> eventQueue;
    //UnityEvent
    //Events TEST
    public HonkEvent testEvent;
    public EnemyHonkEvent enemyHitEvent;
    public EnemyHonkEvent enemyKilledEvent;
    PlayerObject playerObj;
    PlayerInstance playerInst;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        testEvent.AddListener(Test);
        enemyHitEvent.AddListener(EnemyHit);
        enemyKilledEvent.AddListener(EnemyKilledEvent);
        playerObj = GameManager.Instance.GetPlayer;
        playerInst = GameManager.Instance.PlayerInstance;
    }

    void Test(HonkEventType type, string name, HonkObject obj, HonkEntity entity)
    {
        Debug.Log("EventManager Test Log");
        Debug.Log("Type is " + type);
        Debug.Log("name is " + name);
        Debug.Log("Object is " + obj);
        Debug.Log("Object is " + entity);
    }

    void EnemyHit(HonkEventType type, string name, HonkObject obj, HonkEntity entity)
    {
        Debug.Log("EnemyHit Test Log");
        Debug.Log("Type is " + type);
        Debug.Log("name is " + name);
        Debug.Log("Object is " + obj);
        Debug.Log("Object is " + entity);
    }

    void EnemyKilledEvent(HonkEventType type, string name, HonkObject obj, HonkEntity entity)
    {
        Debug.Log("EnemyKilled Test Log");
        Debug.Log("Type is " + type);
        Debug.Log("name is " + name);
        Debug.Log("Object is " + obj);
        Debug.Log("Object is " + entity);
    }

    // Update is called once per frame
    void Update()
    {
        //ProcessEvents();
    }

    public void AddEvent(HonkEvent newEvent)
    {
        eventQueue.Enqueue(newEvent);
    }

    public void ProcessEvents()
    {
        if (eventQueue.Count <= 0)
        {
            return;
        }

        while (eventQueue.Count > 0)
        {
            HonkEvent thisEvent = eventQueue.Dequeue();
            HonkEventType type = thisEvent.Type;

        }

    }
    
}

//Base event class

[System.Serializable]
public class HonkEvent : UnityEvent<HonkEventType, string, HonkObject, HonkEntity>
{

    //Properties
    HonkEventType eventType;
    string subjectName;
    HonkObject subjectObject = null;
    HonkEntity subjecyEntity = null;
    string message;

    //Getters
    public HonkEventType Type { get { return eventType; } }
    public string SubjectName { get { return subjectName; } }
    public HonkObject SubjectObject { get { return subjectObject; } }

    public HonkEntity SubjectEntity { get { return subjecyEntity; } }
    public string Message { get { return message; } }

    public virtual void InitHonkEvent(HonkEventType type, string name, HonkObject obj = null, HonkEntity entity = null)
    {
        eventType = type;
        subjectName = name;
        subjectObject = obj;
        subjecyEntity = entity;
        message = string.Empty; 
    }
    public virtual void setMessage(string newMessage)
    {
        message = newMessage;
    }
}

// Derived class
// Delivers enemy information
public class EnemyHonkEvent : HonkEvent 
{
    // Enemy Specific Data
    EnemyInstance eventEnemyInstace;
    EnemyObject eventEnemyObject;

    public override void InitHonkEvent(HonkEventType type, string name, HonkObject obj = null, HonkEntity entity = null)
    {
        base.InitHonkEvent (type, name, obj, entity);

        if (SubjectEntity == null) 
        {
            Debug.Log("Enemy instance in event is null!");
        }
        eventEnemyInstace = entity as EnemyInstance;

        if (obj == null)
        {
            Debug.Log("Enemy instance in event is null!");
        }
        eventEnemyObject = obj as EnemyObject;
    }
}


