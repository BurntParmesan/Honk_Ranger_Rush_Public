// File Created: 16/01/2026
// Author: Felix Turgeon
// A manager that handles saving and loading to a JSON database
//
// Ver. 0.01: 17/01/2026: Felix Turgeon
// +Basic saving and loading functionality completed 
//
// Ver. 0.02: 18/01/2026: Felix Turgeon
// +Expanded to work with Scriptable objects 
//
// Ver. 0.03: 19/01/2026: Felix Turgeon
// +Expanded to work with ISavable interface
//
// Ver. 0.04: 20/01/2026: Felix Turgeon
// +Added ResetSaveFile function
//
// Ver. 0.04: 21/01/2026: Felix Turgeon
// +cleaned up serializer creation
//
// Ver. 0.05: 22/01/2026: Felix Turgeon
// +Replaced SerializedObject converter with IdentifiableScriptableObject Converter
// +Moved start logic to awake
//
// Ver. 0.06: 24/01/2026: Felix Turgeon
// +minor changes to accomodate Game settings being stored in the same file

// Ver 0.7: 25/01/2026: Felix Turgeon
// +Added tracking of application version when saving and loading
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SavingInterfaces;
using System;
using System.Linq;
using System.Threading;
using UnityEngine;
using static HonkSceneTools.HonkScenes;
public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }
    protected JObject SaveData;
    public string SavePath;
    public string SaveFileName;
    protected Mutex savingMutex;
    protected JsonSerializer serializer;

    private void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        serializer = JsonSerializer.Create();
        serializer.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
        serializer.NullValueHandling = NullValueHandling.Include;
        serializer.ObjectCreationHandling = ObjectCreationHandling.Replace;

        Instance = this;
        savingMutex = new Mutex(false);
        //check if dont exist
        if (!DoesSaveFileExist(SavePath, SaveFileName))
        {
            //if it doesn't, make a file
            CreateSaveFile(SavePath, SaveFileName);
        }
        if(!LoadDataFromSaveFile(SavePath, SaveFileName))
        {
            CreateSaveFile(SavePath, SaveFileName);
            LoadDataFromSaveFile(SavePath, SaveFileName);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    protected bool CreateSaveFile(string path, string filename)
    {
        //check if persistent data path exists
        if (System.IO.Directory.Exists(Application.persistentDataPath))
        {
            //check if data path exists, if not make it
            if (!System.IO.Directory.Exists(System.IO.Path.Combine(Application.persistentDataPath, path)))
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.Combine(Application.persistentDataPath, path));
            }
            try
            {
                var file = System.IO.File.Create(System.IO.Path.Combine(Application.persistentDataPath, path, (filename + ".json")));
                Debug.Log("save file created: " + file.Name);
                file.Close();

                SaveData = new JObject();
                SaveData.Add(new JProperty("SaveData", new JObject()));
                WriteDataToSaveFile(path, filename);

            }
            catch (Exception e)
            {
                Debug.LogError("Could not create save file. Error: " + e.Message);
                return false;
            }
            return true;

        }
        return false;
    }
    protected bool DoesSaveFileExist(string path, string filename)
    {
        return System.IO.File.Exists(System.IO.Path.Combine(Application.persistentDataPath, path, (filename + ".json")));
    }

    private bool LoadDataFromSaveFile(string path, string filename)
    {
        try
        {
            SaveData = JObject.Parse(System.IO.File.ReadAllText(System.IO.Path.Combine(Application.persistentDataPath, path, (filename + ".json"))));
            if(TryLoadData("MetaData", "GameVersion", out string SaveVer))
            {
                if(SaveVer == Application.version)
                {
                    Debug.Log("save file loaded. " + SaveData.Count + " entries found.");
                }
                else
                {
                    Debug.LogError("Game Version in save file does not match application version, creating new save file.");
                }
            }
            else
            {
                Debug.LogWarning("Game Version cannot be found, save file may not be compatible!");
                Debug.Log("save file loaded. " + SaveData.Count + " entries found.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Could not load save file. Error: " + e.Message);
            return false;
        }
        return true;
    }
    private bool WriteDataToSaveFile(string path, string filename)
    {
        try
        {
            TrySaveData("MetaData", "LastWriteTime",DateTime.Now);
            TrySaveData("MetaData", "GameVersion", Application.version);
            System.IO.File.WriteAllText(System.IO.Path.Combine(Application.persistentDataPath, path, (filename + ".json")), SaveData.ToString());
            Debug.Log("save data saved to file: " + (filename + ".json"));
        }
        catch (Exception e)
        {
            Debug.LogError("Could not save data to file. Error: " + e.Message);
            return false;
        }
        return true;
    }

    //will attempt to write provided object to the json data object
    public bool TrySaveData<T>(string DataPath,string DataName, T Data)
    {
        savingMutex.WaitOne();

        try
        {
            if (DataPath == null) return false;
            JToken serializedData = JToken.FromObject(Data, serializer);
            JToken path;
            if (DataPath == "")
            {
                path = SaveData;

            }
            else
            {
                path = SaveData.SelectToken(DataPath);
            }
        if (path != null)
        {
            if (path.Children().Any())
            {
                SaveData.SelectToken(DataPath)[DataName] = serializedData;
            }
            else
            {
                //no children... yet
                (SaveData.SelectToken(DataPath) as JObject).Add(new JProperty(DataName, serializedData));

            }
        }
        else
        {
            JObject posInPath = SaveData;
            var splitPath = DataPath.Split('.');
            foreach (var pathEntry in splitPath)
            {
                if (posInPath.SelectToken(pathEntry) == null)
                {
                    //create entry, move on
                    posInPath.Add(new JProperty(pathEntry, new JObject()));
                    posInPath = posInPath[pathEntry] as JObject;
                }
                else
                {
                    if (posInPath.SelectToken(pathEntry).Children().Any())
                    {
                        posInPath = posInPath.SelectToken(pathEntry) as JObject;
                    }
                    else
                    {
                        //position in path refers to a value and not a directory, overwrite with empty dir
                        posInPath[pathEntry] = new JObject();
                        posInPath = posInPath.SelectToken(pathEntry) as JObject;
                    }
                }
            }
            var p = SaveData.SelectToken(DataPath) as JObject;
            (SaveData.SelectToken(DataPath) as JObject).Add(new JProperty(DataName, serializedData));

        }
        return true;
    }catch(Exception e)
        {
            Debug.LogError("Could not save data! Error: " + e.Message);
            return false;
        }
        finally
        {
            savingMutex.ReleaseMutex();
        }
    }

    public bool TryLoadData<T>(string DataPath, string DataName,out T Data) {
        try
        {
            var path = SaveData.SelectToken(DataPath);
            if (path != null)
            {
                var jsonData = path[DataName];
                Data = jsonData.ToObject<T>(serializer);
                return true;
            }
            else
            {
                Data = default(T);
                return false;
            }
        }
        catch(Exception e)
        {
            Data = default(T);
            return false;
        }
    }

    //need to find a better name for this, but gets all ISavables in the scene and tells them to ISave
    //this can be an expensive operation, and shouldn't be done often.
    //this only works on items that are managed by unity
    public void TriggerSaveData(bool writeToFile, bool skipSavableCall = false)
    {
        //Dont save if we were just in tutorial
        if (GameManager.Instance.previousScene == HonkScene.EHonkScene.Tutorial)
            return;

        if (!skipSavableCall)
        {
            foreach (var savable in FindObjectsByType<UnityEngine.Object>(FindObjectsSortMode.None).OfType<ISavable>())
            {
                savable.SaveAllData();
            }
        }
        if (writeToFile)
        {
            WriteDataToSaveFile(SavePath,SaveFileName);
        }
    }

    //this only works on items that are managed by unity
    public void TriggerLoadData()
    {
        foreach (var savable in FindObjectsByType<UnityEngine.Object>(FindObjectsSortMode.None).OfType<ISavable>())
        {
            savable.LoadAllData();
        }
    }

    public void ResetSaveFile()
    {
        TrySaveData("", "SaveData", new JObject());
        WriteDataToSaveFile(SavePath, SaveFileName);
    }
}


//converts scriptable objects to and from an asset reference path
public class IdentifiableScriptableObjectJsonConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(IdentifiableScriptableObject) || objectType.IsSubclassOf(typeof(IdentifiableScriptableObject));
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (objectType.IsSubclassOf(typeof(IdentifiableScriptableObject)))
        {
            string value = reader.Value as string;
            GameResourceManager.Instance.TryGetDefinitionByID(value, out IdentifiableScriptableObject def);
            return def;
        }
        else
        {
            throw new JsonSerializationException("Object is not of type IdentifiableScriptableObject");
        }
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        var obj = (IdentifiableScriptableObject)value;
        writer.WriteValue(obj.ID);
    }
}