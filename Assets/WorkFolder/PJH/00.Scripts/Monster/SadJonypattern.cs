using UnityEngine;
using WorkFolder.BK._00_Script;

namespace WorkFolder.PJH._00.Scripts.Monster
{
    public class SadJonypattern : MonoBehaviour, IMonster
    {
        [SerializeField] private float patternTime = 8f;

        private BK_MonsterGetRisk _monsterRisk;
        private MonsterGetEnergy _monsterGetEnergy;
        private BK_MonsterDetecidInCamera _cameraDetector;
        private SpriteRenderer _jony;
        private float _currentTime;

        public bool IsPatternAndHide { get; private set; }

        private void Awake()
        {
            _monsterRisk = GetComponent<BK_MonsterGetRisk>();
            _cameraDetector = GetComponent<BK_MonsterDetecidInCamera>();
            _jony = GetComponent<SpriteRenderer>();
            _monsterGetEnergy = GetComponent<MonsterGetEnergy>();
        }

        private void Update()
        {
            bool isNightVisionOn = GameManager.Instance.CameraManager.IsNightVisionON;

            MonsterPattern();
            ReleasePattern(isNightVisionOn);

            _jony.enabled = !IsPatternAndHide || isNightVisionOn;
        }

        public void MonsterPattern()
        {
            if (IsPatternAndHide || _monsterRisk.Risk < 100)
                return;

            IsPatternAndHide = true;
            _monsterGetEnergy.enabled = false;   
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

            IsPatternAndHide = false;
            _currentTime = 0f;
            _monsterRisk.SetRisk(0);
            _monsterGetEnergy.enabled = true;
        }
    }
}