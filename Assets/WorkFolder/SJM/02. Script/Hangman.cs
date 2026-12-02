using System;
using System.Threading;
using Cysharp.Threading.Tasks;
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
        }

        private void Update()
        {
            if (_monsterRisk == null || _monsterEnergy == null) return;

            int currentRisk = _monsterRisk.Risk;

            if (currentRisk >= targetRisk)
            {
                MonsterPattern();
            }

        }

   

        private async UniTask MinusEnergyRoutine(CancellationToken token)
        {
            if (!isPattern)
            {
                EndPattern();
            }
            
            using var linkesCts = CancellationTokenSource.CreateLinkedTokenSource(token,
                this.GetCancellationTokenOnDestroy());
            
            var linkedToken = linkesCts.Token;

            while (!linkedToken.IsCancellationRequested)
            {
                await UniTask.Delay(
                    TimeSpan.FromSeconds(minusDuration),
                    cancellationToken: linkedToken);
                
                MinusEnergy();

                
                    

            }
        }

        public void MonsterPattern()
        {
            if (isPattern) return;
            
            isPattern = true;
            patternCts =  new CancellationTokenSource();
            _monsterEnergy.enabled = false;
            MinusEnergyRoutine(patternCts.Token).Forget();
        }

        public void KillPlayer()
        {
            GameManager.Instance.MonsterDeadPlayer.ShowVideo(deadClip);
        }

        private void EndPattern()
        {
            if (patternCts != null)
            {
                _monsterEnergy.enabled = true;
                patternCts.Cancel();
                patternCts.Dispose();
                patternCts = null;
                
            }
        }

        private void MinusEnergy()
        {
            AllEnageCode.Instance.MinusAllEnergy(minusEnergyAmount);
        }
    }
}