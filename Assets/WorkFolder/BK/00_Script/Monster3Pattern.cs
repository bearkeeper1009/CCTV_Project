using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using WorkFolder.PJH._00.Scripts;
using WorkFolder.PJH._00.Scripts.Camera;
using Random = UnityEngine.Random;

namespace WorkFolder.BK._00_Script
{
    public class Monster3Pattern : MonoBehaviour, IMonster
    {
        private const float PatternDuration = 30f;

        [SerializeField] private Button[] buttons;
        [SerializeField] private CameraMove _cameraMove;
        [SerializeField] private VideoClip clip;

        private BK_MonsterGetRisk _risk;
        private MonsterMoveV2 _monsterMove;
        private bool isPatternActive;

        public float timer;

        private void Awake()
        {
            _risk = GetComponent<BK_MonsterGetRisk>();
            _monsterMove = GetComponent<MonsterMoveV2>();
        }

        private void OnEnable()
        {
            _monsterMove.OnDead += KillPlayer;
        }

        private void Update()
        {
            if (_risk.Risk >= 100)
            {
                MonsterPattern();
                _risk.SetRisk(0);
            }

            if (!isPatternActive)
                return;

            timer += Time.deltaTime;
            if (timer >= PatternDuration)
            {
                EndPattern();
                _risk.SetRisk(0);
            }
        }

        private void OnDisable()
        {
            _monsterMove.OnDead -= KillPlayer;
            EndPattern();
        }

        public void MonsterPattern()
        {
            if (isPatternActive || !isActiveAndEnabled)
                return;

            isPatternActive = true;
            timer = 0f;

            foreach (Button button in buttons)
                button.onClick.AddListener(Test);
        }

        private void EndPattern()
        {
            if (!isPatternActive)
                return;

            foreach (Button button in buttons)
                button.onClick.RemoveListener(Test);

            isPatternActive = false;
            timer = 0f;
        }

        public void KillPlayer()
        {
            GameManager.Instance.MonsterDeadPlayer.ShowVideo(clip);
        }

        public void Test()
        {
            _cameraMove.SwichCamera(Random.Range(0, buttons.Length));
        }
    }
}
