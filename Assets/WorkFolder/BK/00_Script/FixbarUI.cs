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
        [SerializeField] private int _timer = 2000;
        [SerializeField] private GameObject _btn;
        public CancellationTokenSource _source;
        private bool _cancellToken = false; //토큰 끝남 알아내기
        private int _count = 0;

        private bool _onFix = false;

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
            if (_count >= _gauge.Length) //게이지 다 채워짐
            {
                _source?.Cancel();
                _source?.Dispose();
                _source = null;
                Debug.Log("토큰 사라짐");
                _count = 0;
                gameObject.transform.parent.parent.gameObject.SetActive(false);
                foreach (var v in _gauge)
                {
                    v.SetActive(false);
                }
                _btn.SetActive(true);
                return;
            }

        }

        public void SetGauge()
        {
            _btn.SetActive(false);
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
        public async UniTask OnGauge()
        {
            try
            {
                await UniTask.Delay(_timer, cancellationToken: _source.Token);
                _gauge[_count].SetActive(true);
                _count++;
                await OnGauge();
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
