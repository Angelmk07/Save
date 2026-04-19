using UnityEngine;

public class Timer : MonoBehaviour
{
    private SaveData data;
    private float sessionStartTime;

    public void Loadout(SaveData savedData)
    {
        data = savedData;
        sessionStartTime = Time.realtimeSinceStartup;
    }

    private void Update()
    {
        float currentPlayTime = data.PlayTime + (Time.realtimeSinceStartup - sessionStartTime);
    }

    private void OnApplicationQuit()
    {
        data.PlayTime += Time.realtimeSinceStartup - sessionStartTime;
        SaveManager.Save(data);
    }

    public float GetCurrentPlayTime()
    {
        if (data == null) return 0f;
        return data.PlayTime + (Time.realtimeSinceStartup - sessionStartTime);
    }
}