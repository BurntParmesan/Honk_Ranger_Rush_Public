using System.Collections.Generic;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using static HonkEvent;


// File Created: 16/01/2026
// Author: Aimee Shields
// An event manager that acts as an extension of the existing UnityEvents system
// to deliver custom game information in events that can be accessed
// independently of invocation.
// 
//
// Ver. 0.01: 05/02/2026: Aimee Shields
// + Includes basic manager structure
// + Has HonkEvent and EnemyHonkEvent derivative classes.
public enum HonkEventType
{
    GameEvent,
    InputEvent,
    EnemyEvent,
    DamageEvent
}

// EVENT NOTES: 
// To add a new custom event in the manager:
// + Declare a public HonkEvent under Events
// + Assign it a new HonkEvent under Start()
// + Call InitHonkEvent() on it to give it default values and a name

// To invoke the event:
// + Access the event manager through the game manager
// + Call honkEventManager.yourEvent.Invoke() where you
//   want that event to be triggered, passing in the relevant parameters:
//   (HonkEventType type, string name, HonkObject obj, HonkEntity entity)
// + If you want that event call's information to be accessible until
//   the next time it gets called, call InitHonkEvent() with the same
//   parameters directly after.

// To add a listener in a script for that event:
// + In the scripts that need to be notified when it pops off, create
//   an OnXYZEvent function with the base parameters in a HonkEvent:
//   (HonkEventType type, string name, HonkObject obj, HonkEntity entity)
//   and access the event via the event manager
//   to run AddListener(OnXYZEvent)
// + When the event is invoked, that listener will be notified and run.

public class HonkEventManager : MonoBehaviour
{

    //      ACTIVE GAME EVENTS      //
    //public HonkEvent testEvent;
    public EnemyHonkEvent enemyKilledEvent;
    public EnemyHonkEvent enemyDamagedEvent;

    public HonkEvent playerPickedUpItemEvent;
    public DamageHonkEvent playerDamagedEvent;


    PlayerObject playerObj;
    PlayerInstance playerInst;

    public HonkEventManager()
    {
        // EVENT CREATION
        //testEvent = new HonkEvent();
        enemyKilledEvent = new EnemyHonkEvent();
        playerPickedUpItemEvent = new HonkEvent();
        playerDamagedEvent = new DamageHonkEvent();
        enemyDamagedEvent = new EnemyHonkEvent();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // EVENT BASE INIT CALL
        //testEvent.InitHonkEvent(HonkEventType.GameEvent, "TEST");
        enemyKilledEvent.InitHonkEvent(HonkEventType.EnemyEvent, "DeathTest");

        playerPickedUpItemEvent.InitHonkEvent(HonkEventType.GameEvent, "playerPickedUpItemEvent");

        enemyDamagedEvent.InitHonkEvent(HonkEventType.DamageEvent, "EnemyDamagedEvent");
        playerDamagedEvent.InitHonkEvent(HonkEventType.DamageEvent, "PlayerDamagedEvent");


        // LISTENERS
        //testEvent.AddListener(Test);
        enemyKilledEvent.AddListener(EnemyKilledEvent);

        playerObj = GameManager.Instance.GetPlayer;
        playerInst = GameManager.Instance.PlayerInstance;
    }

    void Test(HonkEventType type, string name, HonkObject obj, object Value)
    {
        Debug.Log("EventManager Test Log");
        Debug.Log("Type is " + type);
        Debug.Log("name is " + name);
        Debug.Log("Object is " + obj);
        //Debug.Log("Object is " + entity);
        
    }

    void EnemyKilledEvent(HonkEventType type, string name, HonkObject obj, object Value)
    {
        Debug.Log("EnemyKilled Test Log");
        Debug.Log("Type is " + type);
        Debug.Log("name is " + name);
        Debug.Log("Object is " + obj);
        //Debug.Log("Object is " + entity);
        //GameManager.Instance.PlayerInstance.taskList.OnEnemyKilled(type, name, obj, entity);
    }

    // Update is called once per frame
    void Update()
    {
    }

}

//Base event class

[System.Serializable]
public class HonkEvent : UnityEvent<HonkEventType, string, HonkObject, object>
{

    //Properties
    protected HonkEventType eventType;
    protected string subjectName;
    protected HonkObject subjectObject = null;
    protected HonkEntity subjecyEntity = null;
    protected string message;

    //Getters
    public HonkEventType Type { get { return eventType; } }
    public string SubjectName { get { return subjectName; } }
    public HonkObject SubjectObject { get { return subjectObject; } }

    public HonkEntity SubjectEntity { get { return subjecyEntity; } }
    public string Message { get { return message; } }

    public virtual void InitHonkEvent(HonkEventType type, string name, HonkObject obj = null)
    {
        eventType = type;
        subjectName = name;
        subjectObject = obj;
        if (obj != null)
        {
            subjecyEntity = obj.honkEntity;
        }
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

    public override void InitHonkEvent(HonkEventType type, string name, HonkObject obj = null)
    {
        base.InitHonkEvent (type, name, obj);

        if (SubjectEntity == null) 
        {
            Debug.Log("Enemy instance in event is null!");
        }
        eventEnemyInstace = subjecyEntity as EnemyInstance;

        if (obj == null)
        {
            Debug.Log("Enemy instance in event is null!");
        }
        eventEnemyObject = obj as EnemyObject;
    }
}

// Derived class
// Delivers damage information
public class DamageHonkEvent : HonkEvent
{
    int damageAmount;

    public override void InitHonkEvent(HonkEventType type, string name, HonkObject obj = null)
    {
        base.InitHonkEvent(type, name, obj);
    }
    
}


