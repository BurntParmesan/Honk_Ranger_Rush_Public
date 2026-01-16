using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }
    protected JObject SaveData;
    public string SavePath;
    public string SaveFileName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        Instance = this;

        //check if dont exist
        if (!DoesSaveFileExist(SavePath, SaveFileName))
        {
            //if it doesn't, make a file
            CreateSaveFile(SavePath, SaveFileName);
        }
        LoadDataFromSaveFile(SavePath, SaveFileName);
    }

    // Update is called once per frame
    void Update()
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
                SaveData.Add(new JProperty("SaveData", null));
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
}
