using UnityEngine;

namespace WorkFolder.PJH._00.Scripts
{
    public class CameraManager : MonoBehaviour
    {
        [SerializeField] private CameraMove _cameraMove;
        [SerializeField] private CameraEffect _cameraEffect;


        public void LeftMove()
        {
            _cameraMove.MoveLeft();
            _cameraEffect.NoiseEffect();
        }
        
        public void RightMove()
        {
            _cameraMove.MoveRight();
            _cameraEffect.NoiseEffect();
        }
        
        
    }
}