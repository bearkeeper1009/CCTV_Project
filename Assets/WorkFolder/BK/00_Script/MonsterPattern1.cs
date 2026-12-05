using UnityEngine;
using UnityEngine.Video;
using WorkFolder.PJH._00.Scripts;

namespace WorkFolder.BK._00_Script
{
   public class MonsterPattern1 : MonoBehaviour,IMonster
   {
      
      
      private BK_MonsterGetRisk _monsterGetRisk;
      private BK_MonsterHendle _monsterHendle;
      private MonsterMoveV2 monsterMove;
      

      public bool pattonOn = false;
      [SerializeField] private GameObject _comingOutWepEffect;
      [SerializeField] private GameObject canvas;
      [SerializeField] private VideoClip deadClip;
      [SerializeField] private AudioSource audioSource;
      [SerializeField] private AudioClip noSignalClip;

      private float timer = 0;


      private void Awake()
      {
         _monsterGetRisk = GetComponent<BK_MonsterGetRisk>();
         _monsterHendle = GetComponent<BK_MonsterHendle>();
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
         /*if (ChackOnPatton())
         {
            _noSignalImg.SetActive(true);
            /*_monsterHendle.monsterData.getEnergy *= 2;
            _monsterHendle.monsterData.getRisk *= 2;#1# // -> 아니 이러면 매 업데이트마다 곱셈이 되서 오버플로우가 난다고!!!!
           /* if (pattonOn == false)
            {
               Instantiate(_comingOutWepEffect, canvas.transform.position, Quaternion.identity,canvas.transform);
               return;
            }#1#
            pattonOn = true;
         }
         else
         {
            _noSignalImg.SetActive(false);
            /*_monsterHendle.monsterData.getEnergy /= 2;
            _monsterHendle.monsterData.getRisk /= 2;#1#

         }*/
         MonsterPattern();
         if(pattonOn&&_monsterGetRisk.Risk>=100)
         {
            timer += Time.deltaTime;
            if (timer >= 10)
            {
               timer = 0;
               pattonOn = false;
            }
         }
      }
      

      public void OffPatton()
      {
         _monsterGetRisk.SetRisk(0);
         audioSource.Stop();
      }

      public void MonsterPattern()
      {
         if (_monsterGetRisk.Risk >= 100&&pattonOn == false)
         {
            Debug.Log("진입");
            //Instantiate(_comingOutWepEffect, canvasPoint.position, Quaternion.identity,canvas.transform);  
            _comingOutWepEffect.SetActive(true);
            audioSource.clip = noSignalClip;
            audioSource.Play();
            pattonOn = true;
         }
      }

      public void KillPlayer()
      {
         GameManager.Instance.MonsterDeadPlayer.ShowVideo(deadClip);
      }
   }
}
