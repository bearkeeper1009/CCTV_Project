using System;
using UnityEngine;
using WorkFolder.PJH._00.Scripts;

namespace WorkFolder.BK._00_Script
{
    public class AllEnageCode : MonoBehaviour
    {
       public static AllEnageCode Instance;
       public event Action<int> AllEnageChanged;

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

       public void GetAllEnage(int enage)
       {
           AllEnage += enage;
           AllEnageChanged?.Invoke(AllEnage);
           Logging.Log("전체에너지:"+AllEnage);
       }
    }
}