using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Warning : MonoBehaviour
{
    
   
    private Sequence _sequence;
    [SerializeField] private TextMeshProUGUI _warningText;
    [SerializeField] private Image _warningImage;
    private void Start()
    {
        _sequence = DOTween.Sequence();
        _sequence.Append(_warningText.DOFade(1, 1));
        _sequence.Join(_warningImage.DOFade(1, 1));
        _sequence.AppendInterval(2.5f);
        _sequence.Append(_warningText.DOFade(0, 1));
        _sequence.Join(_warningImage.DOFade(0, 1));
        _sequence.AppendCallback(() => { SceneManager.LoadScene("StartMenu"); });


    }
}
