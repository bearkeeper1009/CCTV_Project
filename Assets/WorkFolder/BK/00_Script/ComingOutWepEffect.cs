using UnityEngine;
using System;
using UnityEngine;
using UnityEngine.Serialization;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;

namespace WorkFolder.BK._00_Script
{
    public class ComingOutWepEffect : MonoBehaviour
    {
        private bool isEnable = false;
        [SerializeField] private float duration = 0.5f;
        /*private void Awake()
        {
            //_dictionary001.SetActive(false);
            transform.DOScale(new Vector3(0,0,0),0.0001f);
        }*/
        [SerializeField] private GameObject canvas;

        private void OnEnable()
        {
            canvas.SetActive(false);
        }

        private void OnDisable()
        {
            canvas.SetActive(true);
        }


        public void  DictionaryOpen()
        {
            if (isEnable == false)
            {
                transform.DOScale(new Vector3(0.63f,0.63f,0.63f), duration);
                isEnable = true;
            }
            else
            {
              DictionaryClose();
            }
        }
        
        public void DictionaryClose()
        {
            transform.DOScale(new Vector3(0,0,0), duration);
            isEnable = false;
        }

    }
}