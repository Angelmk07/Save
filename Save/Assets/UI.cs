using TMPro;
using UnityEngine;

public class UI : MonoBehaviour
{
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private TMP_Text playTimeText;

    private SaveData data;
    private Timer timer;

    public void Loadout(SaveData saveData, Timer gameTimer)
    {
        data = saveData;
        timer = gameTimer;

        data.OnPointsChanged += UpdatePointsText;

        UpdatePointsText(data.Points);
        UpdatePlayTimeText();
    }

    private void Update()
    {
        UpdatePlayTimeText();
    }

    private void UpdatePointsText(int points)
    {
        pointsText.text = $"Points: {points}";
    }

    private void UpdatePlayTimeText()
    {
        if (timer == null) return;
        playTimeText.text = $"Time: {timer.GetCurrentPlayTime():F1}";
    }

    private void OnDestroy()
    {
        if (data != null)
            data.OnPointsChanged -= UpdatePointsText;
    }
}