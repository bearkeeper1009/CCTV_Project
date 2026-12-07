using UnityEngine;
using UnityEngine.Video;
using WorkFolder.BK._00_Script;

namespace WorkFolder.PJH._00.Scripts.Monster
{
    public class SadJonypattern : MonoBehaviour, IMonster
    {
        [SerializeField] private float patternTime = 8f;
        [SerializeField] private GameObject jonyVisual;
        [SerializeField] private VideoClip deadClip; 
        private Renderer[] _jonyRenderers;

        private BK_MonsterGetRisk _monsterRisk;
        private MonsterGetEnergy _monsterGetEnergy;
        private BK_MonsterDetecidInCamera _cameraDetector;
        private MonsterMoveV2 monsterMoveV2;
        private float _currentTime;

        public bool IsPatternAndHide { get; private set; }

        private void Awake()
        {
            _monsterRisk = GetComponent<BK_MonsterGetRisk>();
            _cameraDetector = GetComponent<BK_MonsterDetecidInCamera>();
            _jonyRenderers = jonyVisual.GetComponentsInChildren<Renderer>(true);
            _monsterGetEnergy = GetComponent<MonsterGetEnergy>();
            monsterMoveV2 = GetComponent<MonsterMoveV2>();
        }

        private void OnEnable()
        {
            monsterMoveV2.OnDead += KillPlayer;
            monsterMoveV2.CanBeWatched = CanBeSeen;
        }

        private void OnDisable()
        {
            monsterMoveV2.OnDead -= KillPlayer;
            monsterMoveV2.CanBeWatched = null;
        }

        private void Update()
        {
            bool isNightVisionOn = GameManager.Instance.CameraManager.IsNightVisionON;

            if (GameManager.Instance.IsGamePlaying)
            {
                MonsterPattern();
                ReleasePattern(isNightVisionOn);
            }

            bool isVisible = CanBeSeen();

            foreach (Renderer part in _jonyRenderers)
            {
                part.enabled = isVisible;
            }
        }

        public void MonsterPattern()
        {
            if (IsPatternAndHide || _monsterRisk.Risk < 100)
                return;

            IsPatternAndHide = true;
            _monsterGetEnergy.enabled = false;   
        }

        public void KillPlayer()
        {
            GameManager.Instance.MonsterDeadPlayer.ShowVideo(deadClip);
        }

        private bool CanBeSeen()
        {
            return !IsPatternAndHide
                   || GameManager.Instance.CameraManager.IsNightVisionON;
        }

        private void ReleasePattern(bool isNightVisionOn)
        {
            bool isObserving = IsPatternAndHide
                               && isNightVisionOn
                               && _cameraDetector.IsInCameraRange(transform.position);

            if (!isObserving)
            {
                _currentTime = 0f;
                return;
            }

            _currentTime += Time.deltaTime;

            if (_currentTime < patternTime)
                return;

            ResetForNewDay();
        }

        public void ResetForNewDay()
        {
            IsPatternAndHide = false;
            _currentTime = 0f;
            _monsterRisk.SetRisk(0);
            _monsterGetEnergy.enabled = true;
        }


    }
}