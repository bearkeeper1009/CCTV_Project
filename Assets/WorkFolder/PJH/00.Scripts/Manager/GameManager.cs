using System;
using DG.Tweening;
using UnityEngine;
using WorkFolder.PJH._00.Scripts.Manager;
using WorkFolder.PJH._00.Scripts.Monster;
using WorkFolder.PJH._00.Scripts.UI;

namespace WorkFolder.PJH._00.Scripts
{
    public class GameManager : MonoBehaviour
    {
        [Header("Components")]
        [field:SerializeField] public ElectricalManager ElectricalManager{get; private set;}
        [field:SerializeField] public TimeManager TimeManager {get; private set;}
        [field:SerializeField] public DayManager DayManager { get; private set; }
        [field:SerializeField] public PJH_SoundManager SoundManager { get; private set; }
        [field:SerializeField] public CameraManager CameraManager { get; private set; }
        [field:SerializeField] public VideoPanelController VideoManager { get; private set; }
        [field: SerializeField] public MonsterSpawnManager MonsterSpawnManager { get; private set; }
        [field : SerializeField] public MonsterDeadPlayer MonsterDeadPlayer { get; private set; }

        public static GameManager Instance{get; private set;}
        public bool IsGamePlaying { get; private set; } = true;


        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }


        public void ResumeGame()
        {
            IsGamePlaying = true;
        }

        public void StopGame()
        {
            IsGamePlaying = false;
        }

        
    }
}
