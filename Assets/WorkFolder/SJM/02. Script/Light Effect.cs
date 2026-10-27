using System;
using UnityEngine;
using DG.Tweening;
public class LightEffect : MonoBehaviour
{
    [SerializeField] private SpriteRenderer redLight;
    private Sequence _sequence;
    private void Start()
    {
        _sequence = DOTween.Sequence();

        _sequence.Append(redLight.DOFade(0.8f, 1));
        _sequence.AppendInterval(0.3f);
        _sequence.Append(redLight.DOFade(0, 1));
        _sequence.AppendInterval(0.3f);
        _sequence.SetLoops(-1, LoopType.Restart);
    }
}
