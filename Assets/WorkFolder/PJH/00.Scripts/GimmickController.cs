using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WorkFolder.PJH.SO;

namespace WorkFolder.PJH._00.Scripts
{
    public class GimmickController : MonoBehaviour
    {
        [Header("기믹 세팅")]
        [SerializeField] private GimmickDataSO[] gimmickDatas;
        [SerializeField] private TextMeshProUGUI camText;
        [SerializeField] private TextMeshProUGUI gimmickText;
        [SerializeField] private Button gimmickButton;
        [SerializeField] private Image mapImage; 
        [SerializeField] private SoundGimmick soundGimmick;
        
        private int currentIndex = 0;


        public void LightGimmick()
        {
            camText.text = gimmickDatas[0].camNumber;
            gimmickText.text = gimmickDatas[0].gimmickDescription;
        }

        public void UseGimmick()
        {
            var selected = gimmickDatas[currentIndex];

            switch (selected.gimmickType)
            {
                case GimmickType.Light:
                    if (selected.targetCameraIndex >= 0)
                    {
                        GameManager.Instance.CameraManager.TurnOnOffLight(selected.targetCameraIndex);
                    }

                    break;
                
                case GimmickType.Noise:
                    soundGimmick.MakeSound();
                    break;
            }
        }

        public void MoveLeft()
        {
            currentIndex--;
            if (currentIndex < 0)
            {
                currentIndex = gimmickDatas.Length - 1;
                camText.text = gimmickDatas[currentIndex].camNumber;
                gimmickText.text = gimmickDatas[currentIndex].gimmickDescription;
                mapImage.sprite = gimmickDatas[currentIndex].mapSprite;
            }
            else
            {
                camText.text = gimmickDatas[currentIndex].camNumber;
                gimmickText.text = gimmickDatas[currentIndex].gimmickDescription;
                mapImage.sprite = gimmickDatas[currentIndex].mapSprite;
            }
        }

        public void MoveRight()
        {
            currentIndex++;
            if (currentIndex >= gimmickDatas.Length)
            {
                currentIndex = 0;
                camText.text = gimmickDatas[currentIndex].camNumber;
                gimmickText.text = gimmickDatas[currentIndex].gimmickDescription;
                mapImage.sprite = gimmickDatas[currentIndex].mapSprite;
            }
            else
            {
                camText.text = gimmickDatas[currentIndex].camNumber;
                gimmickText.text = gimmickDatas[currentIndex].gimmickDescription;
                mapImage.sprite = gimmickDatas[currentIndex].mapSprite;
            }
    }
        
    }
}
