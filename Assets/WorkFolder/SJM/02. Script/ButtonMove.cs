using System;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class ButtonMove : MonoBehaviour
{
   
   [SerializeField]private Transform _startBtn;
   [SerializeField]private Transform _settingBtn;
   [SerializeField]private Transform _exitBtn;
   
   private Sequence _sequence;
   
   private void Start()
   {
     _sequence = DOTween.Sequence();
   
     
      _sequence.Append(_startBtn.DOLocalMoveY(-300, 0.3f));
      _sequence.AppendInterval(0.5f);
      _sequence.Append(_settingBtn.DOLocalMoveX(-825, 0.3f));
      
     
      _sequence.Join(_exitBtn.DOLocalMoveY(-300, 0.3f));
   }
}
