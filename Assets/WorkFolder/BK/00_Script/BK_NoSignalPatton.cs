using System;
using UnityEngine;

public class BK_NoSignalPatton : MonoBehaviour
{
   private BK_MonsterGetRisk _monsterGetRisk;
   private BK_MonsterHendle _monsterHendle;
   [SerializeField] private GameObject _noSignalImg;
   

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
      if (_monsterGetRisk.Risk >= 100)
      {
         _noSignalImg.SetActive(true);
      }
   }
}
