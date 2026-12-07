using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using WorkFolder.PJH._00.Scripts;

namespace WorkFolder.BK._00_Script
{
    public class BK_MonsterGetRisk : MonoBehaviour //보면알겠지만 그냥 에너지 얻는 코드 쌀먹함 이제 재활용성...? 이라고 하지 다들 음 근데 이거 의존성 겁나 쩌는데!
    {
        private BK_MonsterDetecidInCamera _camera;
        private BK_MonsterHendle _monsterHendle;

        public int Risk { get; private set; }

        public CancellationTokenSource _source;

        private bool _cancellToken = false; //토큰 끝남 알아내기
        private int uniTaskDelayTime = 0; //유니태스크에서 기다리는 시간

        public Action OnPattern;
        public event Action<int> RiskChanged;
        [SerializeField] private int _danger = 100;

        private void Awake()
        {
            _camera = GetComponent<BK_MonsterDetecidInCamera>();
            _monsterHendle = GetComponent<BK_MonsterHendle>();
            _source = new CancellationTokenSource();
            uniTaskDelayTime = _monsterHendle.monsterData.riskDelayTime * 1000; //SO에 있는 값에서 1000곱해서 유니태스크에서 쓸 수 있게 만들기
        }

        private void Start()
        {
            GetRisk();
        }

        private void Update()
        {
            if (_camera.IsInCameraRange(gameObject.transform.position)) //카메라 안에 들어오다
            {
                if (_cancellToken) //토큰 끝났으면 
                {
                    _source = new CancellationTokenSource(); //다시 발급
                    GetRisk(); //다시 메서드로 자원 얻기
                    _cancellToken = false; //다시 안끝남 상태로 만들기
                }
            }
            else
            {
                if (_cancellToken == true) return;
                _source?.Cancel();
                _source?.Dispose();
                _source = null;
            }

            if (Risk >= _danger)
            {
                if(OnPattern == null) return;
                OnPattern.Invoke();
            }
        }

        public async UniTask GetRisk() //에너지 획득
        {
            var token = _source.Token;
            
            try
            {
                while (!token.IsCancellationRequested)
                {
                    await UniTask.Delay(uniTaskDelayTime, delayTiming: PlayerLoopTiming.LastUpdate, cancellationToken: token);
                    if (!isActiveAndEnabled || !GameManager.Instance.IsGamePlaying ||
                        !_camera.IsInCameraRange(transform.position))
                        continue;

                    SetRisk(Risk + _monsterHendle.monsterData.getRisk);//에너지에 더해주기
                    //Debug.Log("얻은 리스크:" + Risk);
                }
                //Debug.Log("유니태스크 진입");
                
            }
            catch (OperationCanceledException e) when(token.IsCancellationRequested)
            {
                _cancellToken = true;
                //Debug.Log("끝나다");
            }
        }

        private void OnDestroy()
        {
            _source?.Cancel();
            _source?.Dispose();
            _source = null;
        }
        public void SetRisk(int risk)
        {
            Risk = risk;
            RiskChanged?.Invoke(risk);
        }
    }
}
