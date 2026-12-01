using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace WorkFolder.PJH._00.Scripts
{
    public class ElectricalManager : MonoBehaviour, IUseElectrical
    {
        [Header("배터리 UI")]
        [SerializeField] private GameObject[] batteryUI;
        [SerializeField] private TextMeshProUGUI batteryText;

        public int CurrentEt { get; private set; }
        private int _currentEtLevel;


        private void Start()
        {
            CurrentEt = 100;
        }

        private void Update()
        {
            CurrentEt = Mathf.Clamp(CurrentEt, 0, 100);
            batteryText.text = $"{CurrentEt.ToString()}%";

            int level = CurrentEt / 10;

            ShowBattery(level);
            
        }
        

        private void ShowBattery(int level)
        {
            _currentEtLevel = level;
            if (level < 0) return;

            for (int i = 0; i < batteryUI.Length; i++)
            {
                batteryUI[i].SetActive(i < _currentEtLevel);
            }
        }

        public void RefreshElectrical()
        {
            CurrentEt = 100;
        }

        public void UseElectrical(int amount)
        {
            CurrentEt -= amount;
        }

        public bool CanUseElectrical()
        {
            return CurrentEt > 0;
        }
        
        //전기양 기믹
        public void AddElectrical(int amount)
        {
            CurrentEt += amount;
        }
    }
}
