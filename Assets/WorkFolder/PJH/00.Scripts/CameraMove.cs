using System.Collections.Generic;
using UnityEngine;

namespace WorkFolder.PJH._00.Scripts
{
    public class CameraMove : MonoBehaviour
    {
        private Camera _camera;
        [SerializeField] private List<GameObject> backGrounds = new();
        [field: SerializeField] public int CurrentCameraIndex { get; private set; } = 1;

        private float cameraX;


        private void Awake()
        {
            _camera = Camera.main;
        }

        public void MoveLeft()
        {
            MinusCurrentIndex();
            _camera.transform.position = backGrounds[CurrentCameraIndex].transform.position;
            cameraX = backGrounds[CurrentCameraIndex].transform.position.x;
            _camera.transform.position = new Vector3(cameraX, 0, -10);
        }

        public void MoveRight()
        {
            AddCurrentIndex();
            _camera.transform.position = backGrounds[CurrentCameraIndex].transform.position;
            cameraX = backGrounds[CurrentCameraIndex].transform.position.x;
            _camera.transform.position = new Vector3(cameraX, 0, -10);
        }

        private void AddCurrentIndex()
        {
            if (CurrentCameraIndex == backGrounds.Count - 1)
            {
                CurrentCameraIndex = 0;
                return;
            }
        
            CurrentCameraIndex++;
        }

        private void MinusCurrentIndex()
        {
            if (CurrentCameraIndex == 0)
            {
                CurrentCameraIndex = backGrounds.Count - 1;
                return;
            }
        
            CurrentCameraIndex--;
        }

    }
}
