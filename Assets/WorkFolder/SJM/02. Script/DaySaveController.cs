using System;
using UnityEngine;



[Serializable]
public class DayCheckpoint
{
    public int day;
    public int targetQuota;
    public int[] monsterIds;
}


public class DaySaveController : MonoBehaviour
{
    private const string DayKey = "Saved_CurrentDay";
    private const string HasSaveKey = "Saved_HasData";

    [Header("References")]
    [SerializeField] private TimeManager _timeManager;

    [Header("Day Settings")]
    [SerializeField] private int _minDay = 1;
    [SerializeField] private int _maxDay = 5;
    [SerializeField] private bool _loadOnStart = true;
    [SerializeField] private bool _autoSaveOnDayChange = true;

    private int _lastObservedDay;

    public bool HasSaveData => PlayerPrefs.GetInt(HasSaveKey, 0) == 1;

    private void Awake()
    {
        if (_timeManager == null)
        {
            _timeManager = FindFirstObjectByType<TimeManager>();
        }

        _lastObservedDay = TimeManager.CurrentDay;
    }

    private void Start()
    {
        if (_loadOnStart && HasSaveData)
        {
            ApplySavedDayToGame();
        }
    }

    private void Update()
    {
        if (!_autoSaveOnDayChange) return;

        if (TimeManager.CurrentDay != _lastObservedDay)
        {
            _lastObservedDay = TimeManager.CurrentDay;
            SaveCurrentDay();
        }
    }

    public void SaveCurrentDay()
    {
        int clampedDay = Mathf.Clamp(TimeManager.CurrentDay, _minDay, _maxDay);
        PlayerPrefs.SetInt(DayKey, clampedDay);
        PlayerPrefs.SetInt(HasSaveKey, 1);
        PlayerPrefs.Save();
    }

    public void StartNewGame()
    {
        DeleteSave();
        TimeManager.CurrentDay = _minDay;
        _lastObservedDay = _minDay;
        SaveCurrentDay();

        ApplyDayToTimeManager(_minDay);
    }

    public bool ContinueGame()
    {
        if (!HasSaveData)
        {
            StartNewGame();
            return false;
        }

        int savedDay = Mathf.Clamp(PlayerPrefs.GetInt(DayKey, _minDay), _minDay, _maxDay);
        TimeManager.CurrentDay = savedDay;
        _lastObservedDay = savedDay;

        ApplyDayToTimeManager(savedDay);
        return true;
    }

    public void OnClickNewGame() => StartNewGame();
    public void OnClickContinue() => ContinueGame();

    public void DeleteSave()
    {
        PlayerPrefs.DeleteKey(DayKey);
        PlayerPrefs.DeleteKey(HasSaveKey);
        PlayerPrefs.Save();
    }

    private void ApplySavedDayToGame()
    {
        int savedDay = Mathf.Clamp(PlayerPrefs.GetInt(DayKey, _minDay), _minDay, _maxDay);
        TimeManager.CurrentDay = savedDay;
        _lastObservedDay = savedDay;

        ApplyDayToTimeManager(savedDay);
    }

    private void ApplyDayToTimeManager(int day)
    {
        if (_timeManager == null)
        {
            _timeManager = FindFirstObjectByType<TimeManager>();
        }

        if (_timeManager != null)
        {
            TimeManager.CurrentDay = day;
            _timeManager.ResetCurrentTime();
            _timeManager.ResetUI();
        }
    }
}