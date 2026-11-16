using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.UI;

namespace WorkFolder.PJH._00.Scripts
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


        private Camera _camera;
        private float _cameraX;


        private void Awake()
        {
            _camera = Camera.main;
        }
        
        private void Start()
        {
            ChangeCamColor();
        }



        public void SwichCamera(int newIndex)
        {
            if (newIndex == CurrentCameraIndex) return;

            OnSwichCamera?.Invoke();
            CurrentCameraIndex = Mathf.Clamp(newIndex, 0, backGrounds.Count - 1);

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
                    Debug.Log(i);
                }
                else
                {
                    cams[i].sprite = baseSprite;
                }
            }
        }


    
    
    }
}
