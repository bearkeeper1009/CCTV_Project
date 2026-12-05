using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WorkFolder.PJH.SO;

namespace WorkFolder.PJH._00.Scripts.Gimmick
{
    public class GimmickController : MonoBehaviour
    {
        [Header("기믹 세팅")]
        [SerializeField] private GimmickDataSO[] gimmickDatas;
        [SerializeField] private TextMeshProUGUI camText;
        [SerializeField] private TextMeshProUGUI gimmickText;
        [SerializeField] private Button gimmickButton;
        [SerializeField] private Image mapImage; 
        
        [Header("기믹 컴포넌트")]
        [SerializeField] private SoundGimmick soundGimmick;
        [SerializeField] private LightGimmick lightGimmick;
        
        private int currentIndex = 0;

        private void OnEnable()
        {
            if (lightGimmick != null)
                lightGimmick.OnLightChanged += RefreshSelectedGimmick;

            RefreshSelectedGimmick();
        }

        private void OnDisable()
        {
            if (lightGimmick != null)
                lightGimmick.OnLightChanged -= RefreshSelectedGimmick;
        }



        public void UseGimmick()
        {
            var selected = gimmickDatas[currentIndex];

            switch (selected.gimmickType)
            {
                case GimmickType.Light:
                    if (lightGimmick != null && selected.targetCameraIndex >= 0)
                    {
                        lightGimmick.TurnOnOffLight(selected.targetCameraIndex);
                    }
                    break;
                
                case GimmickType.Noise:
                    if(soundGimmick != null)
                        soundGimmick.MakeSound(selected.targetCameraIndex);
                    break;
            }
        }

        public void MoveLeft()
        {
            currentIndex--;
            if (currentIndex < 0)
                currentIndex = gimmickDatas.Length - 1;

            RefreshSelectedGimmick();
        }

        public void MoveRight()
        {
            currentIndex++;
            if (currentIndex >= gimmickDatas.Length)
                currentIndex = 0;

            RefreshSelectedGimmick();
        }

        private void RefreshSelectedGimmick()
        {
            var selected = gimmickDatas[currentIndex];
            camText.text = selected.camNumber;
            mapImage.sprite = selected.mapSprite;

            if (selected.gimmickType == GimmickType.Light
                && lightGimmick != null && selected.targetCameraIndex >= 0)
            {
                string state = lightGimmick.IsLightOn(selected.targetCameraIndex) ? "ON" : "OFF";
                gimmickText.text = $"{selected.camNumber} 조명 {state}";
                return;
            }

            gimmickText.text = selected.gimmickDescription;
        }
    }
}
