using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;
public class HandDead : MonoBehaviour
{
    [SerializeField] private float goDuration, backDuration, waitDuration;

    private Transform hand;
    private Vector3 orignalScale;

    private Sequence _sequence;

    private void Awake()
    {
        hand = GetComponent<Transform>();
    }

    private void Start()
    {
        orignalScale = hand.localScale;
        StartCoroutine(waitwait());
    }


    private IEnumerator waitwait()
    {
        yield return new WaitForSeconds(3);
        HandDeadPerform();
    }

    private void HandDeadPerform()
    {
        Vector3 hitScale = hand.localScale;
        
        _sequence?.Kill();
        _sequence = DOTween.Sequence();
        
        _sequence.Append(hand.DOScale(hitScale * 0.55f, backDuration)).SetEase(Ease.InOutSine);
        _sequence.AppendInterval(waitDuration);
        _sequence.Append(hand.DOScale(hitScale, goDuration)).SetEase(Ease.InExpo);
        _sequence.AppendCallback(() =>
        {
            //사운드
            HandDeadPerform();
        });
        
        _sequence.AppendInterval(waitDuration);
        



    }
    
}
