using UnityEngine;
using UnityEngine.Video;
using WorkFolder.PJH._00.Scripts;

namespace WorkFolder.BK._00_Script
{
    public class MonsterPattern1 : MonoBehaviour, IMonster
    {
        [SerializeField] private GameObject _comingOutWepEffect;
        [SerializeField] private VideoClip deadClip;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip noSignalClip;

        public bool pattonOn;

        private BK_MonsterGetRisk _monsterGetRisk;
        private MonsterMoveV2 monsterMove;
        private FixbarUI repairUI;

        private void Awake()
        {
            _monsterGetRisk = GetComponent<BK_MonsterGetRisk>();
            monsterMove = GetComponent<MonsterMoveV2>();
            if (_comingOutWepEffect != null)
                repairUI = _comingOutWepEffect.GetComponentInChildren<FixbarUI>(true);
        }

        private void OnEnable()
        {
            if (monsterMove != null)
                monsterMove.OnDead += KillPlayer;
            if (repairUI != null)
                repairUI.RepairCompleted += OffPatton;
        }

        private void OnDisable()
        {
            if (monsterMove != null)
                monsterMove.OnDead -= KillPlayer;
            if (repairUI != null)
                repairUI.RepairCompleted -= OffPatton;

            ResetForNewDay();
        }

        private void Update()
        {
            if (GameManager.Instance.IsGamePlaying)
                MonsterPattern();
        }

        public void MonsterPattern()
        {
            if (pattonOn || _monsterGetRisk.Risk < 100)
                return;

            pattonOn = true;
            _comingOutWepEffect.SetActive(true);
            audioSource.clip = noSignalClip;
            audioSource.Play();
        }

        public void ResetForNewDay()
        {
            if (pattonOn)
                OffPatton();
        }

        public void OffPatton()
        {
            pattonOn = false;
            _monsterGetRisk.SetRisk(0);
            audioSource.Stop();
            _comingOutWepEffect.SetActive(false);
        }

        public void KillPlayer()
        {
            GameManager.Instance.MonsterDeadPlayer.ShowVideo(deadClip);
        }
    }
}
