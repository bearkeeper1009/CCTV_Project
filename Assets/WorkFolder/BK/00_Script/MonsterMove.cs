using System;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace WorkFolder.BK._00_Script
{
    public class MonsterMove : MonoBehaviour
    {
        private BK_MonsterDetecidInCamera _camera;
        public Transform[] points;
        private int count = 0;
        private bool going;


        private void Awake()
        {
            _camera = GetComponent<BK_MonsterDetecidInCamera>();
        }

        private void Update()
        {
           KeepMove();
        }

        public void MonstersMove(Vector3 target)
        {
            transform.position = target;
        }

        public void KeepMove()
        {  
            if (_camera.IsInCameraRange(transform.position) ==  false)
            {
                if (going == false)
                {
                    count = Random.Range(0, points.Length);
                    going = true;
                    if (transform.position == points[count].position)
                    {
                        count = Random.Range(0, points.Length);
                        going = false;
                    }
                }
                //transform.DOMove(points[count].position, 2f);
                else
                {
                    transform.position = points[count].position;
                }
            }
            else
            {
                going = false;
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

