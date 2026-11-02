using System;
using UnityEngine;

namespace WorkFolder.BK._00_Script
{
    public class BK_MonsterDetecidInCamera : MonoBehaviour
    {
        private Camera mainCamera;

        private void Awake()
        {
            mainCamera = Camera.main;
        }

        private void Update()
        {
        }

        public bool IsInCameraRange(Vector3 position) //카메라안에 오브젝트가 있는 확인 몬스터는 자기 위치 안에 넣으면 됨
        {
            // 좌측하단 0,0 우측상단 1,1
            Vector3 viewPos = mainCamera.WorldToViewportPoint(position);

            if (viewPos.x < 0 || viewPos.x > 1 || viewPos.y < 0 || viewPos.y > 1)
                return false;

            return true;
        }
    }
}
