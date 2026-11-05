using System;
using UnityEngine;
using UnityEngine.InputSystem;
using WorkFolder.PJH._00.Scripts;

namespace WorkFolder.BK._00_Script
{
    public class AllEnageCode : MonoBehaviour
    {
        [SerializeField] private int[] dayMaxEnergy;
        
       public static AllEnageCode Instance;
       public event Action<int> AllEnageChanged;
       public event Action FullMaxEnergy;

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
           
           if (AllEnage >= dayMaxEnergy[0])
           {
               FullMaxEnergy?.Invoke();
               AllEnage = 0;
           }
           
           AllEnageChanged?.Invoke(AllEnage);
           Logging.Log("전체에너지:"+AllEnage);
       }
    }
}