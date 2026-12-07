using UnityEngine;
using UnityEngine.Video;
using WorkFolder.PJH._00.Scripts;
using WorkFolder.PJH._00.Scripts.Camera;
using Random = UnityEngine.Random;

namespace WorkFolder.BK._00_Script
{
    public class Monster3Pattern : MonoBehaviour, IMonster
    {
        private const float PatternDuration = 12f;

        [SerializeField] private CameraMove _cameraMove;
        [SerializeField] private VideoClip clip;

        private BK_MonsterGetRisk _risk;
        private MonsterMoveV2 _monsterMove;
        private bool isPatternActive;

        public float timer;

        private void Awake()
        {
            _risk = GetComponent<BK_MonsterGetRisk>();
            _monsterMove = GetComponent<MonsterMoveV2>();
        }

        private void OnEnable()
        {
            _monsterMove.OnDead += KillPlayer;
        }

        private void Update()
        {
            if (!GameManager.Instance.IsGamePlaying)
                return;

            if (_risk.Risk >= 100)
            {
                MonsterPattern();
                _risk.SetRisk(0);
            }

            if (!isPatternActive)
                return;

            timer += Time.deltaTime;
            if (timer >= PatternDuration)
            {
                ResetForNewDay();
            }
        }

        private void OnDisable()
        {
            _monsterMove.OnDead -= KillPlayer;
            ResetForNewDay();
        }

        public void MonsterPattern()
        {
            if (isPatternActive || !isActiveAndEnabled || _cameraMove == null)
                return;

            isPatternActive = true;
            timer = 0f;
            _monsterMove.BeginPatternChase();

            _cameraMove.CameraTargetOverride = ChooseRandomCamera;
        }

        public void ResetForNewDay()
        {
            if (!isPatternActive)
                return;

            if (_cameraMove != null && _cameraMove.CameraTargetOverride == (System.Func<int, int>)ChooseRandomCamera)
                _cameraMove.CameraTargetOverride = null;

            isPatternActive = false;
            timer = 0f;
            _risk.SetRisk(0);
        }

        public void KillPlayer()
        {
            GameManager.Instance.MonsterDeadPlayer.ShowVideo(clip);
        }

        private int ChooseRandomCamera(int requestedIndex)
        {
            int currentIndex = _cameraMove.CurrentCameraIndex;
            int count = _cameraMove.CameraCount;
            if (count <= 2)
                return requestedIndex;

            int firstExcluded = Mathf.Min(currentIndex, requestedIndex);
            int lastExcluded = Mathf.Max(currentIndex, requestedIndex);
            int rejectedCount = firstExcluded == lastExcluded ? 1 : 2;
            int randomIndex = Random.Range(0, count - rejectedCount);
            if (randomIndex >= firstExcluded)
                randomIndex++;
            if (rejectedCount == 2 && randomIndex >= lastExcluded)
                randomIndex++;

            return randomIndex;
        }
    }
}
