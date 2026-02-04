using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using static HonkEvent;


// File Created: 16/01/2026
// Author: Aimee Shields
// A short description of the script's purpose and features
// 
//
// Ver. 0.01: DD/MM/YYYY: AuthorName
// +Features present in the initial version are listed here.
//


public class HonkEventManager : MonoBehaviour
{
    private Queue<HonkEvent> eventQueue;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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
public class HonkEvent : UnityEvent
{
    public enum HonkEventType
    {
        GameEvent,
        InputEvent,
        EnemyDeathEvent
    }

    //Properties
    HonkEventType eventType;
    string subjectName;
    GameObject subjectObject = null;
    string message;

    //Getters
    public HonkEventType Type { get { return eventType; } }
    public string SubjectName { get { return subjectName; } }
    public GameObject SubjectObject { get { return subjectObject; } }
    public string Message { get { return message; } }

    public virtual void InitHonkEvent(HonkEventType type, string name, GameObject obj = null)
    {
        eventType = type;
        subjectName = name;
        subjectObject = obj;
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
    // TODO add enemy information to init function
    public override void InitHonkEvent(HonkEventType type, string name, GameObject obj = null)
    {
        base.InitHonkEvent (type, name, obj);
    }

    
}


