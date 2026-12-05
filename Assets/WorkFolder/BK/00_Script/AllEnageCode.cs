using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using WorkFolder.PJH._00.Scripts;
using WorkFolder.PJH._00.Scripts.Manager;

namespace WorkFolder.BK._00_Script
{
    public class AllEnageCode : MonoBehaviour
    {
        [SerializeField] private EachDayEnergy eachDayEnergy;
        
        public int TodayEnergy => eachDayEnergy.ToDayEnergy;
        
       public static AllEnageCode Instance;
       
       public event Action<int> AllEnageChanged; // 에너지 얻어질때 마다
       public event Action FullMaxEnergy; // 각 일차 할당량 다 채웠을 때

       public int AllEnergy {get; private set; }
       public int AllObservation {get; private set; }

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

       private void Update()
       {
           if (Keyboard.current.kKey.wasPressedThisFrame)
           {
               FullMaxEnergy?.Invoke();
           }
       }


       private void OnEnable()
       {
           FullMaxEnergy += GameManager.Instance.TimeManager.HandleAddDay;
           FullMaxEnergy += GameManager.Instance.DayManager.DayCutScene;
           FullMaxEnergy += GameManager.Instance.ElectricalManager.RefreshElectrical;
       }


       private void OnDisable()
       {
           FullMaxEnergy -= GameManager.Instance.TimeManager.HandleAddDay;
           FullMaxEnergy -= GameManager.Instance.DayManager.DayCutScene;
           FullMaxEnergy -= GameManager.Instance.ElectricalManager.RefreshElectrical;
       }
       

       public void GetAllEnage(int enage)
       {
           
           
           AllEnergy += enage;
           AllObservation += enage;
           
           if (AllEnergy >= eachDayEnergy.ToDayEnergy)
           {
               
               GameManager.Instance.DayManager.TurnOffPoweredDevices();
               
               if (TimeManager.CurrentDay == 5)
               {
                   GameManager.Instance.StopGame();
                   SceneManager.LoadScene("EndingScene");
                   return;
               }
               
               FullMaxEnergy?.Invoke();
               eachDayEnergy.NextDay();
               Debug.Log(eachDayEnergy.ToDayEnergy);
               AllEnergy = 0;
           }
           
           AllEnageChanged?.Invoke(AllEnergy);
           Debug.Log("전체에너지:"+AllEnergy);
       }

       public void MinusAllEnergy(int amount)
       {
           AllEnergy = Mathf.Clamp(AllEnergy - amount, 0, eachDayEnergy.ToDayEnergy);
           AllEnageChanged?.Invoke(AllEnergy);
       }
    }
}