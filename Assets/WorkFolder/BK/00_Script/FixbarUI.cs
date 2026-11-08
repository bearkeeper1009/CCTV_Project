using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using WorkFolder.PJH._00.Scripts;

namespace WorkFolder.BK._00_Script
{
    public class FixbarUI : MonoBehaviour
    {
        [SerializeField]private GameObject[] _gauge;
        [SerializeField]private GameObject _noise;
        [SerializeField] private int _timer = 2000;
        public CancellationTokenSource _source;
        private bool _cancellToken = false; //토큰 끝남 알아내기
        private int _count = 0;

        private bool _onFix = false;
        
        [SerializeField]private BK_NoSignalPatton _bkNoSignalPatton;

        private void Awake()
        {
            _source = new CancellationTokenSource();
        }

        private void Start()
        {
            foreach (var obj in _gauge)
            {
                obj.SetActive(false);
            }
        }
        private void Update()
        {
            if (_count >= _gauge.Length)
            {
                _source?.Cancel();
                _source?.Dispose();
                _source = null;
                Debug.Log("토큰 사라짐");
                _count = 0;
                return;
            }

            if (_onFix == true)
            {
                transform.parent.transform.transform.DOScale(new Vector3(0,0,0),0.0001f);
                _bkNoSignalPatton.OffPatton();
                _onFix = false;
            }
        }


        public void SetGauge()
        {
            if (_cancellToken == false)
            {
                OnGauge();
            }
            else if (_cancellToken == true)
            {
                _source = new CancellationTokenSource(); 
                OnGauge();
                _cancellToken = false;
            }
        }
        public async UniTask OnGauge() //에너지 획득
        {
            try
            {
                await UniTask.Delay(_timer, cancellationToken: _source.Token); //여기선 1000이게 기다리는 초 1000 -> 1초
                _gauge[_count].SetActive(true);
                _count++;
                await OnGauge(); //재귀로 다시 없게 만들기
            }
            catch (OperationCanceledException e)
            {
                _onFix = true;
                _cancellToken = true;
                Debug.Log("노이즈효과토큰이사라짐");
            }
        }
    }

}
