using System;
using TMPro;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private float addTimeMount;
    private float _currentTime = 0f;

    
    private void Update()
    {
        _currentTime += addTimeMount;
        TimeSpan timeSpan = TimeSpan.FromSeconds(_currentTime);
        
        timerText.text = $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}";

    }
    
    
}
