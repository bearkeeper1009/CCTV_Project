using ColbyO.VNTG.CRT;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace WorkFolder.PJH._00.Scripts
{
    public class StartSceneController : MonoBehaviour
    {
        [SerializeField] private DaySaveController saveController;
        [SerializeField] private float fadeDuration;
        [SerializeField] private Volume crtVolume;
        [SerializeField] private GameObject headsetRecommendationPrefab;

        [Header("엔딩 이후 도감")]
        [SerializeField] private DictionaryBtn dictionary;
        [SerializeField] private Button dictionaryButton;
        [SerializeField] private Image dictionaryHighlight;
        [SerializeField] private Button[] lockedMenuButtons;

        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip clickSound;

        private const string EndingDictionaryKey = "EndingDictionaryState";
        private const int AwaitingDictionary = 1;
        private const int PlayerEntryUnlocked = 2;

        private static bool hasShownHeadsetRecommendation;

        private CRTSettings crtSettings;
        private Sequence _sequence;
        private Tween dictionaryPulse;
        private Color dictionaryButtonColor;
        private bool awaitingDictionaryReveal;
        private bool[] menuInteractableBeforeReveal;

        private void Awake()
        {
            _sequence = DOTween.Sequence();
            if (crtVolume != null)
                crtVolume.profile.TryGet(out crtSettings);

            if (!Application.isEditor && !hasShownHeadsetRecommendation && headsetRecommendationPrefab != null)
            {
                hasShownHeadsetRecommendation = true;
                Instantiate(headsetRecommendationPrefab);
            }
        }

        private void Start()
        {
            int endingState = PlayerPrefs.GetInt(EndingDictionaryKey);
            dictionary.SetPlayerEntryVisible(endingState == PlayerEntryUnlocked);
            awaitingDictionaryReveal = endingState == AwaitingDictionary;
            if (!awaitingDictionaryReveal)
                return;

            dictionary.Closed += RestoreMenuButtons;
            menuInteractableBeforeReveal = new bool[lockedMenuButtons.Length];
            for (int i = 0; i < lockedMenuButtons.Length; i++)
            {
                menuInteractableBeforeReveal[i] = lockedMenuButtons[i].interactable;
                lockedMenuButtons[i].interactable = false;
            }

            Graphic graphic = dictionaryButton.targetGraphic;
            dictionaryButtonColor = graphic.color;
            Color highlightColor = dictionaryHighlight.color;
            graphic.color = new Color(1f, 0.86f, 0.58f, dictionaryButtonColor.a);
            dictionaryHighlight.gameObject.SetActive(true);

            Color dimmedColor = highlightColor;
            dimmedColor.a *= 0.3f;
            dictionaryPulse = DOTween.To(() => dictionaryHighlight.color, value => dictionaryHighlight.color = value,
                    dimmedColor, 0.65f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
        }

        internal static void MarkEndingViewed()
        {
            PlayerPrefs.SetInt(EndingDictionaryKey, AwaitingDictionary);
            PlayerPrefs.Save();
        }

        public void OpenDictionary()
        {
            if (awaitingDictionaryReveal)
            {
                awaitingDictionaryReveal = false;
                dictionaryPulse.Kill();
                dictionaryPulse = null;
                dictionaryHighlight.gameObject.SetActive(false);
                dictionaryButton.targetGraphic.color = dictionaryButtonColor;

                dictionary.SetPlayerEntryVisible(true);
                PlayerPrefs.SetInt(EndingDictionaryKey, PlayerEntryUnlocked);
                PlayerPrefs.Save();
            }

            dictionary.DictionaryOpen();
            audioSource.PlayOneShot(clickSound);
        }

        private void RestoreMenuButtons()
        {
            dictionary.Closed -= RestoreMenuButtons;
            for (int i = 0; i < lockedMenuButtons.Length; i++)
                lockedMenuButtons[i].interactable = menuInteractableBeforeReveal[i];
        }

        private void OnDestroy()
        {
            dictionaryPulse?.Kill();
            if (dictionary != null)
                dictionary.Closed -= RestoreMenuButtons;
        }


        public void NewGameButton()
        {
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            
            audioSource.PlayOneShot(clickSound);
            
            

            _sequence.Append(DOTween.To(() => crtSettings.ClampWhite.value,
                SetClampWhite,
                0f,
                fadeDuration).SetEase(Ease.InCubic));
            _sequence.AppendInterval(fadeDuration + 2f);
            _sequence.AppendCallback(() => saveController.OnClickNewGame());
        }

        public void ContinueGameButton()
        {
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            audioSource.PlayOneShot(clickSound);

            _sequence.Append(DOTween.To(() => crtSettings.ClampWhite.value,
                SetClampWhite,
                0f,
                fadeDuration).SetEase(Ease.InCubic));
            _sequence.AppendInterval(fadeDuration + 2f);
            _sequence.AppendCallback(() => saveController.OnClickContinue());
        }
        
        
        
        public void SetClampWhite(float value)
        {
            if (crtSettings == null)
                return;

            crtSettings.EnableClampColor.Override(true);
            crtSettings.ClampWhite.Override(Mathf.Clamp01(value));
        }


        public void ExitButton()
        {
            Application.Quit();
        }
    }
}
