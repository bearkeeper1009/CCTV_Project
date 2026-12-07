using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using WorkFolder.PJH._00.Scripts;

namespace WorkFolder.BK._00_Script

{

   public class MonsterGetEnergy : MonoBehaviour
   {
      private BK_MonsterDetecidInCamera _camera;
      private BK_MonsterHendle _monsterHendle;

      public int Energy { get; private set; }

      public CancellationTokenSource _source;

      private bool _cancellToken = false; //토큰 끝남 알아내기
      private int uniTaskDelayTime = 0; //유니태스크에서 기다리는 시간

      private void Awake()
      {
         _camera = GetComponent<BK_MonsterDetecidInCamera>();
         _monsterHendle = GetComponent<BK_MonsterHendle>();
         _source = new CancellationTokenSource();
         uniTaskDelayTime = _monsterHendle.monsterData.energyDelayTime * 1000; //SO에 있는 값에서 1000곱해서 유니태스크에서 쓸 수 있게 만들기
      }

      private void Start()
      {
         GetEnergy();
      }

      private void Update()
      {
         if (_camera.IsInCameraRange(gameObject.transform.position)) //카메라 안에 들어오다
         {
            if (_cancellToken) //토큰 끝났으면 
            {
               _source = new CancellationTokenSource(); //다시 발급
               GetEnergy(); //다시 메서드로 자원 얻기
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
      }

      public async UniTask GetEnergy() //에너지 획득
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

               AddEnergy(_monsterHendle.monsterData.getEnergy);
               //Debug.Log("유니태스크 진입");
            }
         }
         catch (OperationCanceledException) when (token.IsCancellationRequested)
         {
            _cancellToken = true;
            
            //Debug.Log("끝나다");
         }
      }

      public void AddEnergy(int amount)
      {
         Energy += amount;
         AllEnageCode.Instance.GetAllEnage(amount);
      }

      private void OnDestroy()
      {
         _source?.Cancel();
         _source?.Dispose();
         _source = null;
      }
   }
}
