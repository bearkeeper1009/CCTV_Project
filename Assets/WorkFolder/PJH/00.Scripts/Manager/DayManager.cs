using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Video;

namespace WorkFolder.PJH._00.Scripts
{
    public class DayManager : MonoBehaviour
    {
        [Header("Fade Settings")]
        [SerializeField] private CanvasGroup fadePanel;
        [SerializeField] private float fadeDuration;
        
        [Header("일차 영상")]
        [SerializeField] private VideoClip[] dayVideoClip;


        private void Start()
        {
            GameManager.Instance.VideoManager.ShowVideo(dayVideoClip[0]);
        }

        public void DayCutScene()
        {
            GameManager.Instance.VideoManager.ShowVideo(dayVideoClip[TimeManager.CurrentDay - 1]);
            Debug.Log(TimeManager.CurrentDay-1);
        }


    }
}
