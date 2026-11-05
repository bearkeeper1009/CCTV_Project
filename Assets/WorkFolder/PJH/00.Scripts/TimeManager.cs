using System;
using TMPro;
using UnityEngine;
using WorkFolder.BK._00_Script;

public class TimeManager : MonoBehaviour
{
    [Header("Text UI")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI dayText;
    
    [Header("values")]
    [SerializeField] private int addTimeMount;

    [SerializeField] private int currentDay = 1;
    private float _currentTime = 0f;

    
    private void Update()
    {
        _currentTime += addTimeMount;
        TimeSpan timeSpan = TimeSpan.FromSeconds(_currentTime);
        
        timerText.text = $"{timeSpan.Hours} AM";
        dayText.text = $"0{currentDay} / 05";
    }

    private void Start()
    {
        AllEnageCode.Instance.FullMaxEnergy += HandleAddDay;
        currentDay = Mathf.Clamp(currentDay, 1, 5);
    }

    private void OnDestroy()
    {
        AllEnageCode.Instance.FullMaxEnergy -= HandleAddDay;
    }
    
    private void HandleAddDay()
    {
        currentDay++;
    }
}
