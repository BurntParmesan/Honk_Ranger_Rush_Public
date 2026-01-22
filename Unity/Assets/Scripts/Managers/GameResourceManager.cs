using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public class GameResourceManager : MonoBehaviour
{
    private Dictionary<string, object> Definitions;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Definitions = new Dictionary<string, object>();
        Resources.FindObjectsOfTypeAll<HonkDefinition>().ToList().ForEach(x => Definitions.Add(x.ID.ToString(), x));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool TryGetDefinitionByID<T>(string ID, out T obj)
    {

        var def = Definitions[ID];

        obj = default(T);
        return false;
    }
}
