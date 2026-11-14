using System;
using UnityEngine;

namespace WorkFolder.BK._00_Script
{
   public class BK_NoSignalPatton : MonoBehaviour
   {
      private BK_MonsterGetRisk _monsterGetRisk;
      private BK_MonsterHendle _monsterHendle;
      [SerializeField] private GameObject _noSignalImg;
      private bool pattonOn = false;
      [SerializeField]private GameObject _comingOutWepEffect;
      [SerializeField] private GameObject canvas;
      


      private void Awake()
      {
         _monsterGetRisk = GetComponent<BK_MonsterGetRisk>();
         _monsterHendle = GetComponent<BK_MonsterHendle>();
      }

      private void Start()
      {
         _noSignalImg.SetActive(false);
      }

      private void Update()
      {
         if (ChackOnPatton())
         {
            _noSignalImg.SetActive(true);
            /*_monsterHendle.monsterData.getEnergy *= 2;
            _monsterHendle.monsterData.getRisk *= 2;*/ // -> 아니 이러면 매 업데이트마다 곱셈이 되서 오버플로우가 난다고!!!!
            if (pattonOn == false)
            {
               Instantiate(_comingOutWepEffect, canvas.transform.position, Quaternion.identity);
               return;
            }
            pattonOn = true;
         }
         else
         {
            _noSignalImg.SetActive(false);
            /*_monsterHendle.monsterData.getEnergy /= 2;
            _monsterHendle.monsterData.getRisk /= 2;*/

         }

      }

      private bool ChackOnPatton()
      {
         if (_monsterGetRisk.Risk >= 100)
         {
            return true;
         }
         else
         {
            return false;
         }
      }

      public void OffPatton()
      {
         _monsterGetRisk.SetRisk(0);
      }
   }
}
