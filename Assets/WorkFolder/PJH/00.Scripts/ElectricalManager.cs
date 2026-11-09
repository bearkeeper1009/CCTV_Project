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

        public int CurrentEt { get; private set; } = 100;
        private int _currentEtLevel;


        private void Update()
        {
            CurrentEt = Mathf.Clamp(CurrentEt, 0, 100);
            batteryText.text = $"{CurrentEt.ToString()}%";

            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                CurrentEt -= 10;
            }
            
            if (Keyboard.current.dKey.wasPressedThisFrame)
            {
                CurrentEt += 10;
            }

            int level = CurrentEt / 10;
            Debug.Log(level);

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

        public void UseElectrical(int amount)
        {
            CurrentEt -= amount;
        }
    }
}
