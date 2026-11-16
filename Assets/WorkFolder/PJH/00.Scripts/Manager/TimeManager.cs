using System;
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
    [SerializeField] private int addTimeMount;

    public static int CurrentDay = 1;
    private float _currentTime = 0f;
    

    
    private void Update()
    {
        if (GameManager.Instance.isGamePlaying) return;
        
        _currentTime += addTimeMount;
        TimeSpan timeSpan = TimeSpan.FromSeconds(_currentTime);
        
        timerText.text = $"{timeSpan.Hours} AM";
    }

    private void Awake()
    {
        CurrentDay = 1;
    }


    private void Start()
    {
        AllEnageCode.Instance.FullMaxEnergy += HandleAddDay;
        dayText.text = $"0{CurrentDay} / 05";
    }

    private void OnDestroy()
    {
        AllEnageCode.Instance.FullMaxEnergy -= HandleAddDay;
    }
    
    private void HandleAddDay()
    {
        CurrentDay = Mathf.Clamp(CurrentDay + 1, 1, 5);
        dayText.text = $"0{CurrentDay} / 05";
    }
}
