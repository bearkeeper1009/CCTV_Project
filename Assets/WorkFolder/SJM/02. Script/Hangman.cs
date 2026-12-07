using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.Video;
using WorkFolder.PJH._00.Scripts;

namespace WorkFolder.BK._00_Script
{
    public class Hangman : MonoBehaviour, IMonster
    {
        [Header("조건 및 할당량 차감 설정")]
        [SerializeField] private int targetRisk = 100;
        [SerializeField] private int minusEnergyAmount;
        [SerializeField] private int minusDuration;

        private BK_MonsterGetRisk _monsterRisk;
        private MonsterGetEnergy _monsterEnergy;
        private MonsterMoveV2 monsterMove;

        private bool isPattern;
        private float PatternDuration = 5f;
        private Coroutine patternRoutine;
        private bool triggerAtCurrentRisk;
        
        private CancellationTokenSource patternCts;

        [SerializeField] private VideoClip deadClip;

        private void Awake()
        {
            _monsterRisk = GetComponent<BK_MonsterGetRisk>();
            _monsterEnergy = GetComponent<MonsterGetEnergy>();
            monsterMove = GetComponent<MonsterMoveV2>();
        }

        private void OnEnable()
        {
            monsterMove.OnDead += KillPlayer;
        }

        private void OnDisable()
        {
            monsterMove.OnDead -= KillPlayer;

            ResetForNewDay();
        }

        private void Update()
        {
            if (_monsterRisk == null || _monsterEnergy == null) return;


            if (_monsterRisk.Risk < targetRisk)
            {
                triggerAtCurrentRisk = false;
                return;
            }

            MonsterPattern();

        }

        

        public void MonsterPattern()
        {
            if (patternRoutine != null || triggerAtCurrentRisk ||
                !GameManager.Instance.IsGamePlaying)
                return;

            
            triggerAtCurrentRisk = true;
            monsterMove.BeginPatternChase();
            _monsterEnergy.enabled = false;
            patternRoutine = StartCoroutine(MinusEnergyRoutine());
        }

        private IEnumerator MinusEnergyRoutine()
        {
            int interval = Mathf.Max(1, minusDuration);
            int nextDrainAt = interval;
            float elapsed = 0f;

            while (elapsed < PatternDuration)
            {
                yield return null;

                if (!GameManager.Instance.IsGamePlaying)
                    continue;

                elapsed += Time.deltaTime;

                while (nextDrainAt <= PatternDuration && elapsed >= nextDrainAt)
                {
                    AllEnageCode.Instance.MinusAllEnergy(minusEnergyAmount);
                    nextDrainAt += interval;
                }
            }

            EndPattern();
        }

        public void KillPlayer()
        {
            GameManager.Instance.MonsterDeadPlayer.ShowVideo(deadClip);
        }

        public void ResetForNewDay()
        {
            if (patternRoutine != null)
            {
                StopCoroutine(patternRoutine);
                EndPattern();
            }

            triggerAtCurrentRisk = false;
        }

        private void EndPattern()
        {
            patternRoutine = null;
            _monsterEnergy.enabled = true;
            _monsterRisk.SetRisk(0);
        }


        private IEnumerator WaitReleasePattern()
        {
            yield return new WaitForSeconds(5);
            isPattern = false;
        }
    }
}