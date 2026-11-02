using UnityEngine;

namespace WorkFolder.PJH._00.Scripts
{
    public static class Logging
    {
         #if UNITY_EDITOR
        public static void Log(object message)
        {
            Debug.Log(message);
        }
        #endif
        

        #if UNITY_EDITOR
        public static void LogWarning(object message)
        {
            Debug.LogWarning(message);
        }
        #endif
        
        #if UNITY_EDITOR
        public static void LogError(object message)
        {
            Debug.LogError(message);    
        }
        #endif
        
    }
}