using UnityEngine;
using UnityEngine.UI;

namespace WorkFolder.PJH._00.Scripts
{
    public class ChangePanel : MonoBehaviour
    {
        [Header("Map 정보")]
        [SerializeField] private Button mapButton;
        [SerializeField] private GameObject mapPanel;
        private Image mapButtonColor;
        
        [Header("Gimmick 정보")]
        [SerializeField] private Button gimmickButton;
        [SerializeField] private GameObject gimmickPanel;
        private Image gimmickButtonColor;

        [Header("색깔")]
        [SerializeField] Color baseColor;
        [SerializeField] Color selectColor;

        [SerializeField] private AudioClip changeSound;


        private void Awake()
        {
            mapButtonColor = mapButton.GetComponent<Image>();
            gimmickButtonColor = gimmickButton.GetComponent<Image>();
        }

        private void Start()
        {
            ChooseMap();
        }

        public void ChooseMap()
        {
            mapPanel.SetActive(true);
            mapButtonColor.color = selectColor;
            gimmickPanel.SetActive(false);
            gimmickButtonColor.color = baseColor;
            
            GameManager.Instance.SoundManager.PlaySfx(changeSound);
            
            
        }

        public void ChooseGimmick()
        {
            gimmickPanel.SetActive(true);
            gimmickButtonColor.color = selectColor;
            mapPanel.SetActive(false);
            mapButtonColor.color = baseColor;
            GameManager.Instance.SoundManager.PlaySfx(changeSound);
        }
    }
}
