using System.Collections.Generic;
using UnityEngine;

// File Created: 16/01/2026
// Author: Aimee Shields
// A short description of the script's purpose and features
// 
//
// Ver. 0.01: DD/MM/YYYY: AuthorName
// +Features present in the initial version are listed here.
//


public class EventManager : MonoBehaviour
{
    private Queue<Event> eventQueue;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddEvent(Event newEvent)
    {
        //eventQueue.Enqueue(newEvent);
    }

    public void ProcessEvents()
    {
        //if (eventQueue.Count <= 0)
        //{
        //    return;
        //}

        //while (eventQueue.Count > 0) 
        //{ 
        //    Event thisEvent = eventQueue.Dequeue();

        //    EventType type = thisEvent.Type;

        //}

    }
    
}

public class Event : MonoBehaviour
{
    //public enum EventType
    //{
    //    GameEvent,
    //    InputEvent
    //}

    ////Properties
    //EventType eventType;

    ////Getters
    //public EventType Type {  get { return eventType; } }  


}