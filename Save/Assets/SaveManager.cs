using UnityEngine;

public static class SaveManager
{
    private static ISaveLoad currentSaver;

    public static void Initialize(string saveType)
    {
        if (saveType == "PlayerPrefs")
            currentSaver = new PlayerPrefsSave();
        else if (saveType == "Json")
            currentSaver = new JsonSave();
        else
            Debug.LogError("Unknown save type: " + saveType);
    }

    public static void Save(SaveData data)
    {
        if (currentSaver != null)
            currentSaver.Save(data);
    }

    public static SaveData Load()
    {
        if (currentSaver != null)
            return currentSaver.Load();
        return new SaveData();
    }

    public static bool HasSave()
    {
        if (currentSaver != null)
            return currentSaver.HasSave();
        return false;
    }
}