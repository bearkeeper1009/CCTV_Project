using System.Collections;
using UnityEngine;
using DG.Tweening;
namespace WorkFolder.PJH._00.Scripts
{
    public class DayFade : MonoBehaviour
    {
        [Header("Fade Settings")]
        [SerializeField] private CanvasGroup fadePanel;
        [SerializeField] private float fadeDuration;


        public void FadeAndCutScene()
        {
            StartCoroutine(FadeOut());
        }

        private IEnumerator FadeOut()
        {
            fadePanel.DOFade(1, 1);
            fadePanel.blocksRaycasts = true;
            fadePanel.blocksRaycasts = true;
            yield return new WaitForSeconds(4);
            StartDay();
        }

        public void StartDay()
        {
            fadePanel.DOFade(0, fadeDuration);
            fadePanel.blocksRaycasts = false;
            fadePanel.blocksRaycasts = false;
            GameManager.Instance.TimeManager.HandleAddDay();
        }

    }
}
