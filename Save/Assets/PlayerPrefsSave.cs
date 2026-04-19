using UnityEngine;

class PlayerPrefsSave : ISaveLoad
{
    private string saveKey = "GameSave";

    public void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(saveKey, json);
        PlayerPrefs.Save();
    }

    public SaveData Load()
    {
        if (HasSave())
        {
            string json = PlayerPrefs.GetString(saveKey);
            return JsonUtility.FromJson<SaveData>(json);
        }
        return new SaveData();
    }

    public bool HasSave()
    {
        return PlayerPrefs.HasKey(saveKey);
    }
}