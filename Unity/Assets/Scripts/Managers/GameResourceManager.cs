// File Created: 22/01/2026
// Author: Felix Turgeon
// A manager that holds a reference to all IdentifiableScriptableObjects in the game. Used primarily by the save manager
//

using System.Collections.Generic;
using UnityEngine;
using System;
public class GameResourceManager : MonoBehaviour
{
    public static GameResourceManager Instance { get; private set; }
    private Dictionary<string, object> Definitions;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this);
        }
        Instance = this;
        Definitions = new();
        var t = Resources.LoadAll<IdentifiableScriptableObject>("");
        foreach(IdentifiableScriptableObject def in t)
        {
            if(def.ID == null) def.ID = Guid.NewGuid().ToString();
            Definitions.TryAdd(def.ID, def);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool TryGetDefinitionByID<T>(string ID, out T obj)
    {
        object value = null;
        if(Definitions.TryGetValue(ID, out value))
        {
            if(value is T)
            {
                obj = (T)value;
                return true;
            }
        }
        obj = default(T);
        return false;
    }
}
