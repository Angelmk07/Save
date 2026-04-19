using UnityEngine;
using System.IO;

class JsonSave : ISaveLoad
{
    private string savePath = Path.Combine(Application.persistentDataPath, "save.json");

    public void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(savePath, json);
    }

    public SaveData Load()
    {
        if (HasSave())
        {
            string json = File.ReadAllText(savePath);
            return JsonUtility.FromJson<SaveData>(json);
        }
        return new SaveData();
    }

    public bool HasSave()
    {
        return File.Exists(savePath);
    }
}