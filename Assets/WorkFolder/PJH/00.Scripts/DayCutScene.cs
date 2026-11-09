using UnityEngine;
using DG.Tweening;
namespace WorkFolder.PJH._00.Scripts
{
    public class DayCutScene : MonoBehaviour
    {
        [Header("Fade Settings")]
        [SerializeField] private CanvasGroup fadePanel;
        [SerializeField] private float fadeDuration;


        public void FadeAndCutScene()
        {
            fadePanel.DOFade(1, 1);
            fadePanel.blocksRaycasts = true;
            fadePanel.blocksRaycasts = true;
        }

    }
}
