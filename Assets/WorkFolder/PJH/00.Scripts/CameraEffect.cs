using System.Collections;
using UnityEngine;

namespace WorkFolder.PJH._00.Scripts
{
    public class CameraEffect : MonoBehaviour
    {
        [SerializeField] private Material targetMaterial;
        public readonly string propertyName = "_NoiseIntensity";


        [SerializeField] private GameObject[] buttons;
    
        private void Start()
        {
        
            targetMaterial.SetFloat(propertyName, 0f);
        }

        public void NoiseEffect()
        {
            StartCoroutine(ShowEffect());
        }
    
        IEnumerator ShowEffect()
        {
            targetMaterial.SetFloat(propertyName, 1f);
            buttons[0].SetActive(false);
            buttons[1].SetActive(false);
            yield return new WaitForSeconds(0.25f);
            targetMaterial.SetFloat(propertyName, 0f);
            buttons[0].SetActive(true);
            buttons[1].SetActive(true);
        }
        
        
    }
}
