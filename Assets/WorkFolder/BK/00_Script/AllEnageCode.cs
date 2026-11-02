using System;
using UnityEngine;
using WorkFolder.PJH._00.Scripts;

namespace WorkFolder.BK._00_Script
{
    public class AllEnageCode : MonoBehaviour
    {
       public static AllEnageCode Instance;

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
           Logging.Log("전체에너지:"+AllEnage);
       }
    }
}