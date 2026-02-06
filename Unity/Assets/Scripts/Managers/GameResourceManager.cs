// File Created: 22/01/2026
// Author: Felix Turgeon
// A manager that holds a reference to all IdentifiableScriptableObjects in the game. Used primarily by the save manager
//
// Ver 0.1.0: 05/02/2026: Felix Turgeon
// +fixed null check in TryGetObjectFromPool

using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;
using NUnit.Framework.Api;
public class GameResourceManager : MonoBehaviour
{
    public static GameResourceManager Instance { get; private set; }
    private Dictionary<string, object> Definitions;

    //not sure how to enforce, but key must be a prefab.
    private Dictionary<GameObject, List<GameObject>> ObjectPool;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        Instance = this;
        Definitions = new();
        var t = Resources.LoadAll<IdentifiableScriptableObject>("");
        foreach (IdentifiableScriptableObject def in t)
        {
            if (def.ID == null) def.ID = Guid.NewGuid().ToString();
            Definitions.TryAdd(def.ID, def);
        }
        ObjectPool = new Dictionary<GameObject, List<GameObject>>();

    }

    public void ClearObjectPool()
    {
        foreach (List<GameObject> list in ObjectPool.Values)
        {
            foreach (GameObject obj in list)
            {
                if (obj != null)
                {
                    GameObject.Destroy(obj);
                }
            }
        }
        ObjectPool.Clear();
    }
    // Update is called once per frame
    void Update()
    {

    }

    public bool TryGetDefinitionByID<T>(string ID, out T obj)
    {
        object value = null;
        if (Definitions.TryGetValue(ID, out value))
        {
            if (value is T)
            {
                obj = (T)value;
                return true;
            }
        }
        obj = default(T);
        return false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Prefab">MUST BE A PREFAB, WILL NOT WORK WITH REGULAR GAME OBJECTS!</param>
    /// <param name="pooledObject"></param>
    /// <returns></returns>
    public bool TryGetObjectFromPool(GameObject Prefab, out GameObject pooledObject)
    {
        try
        {
            if (!ObjectPool.ContainsKey(Prefab))
            {
                ObjectPool.Add(Prefab, new List<GameObject>());
            }
            else
            {
                //check pool for null entries

                var objList = ObjectPool[Prefab];
                for(int i = objList.Count() - 1; i >= 0; i--)
                {
                    if(objList[i] is null)
                    {
                        objList.RemoveAt(i);
                    }
                }
            }

            var list = ObjectPool[Prefab];
            var results = list.Where(x => x!= null && x.activeInHierarchy == false);
            if (results.Any())
            {
                //get er, and return
                if (results.First() != null)
                {
                    pooledObject = results.First();
                    return true;
                }
            }
            else
            {
                //create a new one, pool it, and pass er around
                GameObject obj = Instantiate(Prefab);
                obj.SetActive(false);
                list.Add(obj);
                pooledObject = obj;
                return true;
            }

        }
        catch (Exception ex)
        {
            Debug.LogError(ex);
        }
        pooledObject = null;
        return false;
    }
}
