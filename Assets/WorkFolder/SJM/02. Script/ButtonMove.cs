using System;
using UnityEngine;
using DG.Tweening;
public class ButtonMove : MonoBehaviour
{
   [SerializeField]private Transform _startBtn;
   [SerializeField]private Transform _settingBtn;
   [SerializeField]private Transform _exitBtn;
   private Sequence _sequence;

   private void Start()
   {
      _sequence.Append(_settingBtn.DOLocalMoveY(-300, 0.3f));
      _sequence.Join(_startBtn.DOLocalMoveY(-300, 0.3f));
      _sequence.Join(_exitBtn.DOLocalMoveY(-300, 0.3f));
   }
}
