using System.Collections.Generic;
using UnityEngine;

namespace WorkFolder.PJH._00.Scripts
{
    public class CameraMove : MonoBehaviour
    {
        [field:SerializeField] public int CurrentCameraIndex { get; private set; } = 1;
        [SerializeField] private List<GameObject> backGrounds;
        
        
        private Camera _camera;
        private float _cameraX;


        private void Awake()
        {
            _camera = Camera.main;
        }

        public void MoveLeft()
        {
            AddIndex(false);
            _cameraX = backGrounds[CurrentCameraIndex].transform.position.x;
            _camera.transform.position = new Vector3(_cameraX, 0, _camera.transform.position.z);
        }

        public void MoveRight()
        {
            AddIndex();
            _cameraX = backGrounds[CurrentCameraIndex].transform.position.x;
            _camera.transform.position = new Vector3(_cameraX, 0, _camera.transform.position.z);
        }

        private void AddIndex(bool isUp = true)
        {
            CurrentCameraIndex += isUp ? 1 : -1;

            if (CurrentCameraIndex >= backGrounds.Count)
            {
                CurrentCameraIndex = 0;
                return;
            }

            if (CurrentCameraIndex <= -1)
            {
                CurrentCameraIndex = backGrounds.Count - 1;
                return;
            }
        }

    }
}
