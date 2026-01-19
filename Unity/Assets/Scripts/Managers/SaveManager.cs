using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PrimordialInterfaces;
using SavingInterfaces;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using Unity.Jobs;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }
    protected JObject SaveData;
    public string SavePath;
    public string SaveFileName;
    protected Mutex savingMutex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        Instance = this;
        savingMutex = new Mutex(false);
        //check if dont exist
        if (!DoesSaveFileExist(SavePath, SaveFileName))
        {
            //if it doesn't, make a file
            CreateSaveFile(SavePath, SaveFileName);
        }
        LoadDataFromSaveFile(SavePath, SaveFileName);
        TrySaveData("SaveData.DummyPlayerData","PuppiesFedToday",1000000);
        TrySaveData("SaveData.DummyPlayerData", "KittensSavedThisWeek", "A hundred million");

        if(TryLoadData("SaveData.DummyPlayerData", "PuppiesFedToday", out int puppiesFed))
        {
            Debug.LogWarning(puppiesFed + " PUPPIES FED, PEACE AND LOVE ON EARTH");
        }
        else
        {
            Debug.LogWarning("COULDNT FIND ANY FED PUPPIES");
        }
        WriteDataToSaveFile(SavePath, SaveFileName);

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
            Debug.Log("save file loaded. " + SaveData.Count + " entries found.");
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
            var serializer = JsonSerializer.Create();
            serializer.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            serializer.NullValueHandling = NullValueHandling.Ignore;

            JToken serializedData;
            if (DataPath == null || DataPath.Count() == 0) return false;
            if(Data is ScriptableObject SOD)
            {
                //we cant serialize a SO, so we're pulling a reference to it instead.
                serializedData = JToken.FromObject(AssetDatabase.GetAssetPath(SOD), serializer);
            }
            else
            {
                serializedData = JToken.FromObject(Data, serializer);
            }

            var path = SaveData.SelectToken(DataPath);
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
                Data = jsonData.ToObject<T>();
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
    
    public bool TryLoadScriptableObjectData<T>(string DataPath, string DataName, out T Data) where T: ScriptableObject
    {
        try
        {
            var path = SaveData.SelectToken(DataPath);
            if (path != null)
            {
                var jsonData = path[DataName];
                Data = AssetDatabase.LoadAssetAtPath<T>(jsonData.Value<string>());
                return true;
            }
            else
            {
                Data = default(T);
                return false;
            }
        }
        catch (Exception e)
        {
            Data = default(T);
            return false;
        }
    }
    //need to find a better name for this, but gets all ISavables in the scene and tells them to ISave
    //this can be an expensive operation, and shouldn't be done often.
    //this only works on items that are managed by unity
    public void TriggerSaveData(bool writeToFile)
    {
        foreach (var savable in FindObjectsByType<UnityEngine.Object>(FindObjectsSortMode.None).OfType<ISavable>())
        {
            savable.SaveAllData();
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
}