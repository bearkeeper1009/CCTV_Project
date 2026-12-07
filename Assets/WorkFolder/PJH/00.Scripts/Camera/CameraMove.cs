using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace WorkFolder.PJH._00.Scripts.Camera
{
    public class CameraMove : MonoBehaviour
    {
        [Header("Camera Settings")]
        [field: SerializeField] public int CurrentCameraIndex { get; private set; } = 1;
        [SerializeField] private List<GameObject> backGrounds;
        
        [Header("Electrical Settings")]
        [SerializeField] private int useElectrical = 1;
        

        [Header("Cams List")]
        [SerializeField] private Image[] cams;
        [SerializeField] private Sprite baseSprite;
        [SerializeField] private Sprite activeSprite;        
        
        public event Action OnSwichCamera;
        public Func<int, int> CameraTargetOverride { get; set; }
        public int CameraCount => backGrounds.Count;


        private UnityEngine.Camera _camera;
        private float _cameraX;


        private void Awake()
        {
            _camera = UnityEngine.Camera.main;
        }
        
        private void Start()
        {
            ChangeCamColor();
        }



        public void SwichCamera(int newIndex)
        {
            if (!GameManager.Instance.IsGamePlaying)
                return;
            
            if (!GameManager.Instance.ElectricalManager.CanUseElectrical()) return;

            int requestedIndex = Mathf.Clamp(newIndex, 0, CameraCount - 1);
            int targetIndex = CameraTargetOverride?.Invoke(requestedIndex) ?? requestedIndex;
            if (targetIndex == CurrentCameraIndex) return;

            CurrentCameraIndex = targetIndex;
            OnSwichCamera?.Invoke();

            Vector3 targetPos = backGrounds[CurrentCameraIndex].transform.position;
            _camera.transform.position = new Vector3(targetPos.x, targetPos.y, _camera.transform.position.z);
            ChangeCamColor();
            GameManager.Instance.ElectricalManager.UseElectrical(useElectrical);
        }


        private void ChangeCamColor()
        {
            for (int i = 0; i < cams.Length; i++)
            {
                if (i == CurrentCameraIndex)
                {
                    cams[i].sprite = activeSprite;
                }
                else
                {
                    cams[i].sprite = baseSprite;
                }
            }
        }
    }
}
