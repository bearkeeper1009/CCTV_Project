using System;
using UnityEngine;
using UnityEngine.Serialization;
using DG.Tweening;
public class DictionaryBtn : MonoBehaviour
{
    [SerializeField] private GameObject _dictionary001;
    private bool isEnable = false;
    [SerializeField] private float duration;
    private void Awake()
    {
        transform.DOScale(new Vector3(0,0,0), 0.001f);
    }

    public void  DictionaryOpen_001()
    {
        if (isEnable == false)
        {
            transform.DOScale(new Vector3(0.63f,0.63f,0.63f), duration);
            isEnable = true;
        }
        else
        {
            transform.DOScale(new Vector3(0,0,0), duration);
            isEnable = false;
        }


    }
    
    
    public void DictionaryClose_001()
    {
        transform.DOScale(new Vector3(0,0,0), duration);
        isEnable = false;
    }
   
}
