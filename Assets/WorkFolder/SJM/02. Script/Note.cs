using UnityEngine;
using DG.Tweening;
public class Note : MonoBehaviour
{ 
    private Sequence _sqn;
    private bool isEnable = false;
    [SerializeField] private float duration = 0.2f;
    private void Awake()
    {
        transform.DOScale(new Vector3(0f, 0f, 0f), 0.00001f);  
    }

    public void NoteOpen()
    {
        _sqn = DOTween.Sequence();
        if (isEnable == false)
        {  
            transform.DOScale(new Vector3(0.63f, 0.63f, 0.63f), duration);  
            isEnable = true;
        }
        else
        {
            transform.DOScale(new Vector3(0, 0, 0), duration);  
            isEnable = false;
        }
    }

    public void NoteClose()
    {
        transform.DOScale(new Vector3(0, 0, 0), duration);
        isEnable = false;
    }
}
