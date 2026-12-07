using UnityEngine;
using UnityEngine.Video;
using WorkFolder.PJH._00.Scripts.Gimmick;
using WorkFolder.PJH._00.Scripts.Monster;

namespace WorkFolder.PJH._00.Scripts.Manager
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

        [SerializeField] private GameObject introNotePanel;
        [SerializeField] private GameObject invisiblePanel;
        private bool showIntroNoteAfterVideo;
        private bool awaitingFirstShift;
        
        [Header("꺼져야 하는것들")]
        [SerializeField] private LightGimmick lightGimmick;
        [SerializeField] private SensorGimmick sensorGimmick;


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

            if (rosterRestored && !checkPoint.pendingDayVideo)
            {
                BiginDay();
                return;
            }
            showIntroNoteAfterVideo = checkPoint == null;
            game.VideoManager.ShowVideo(dayVideoClip[TimeManager.CurrentDay - 1]);
            
        }
        
        public void TurnOffPoweredDevices()
        {
            GameManager.Instance.CameraManager.TurnOffNightVision();
            lightGimmick?.TurnOffAllLights();
            sensorGimmick?.TurnOffSensor();
        }

        public void BiginDay()
        {
            var game = GameManager.Instance;
            var spawner = game.MonsterSpawnManager;
            int day = TimeManager.CurrentDay;

            game.TimeManager.ResetUI();
            spawner.ApplyDay(day);
            
            SaveCheckpoint(spawner.ActiveMonsterCount, pendingDayVideo: false);
            game.ResumeGame();
        }

        public void AdvanceDay()
        {
            var game = GameManager.Instance;
            game.StopGame();
            game.TimeManager.HandleAddDay();
            eachDayEnergy.NextDay();

            int nextCount = game.MonsterSpawnManager.GetMonsterCountForDay(TimeManager.CurrentDay);
            SaveCheckpoint(nextCount, pendingDayVideo: true);

            DayCutScene();
            game.ElectricalManager.RefreshElectrical();
        }

        private void SaveCheckpoint(int activeMonsterCount, bool pendingDayVideo)
        {
            var spawner = GameManager.Instance.MonsterSpawnManager;
            DaySaveController.SaveCheckPoint(new DayCheckpoint
            {
                day = TimeManager.CurrentDay,
                targetQuota = eachDayEnergy.ToDayEnergy,
                monsterIds = spawner.GetMonsterOrderIds(),
                activeMonsterCount = activeMonsterCount,
                pendingDayVideo = pendingDayVideo
            });
        }

        public void DayCutScene()
        {
            if(electricSheep != null && electricSheep.isActiveAndEnabled)
                electricSheep.ResetForNewDay();
            GameManager.Instance.VideoManager.ShowVideo(dayVideoClip[TimeManager.CurrentDay - 1]);
            Debug.Log(TimeManager.CurrentDay-1);
        }

        public void OnDayVideoFinished()
        {
            bool openIntroNote = showIntroNoteAfterVideo;
            showIntroNoteAfterVideo = false;

            if (openIntroNote && introNotePanel != null)
            {
                awaitingFirstShift = true;
                introNotePanel.SetActive(true);
                invisiblePanel.SetActive(true);
                return;
            }

            BiginDay();
        }
        
        public void StartFirstShift()
        {
            if (introNotePanel == null || !introNotePanel.activeSelf)
                return;

            introNotePanel.SetActive(false);
            if (!awaitingFirstShift)
                return;

            awaitingFirstShift = false;
            invisiblePanel.SetActive(false);
            BiginDay();
        }


    }
}
