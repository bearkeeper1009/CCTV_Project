using System;
using UnityEngine;
using UnityEngine.InputSystem;
using WorkFolder.PJH._00.Scripts;

namespace WorkFolder.BK._00_Script
{
    public class AllEnageCode : MonoBehaviour
    {
        [SerializeField] private EachDayEnergy eachDayEnergy;
        
        public int TodayEnergy => eachDayEnergy.ToDayEnergy;
        
       public static AllEnageCode Instance;
       
       public event Action<int> AllEnageChanged; // 에너지 얻어질때 마다
       public event Action FullMaxEnergy; // 각 일차 할당량 다 채웠을 때

       public int AllEnage {get; private set; }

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

       private void OnEnable()
       {
           FullMaxEnergy += GameManager.Instance.DayFade.FadeAndCutScene;
       }


       private void OnDestroy()
       {
           FullMaxEnergy -= GameManager.Instance.DayFade.FadeAndCutScene;
       }


       private void Update()
       {
           if (Keyboard.current.tKey.wasPressedThisFrame)
               Test();
       }

       [ContextMenu("Test")]
       public void Test()
       {
           GetAllEnage(20);
       }
       
       public void GetAllEnage(int enage)
       {
           AllEnage += enage;
           
           if (AllEnage >= eachDayEnergy.ToDayEnergy)
           {
               FullMaxEnergy?.Invoke();
               eachDayEnergy.NextDay();
               Debug.Log(eachDayEnergy.ToDayEnergy);
               AllEnage = 0;
           }
           
           AllEnageChanged?.Invoke(AllEnage);
           Debug.Log("전체에너지:"+AllEnage);
       }
    }
}