using UnityEngine;

public class BootStrapper : MonoBehaviour
{
    [SerializeField] private Click clicker;
    [SerializeField] private string saveType = "PlayerPrefs";
    [SerializeField] private Timer timer;
    [SerializeField] private UI ui;
    private void Awake()
    {
        SaveManager.Initialize(saveType);

        SaveData loadedData = SaveManager.Load();

        clicker.Loadout(loadedData);
        timer.Loadout(loadedData);
        ui.Loadout(loadedData, timer);

        loadedData.NotifyCurrentValues();
    }
}