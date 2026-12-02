using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Video;
using WorkFolder.PJH._00.Scripts.Monster;

namespace WorkFolder.PJH._00.Scripts
{
    public class DayManager : MonoBehaviour
    {
        [Header("Fade Settings")]
        [SerializeField] private CanvasGroup fadePanel;
        [SerializeField] private float fadeDuration;
        
        [Header("일차 영상")]
        [SerializeField] private VideoClip[] dayVideoClip;

        [SerializeField] private ElectricSheepPattern electricSheep;


        private void Start()
        {
            GameManager.Instance.VideoManager.ShowVideo(dayVideoClip[0]);
        }

        public void DayCutScene()
        {
            if(electricSheep != null && electricSheep.isActiveAndEnabled)
                electricSheep.ResetForNewDay();
            GameManager.Instance.VideoManager.ShowVideo(dayVideoClip[TimeManager.CurrentDay - 1]);
            Debug.Log(TimeManager.CurrentDay-1);
        }


    }
}
