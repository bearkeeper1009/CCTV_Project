using System;
using DG.Tweening;
using UnityEngine;

namespace WorkFolder.PJH._00.Scripts
{
    public class GameManager : MonoBehaviour
    {
        [Header("Components")]
        [field:SerializeField] public ElectricalManager ElectricalManager{get; private set;}
        
        
        public static GameManager Instance{get; private set;}
        public bool isGamePlaying = true;

        public DayCutScene dayCutScene;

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
