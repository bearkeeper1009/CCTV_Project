using System;
using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Video;
using WorkFolder.BK._00_Script;

namespace WorkFolder.PJH._00.Scripts.Monster
{
    public class ElectricSheepPattern : MonoBehaviour, IMonster
    {
        [Header("몬스터 컴포넌트")]
        private BK_MonsterGetRisk _monsterRisk;
        private MonsterGetEnergy _monsterEnergy;
        private BK_MonsterDetecidInCamera _cameraDetector;
        private MonsterMoveV2 monsterMove;

        [SerializeField] private int addDelay, addAmount;
        [SerializeField] private int waitReleaseTime;
        private int _currentElecAmount;
        private int _maxElecAmount = 10;
        private bool _isPattern;
        private bool _isCharging;
        private Coroutine _realeaseRoutine;

        private CancellationTokenSource _source;

        [SerializeField] private GameObject mapGimmickPanel;
        [SerializeField] private GameObject disturbPanel;
        [SerializeField] private VideoClip deadClip;
        
        [Header("사운드")]
        [SerializeField] private AudioClip patternStartSFX;
        [SerializeField] private AudioClip patternEndSFX;

        private void Awake()
        {
            _monsterRisk = GetComponent<BK_MonsterGetRisk>();
            _monsterEnergy = GetComponent<MonsterGetEnergy>();
            _cameraDetector = GetComponent<BK_MonsterDetecidInCamera>();
            monsterMove = GetComponent<MonsterMoveV2>();
        }

        private void OnEnable()
        {
            _source =  new CancellationTokenSource();
            monsterMove.OnDead += KillPlayer;
        }

        private void OnDisable()
        {
            EndPattern();
            
            monsterMove.OnDead -= KillPlayer;
            
            _source?.Cancel();
            _source?.Dispose();
            _source = null;
            _isCharging = false;
        }

        private void Update()
        {
            if (_isPattern || _isCharging || !GameManager.Instance.IsGamePlaying) return;

            if (!_cameraDetector.IsInCameraRange(transform.position)) return;

            _isCharging = true;
            AddElecRoutine().Forget();
        }

        public void MonsterPattern()
        {
            GameManager.Instance.SoundManager.PlaySfx(patternStartSFX);
            mapGimmickPanel.SetActive(false);
            disturbPanel.SetActive(true);
            _realeaseRoutine = StartCoroutine(WaitRelashPattern());
        }

        public void KillPlayer()
        {
            GameManager.Instance.MonsterDeadPlayer.ShowVideo(deadClip);
        }

        private IEnumerator WaitRelashPattern()
        {
            float elapsed = 0f;
            while (elapsed < waitReleaseTime)
            {
                yield return null;
                if (GameManager.Instance.IsGamePlaying)
                    elapsed += Time.deltaTime;
            }

            _realeaseRoutine = null;
            EndPattern();
            GameManager.Instance.SoundManager.PlaySfx(patternEndSFX);
            
        }

        public void ResetForNewDay()
        {
            if (_isCharging)
            {
                _source.Cancel();
                _source.Dispose();
                _source = new CancellationTokenSource();
                _isCharging = false;
            }

            EndPattern();
        }

        private void EndPattern()
        {
            if (_realeaseRoutine != null)
            {
                StopCoroutine(_realeaseRoutine);
                _realeaseRoutine = null;
            }
            
            _currentElecAmount = 0;
            _monsterRisk.SetRisk(0);

            if (!_isPattern) return;

            _isPattern = false;
            disturbPanel.SetActive(false);
            mapGimmickPanel.SetActive(true);
        }

        public async UniTask AddElecRoutine()
        {
            var source = _source;
            var token = source.Token;

            try
            {
                while (!_isPattern && !token.IsCancellationRequested)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(addDelay), cancellationToken: token);

                    if (!_cameraDetector.IsInCameraRange(transform.position)) break;

                    if (!GameManager.Instance.IsGamePlaying)
                        continue;

                    if (_monsterRisk.Risk <= 100)
                    {
                        int amount = Mathf.Min(addAmount, _maxElecAmount - _currentElecAmount);
                        GameManager.Instance.ElectricalManager.AddElectrical(amount);
                        _currentElecAmount += amount;
                    }

                    if (_currentElecAmount >= _maxElecAmount || _monsterRisk.Risk >= 100)
                    {
                        _isPattern = true;
                        MonsterPattern();
                        break;
                    }
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
            }
            finally
            {
                if (ReferenceEquals(_source, source))
                    _isCharging = false;
            }
        }
    }
}
