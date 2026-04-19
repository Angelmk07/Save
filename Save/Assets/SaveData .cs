using System;
using UnityEngine;

[Serializable]
public class SaveData
{
    [SerializeField] private int points;
    [SerializeField] private float playTime;

    public event Action<int> OnPointsChanged;

    public int Points
    {
        get => points;
        set
        {
            if (points == value) return;
            points = value;
            OnPointsChanged?.Invoke(points);
        }
    }

    public float PlayTime
    {
        get => playTime;
        set => playTime = value;
    }

    public void NotifyCurrentValues()
    {
        OnPointsChanged?.Invoke(points);
    }
}