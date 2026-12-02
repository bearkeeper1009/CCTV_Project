using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WorkFolder.BK._00_Script
{
    public class Monster2_2Pattern : MonoBehaviour,IMonster
    {   
        public Vector3 mousePos;
        private Camera _mainCam;
        private void Start()
        {
            _mainCam = Camera.main;
        }
        private void Update()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                MonsterPattern();
            }
            
        }

        public void MonsterPattern()
        {
            mousePos = _mainCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;
            if (Vector2.Distance(mousePos, gameObject.transform.position) <=1.5f)
            {
                Destroy(gameObject);
            }
        }

        public void KillPlayer()
        {
            throw new NotImplementedException();
        }
    }
}