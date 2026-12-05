using TMPro;
using UnityEngine;
using UnityEngine.Video;

namespace WorkFolder.PJH._00.Scripts.Manager
{
    public class TimeManager : MonoBehaviour
    {
        [Header("Text UI")]
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI dayText;
    
        [Tooltip("dayDurationSeconds 60 = 현실 시간 1분")]
        [SerializeField] private int dayDurationSconds;

        [SerializeField] private VideoClip deadClip; 
        [SerializeField] private AudioClip clockClip;
    
        private bool _timeExpired;

        public static int CurrentDay = 1;
        private float _currentTime = 0f;

        private int _lastHours = -1;

   
    

    
        private void Update()
        {
            if (!GameManager.Instance.IsGamePlaying || _timeExpired) return;

            _currentTime = Mathf.Min(_currentTime + Time.deltaTime, dayDurationSconds);
        
        
            float progress = _currentTime / dayDurationSconds;
            int currentHour = Mathf.FloorToInt(progress * 6f);

            if (currentHour != _lastHours)
            {
                _lastHours = currentHour;
                timerText.text = $"{currentHour} AM";
                
                if(currentHour >= 1 && currentHour <= 5)
                    GameManager.Instance.SoundManager.PlaySfx(clockClip);
            }

            if (_currentTime >= dayDurationSconds)
            {
                _timeExpired = true;
                GameManager.Instance.MonsterDeadPlayer.ShowVideo(deadClip);
                GameManager.Instance.StopGame();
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
            _timeExpired = false;
            _lastHours = 0;
            timerText.text = "0 AM";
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
}
