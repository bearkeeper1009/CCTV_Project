using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorkFolder.PJH._00.Scripts
{
    public class CameraMove : MonoBehaviour
    {
        [Header("Camera Settings")]
        [field: SerializeField] public int CurrentCameraIndex { get; private set; } = 1;
        [SerializeField] private List<GameObject> backGrounds;
        
        [Header("Electrical Settings")]
        [SerializeField] private ElectricalManager electricalManager;
        [SerializeField] private int useElectrical = 1;

        public event Action OnSwichCamera;


        private Camera _camera;
        private float _cameraX;


        private void Awake()
        {
            _camera = Camera.main;
        }



        public void SwichCamera(int newIndex)
        {
            if (newIndex == CurrentCameraIndex) return;

            OnSwichCamera?.Invoke();
            CurrentCameraIndex = Mathf.Clamp(newIndex, 0, backGrounds.Count - 1);

            Vector3 targetPos = backGrounds[CurrentCameraIndex].transform.position;
            _camera.transform.position = new Vector3(targetPos.x, targetPos.y, _camera.transform.position.z);
            GameManager.Instance.ElectricalManager.UseElectrical(useElectrical);
        }


    
    
    }
}
