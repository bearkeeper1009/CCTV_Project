using System;
using DG.Tweening;
using UnityEngine;
using WorkFolder.PJH._00.Scripts.Manager;

namespace WorkFolder.PJH._00.Scripts
{
    public class GameManager : MonoBehaviour
    {
        [Header("Components")]
        [field:SerializeField] public ElectricalManager ElectricalManager{get; private set;}
        [field:SerializeField] public TimeManager TimeManager {get; private set;}
        [field:SerializeField] public DayFade DayFade { get; private set; }
        [field:SerializeField] public PJH_SoundManager SoundManager { get; private set; }
        [field:SerializeField] public CameraManager CameraManager { get; private set; }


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

        
    }
}
