using System;
using System.Collections;
using TMPro;
using UnityEngine;
using WorkFolder.BK._00_Script;
using WorkFolder.PJH._00.Scripts;

public class TimeManager : MonoBehaviour
{
    [Header("Text UI")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI dayText;
    
    [Header("values")]
    [SerializeField] private int addTimeAmount;

    public static int CurrentDay = 1;
    private float _currentTime = 0f;

    private int _lastHours = -1;
    

    
    private void Update()
    {
        if (!GameManager.Instance.IsGamePlaying) return;

        _currentTime += addTimeAmount;
        
        TimeSpan timeSpan = TimeSpan.FromSeconds(_currentTime);
        int currentHour = timeSpan.Hours;
        
        // 일차 시간 다 되면 죽는 코드 여따 넣으면 될듯


        if (currentHour != _lastHours)
        {
            _lastHours = currentHour;
            timerText.text = $"{currentHour} AM"; 
        }
        
        
        
    }


    private void Awake()
    {
        CurrentDay = 1;
    }


    private void Start()
    {
        dayText.text = $"0{CurrentDay} / 05";
    }


    public void ResetCurrentTime()
    {
        _currentTime = 0f;
    }

    
    public void HandleAddDay()
    {
        CurrentDay = Mathf.Clamp(CurrentDay + 1, 1, 5);
        ResetCurrentTime();
    }

    public void ResetUI()
    {
        dayText.text = $"0{CurrentDay} / 05";
    }
}
