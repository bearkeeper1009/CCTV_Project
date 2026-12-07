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
        [SerializeField] private TextMeshProUGUI useAmountText;
        [SerializeField] private Button gimmickButton;
        [SerializeField] private Image mapImage; 
        
        [Header("기믹 컴포넌트")]
        [SerializeField] private SoundGimmick soundGimmick;
        [SerializeField] private LightGimmick lightGimmick;
        [SerializeField] private SensorGimmick sensorGimmick;

        [SerializeField] private GameObject noiseCooldownBar;
        [SerializeField] private Image noiseCooldownFill;
        
        private int currentIndex = 0;
        
     
        
        
        

        private void OnEnable()
        {
            if (lightGimmick != null)
                lightGimmick.OnLightChanged += RefreshSelectedGimmick;

            if (sensorGimmick != null)
                sensorGimmick.OnSensorChanged += RefreshSelectedGimmick;

            RefreshSelectedGimmick();
        }

        private void OnDisable()
        {
            if (lightGimmick != null)
                lightGimmick.OnLightChanged -= RefreshSelectedGimmick;

            if (sensorGimmick != null)
                sensorGimmick.OnSensorChanged -= RefreshSelectedGimmick;
        }
        
        private void Update()
        {
            RefreshNoiseCoolDown();
        }

  

        private void RefreshNoiseCoolDown()
        {
            bool showNoise = gimmickDatas[currentIndex].gimmickType == GimmickType.Noise
                             && soundGimmick != null;
            
            if(noiseCooldownBar.activeSelf != showNoise)
                noiseCooldownBar.SetActive(showNoise);

            gimmickButton.interactable = !showNoise || !soundGimmick.IsCoolingDown;

            if (showNoise)
            {
                noiseCooldownFill.fillAmount = soundGimmick.CooldownProgress;
            }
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

                    RefreshNoiseCoolDown();
                    break;
                
                case GimmickType.Sensor:
                    sensorGimmick?.ToggleSensor();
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
                gimmickText.text = $"조명 {state}";
                useAmountText.text = $"초당 전력 {lightGimmick.LightUseAmount}% 사용";
                return;
            }
            
            if (selected.gimmickType == GimmickType.Noise)
            {
                useAmountText.text = $"전력 {soundGimmick.UseAmount}% 사용";
            }


            if (selected.gimmickType == GimmickType.Sensor && sensorGimmick != null)
            {
                gimmickText.text = sensorGimmick.IsSensorOn ? "센서등 ON" : "센서등 OFF";
                useAmountText.text = $"{sensorGimmick.UseDuration}초마다 전력 {sensorGimmick.UseAmount}% 사용";
                return;
            }
            
            gimmickText.text = selected.gimmickDescription;
        }
    }
}
