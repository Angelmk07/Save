using UnityEngine;

public class Click : MonoBehaviour
{
    private float time;
    private SaveData data;
    [SerializeField] private int multiplier;

    public void Loadout(SaveData pointsInSave)
    {
        data = pointsInSave;
    }

    public void OnClickIn()
    {
        time = Time.realtimeSinceStartup;
    }

    public void OnClickOut()
    {
        time = Time.realtimeSinceStartup - time;
        data.Points += multiplier * (int)time;
        SaveManager.Save(data);
    }
}