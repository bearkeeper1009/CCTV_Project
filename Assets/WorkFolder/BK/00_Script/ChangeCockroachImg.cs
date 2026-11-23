using System;
using UnityEngine;
using UnityEngine.UI;

public class ChangeCockroachImg : MonoBehaviour
{
   [SerializeField]private Sprite cockroachImg;
   [SerializeField]private Sprite beforCockroachImg;
   [SerializeField] private bool changeImg = false;
   [SerializeField]private Toggle changeImgToggle;
   private SpriteRenderer _spriteRenderer;

   private void Awake()
   {
      _spriteRenderer = GetComponent<SpriteRenderer>();
   }

   private void Update()
   {
      if (changeImg)
      {
         _spriteRenderer.sprite = cockroachImg;
      }

      if (changeImgToggle.isOn)
      {
         _spriteRenderer.sprite = cockroachImg;
      }
      else
      {
         _spriteRenderer.sprite = beforCockroachImg;
      }
   }
}
