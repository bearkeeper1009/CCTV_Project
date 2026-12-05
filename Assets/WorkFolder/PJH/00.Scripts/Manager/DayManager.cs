using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Video;
using WorkFolder.BK._00_Script;
using WorkFolder.PJH._00.Scripts.Monster;

namespace WorkFolder.PJH._00.Scripts
{
    public class DayManager : MonoBehaviour
    {
        [SerializeField] private EachDayEnergy eachDayEnergy;
        
        [Header("Fade Settings")]
        [SerializeField] private CanvasGroup fadePanel;
        [SerializeField] private float fadeDuration;
        
        [Header("일차 영상")]
        [SerializeField] private VideoClip[] dayVideoClip;

        [SerializeField] private ElectricSheepPattern electricSheep;


        private void Start()
        {
            var game = GameManager.Instance;
            var checkPoint = DaySaveController.LoadCheckPoint();

            bool rosterRestored = false;

            if (checkPoint != null)
            {
                TimeManager.CurrentDay = checkPoint.day;
                
                if(checkPoint.targetQuota > 0)
                    eachDayEnergy.SetTargetQuota(checkPoint.targetQuota);
                else
                    eachDayEnergy.NextDay();
                
                rosterRestored = game.MonsterSpawnManager.RestoreRoster(
                    checkPoint.monsterIds, checkPoint.activeMonsterCount);
            }
            game.TimeManager.ResetCurrentTime();
            game.TimeManager.ResetUI();

            if (rosterRestored)
            {
                BiginDay();
                return;
            }
            
            game.VideoManager.ShowVideo(dayVideoClip[TimeManager.CurrentDay - 1]);
            
        }

        public void BiginDay()
        {
            var game = GameManager.Instance;
            var spawner = game.MonsterSpawnManager;
            int day = TimeManager.CurrentDay;

            game.TimeManager.ResetUI();
            spawner.ApplyDay(day);
            
            DaySaveController.SaveCheckPoint(new DayCheckpoint
            {
                day = day,
                targetQuota = AllEnageCode.Instance.TodayEnergy,
                monsterIds = spawner.GetMonsterOrderIds(),
                activeMonsterCount = spawner.ActiveMonsterCount
            });
            game.ResumeGame();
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
