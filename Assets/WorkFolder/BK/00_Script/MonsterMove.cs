using System;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace WorkFolder.BK._00_Script
{
    public class MonsterMove : MonoBehaviour
    {
        
        public Transform[] points;
        private int count = 0;
        private bool going;

       private float _timer = 0;
       [SerializeField] private float timeRemaining = 10f;
       

       private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer > timeRemaining)
            {
                KeepMove();
                _timer = 0;
            }
        }

        public void MonstersMove(Vector3 target)
        {
            transform.position = target;
        }

        public void KeepMove()
        {  
            count = Random.Range(0, points.Length); 
            if (transform.position == points[count].position) 
            {
                /*count = Random.Range(0, points.Length); 
                transform.position = points[count].position; 
                going = false; */
                KeepMove();
            }
            else
            {
                transform.position = points[count].position;
            }
        }

        public void MoveCameraNum(int cameraNum)
        {
            if (cameraNum > points.Length)
            {
                Debug.Log("넘어선 인덱스");
                return;
            }

            transform.position = points[cameraNum].position;
        }

    }
}

