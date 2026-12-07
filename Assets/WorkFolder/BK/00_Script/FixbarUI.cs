using System;
using System.Collections;
using UnityEngine;
using WorkFolder.PJH._00.Scripts;

namespace WorkFolder.BK._00_Script
{
    public class FixbarUI : MonoBehaviour
    {
        [SerializeField] private GameObject[] _gauge;
        [SerializeField] private int _timer = 2000;
        [SerializeField] private GameObject _btn;

        public event Action RepairCompleted;
        private Coroutine repairRoutine;

        private void OnEnable()
        {
            ResetGauge();
        }

        private void OnDisable()
        {
            if (repairRoutine != null)
            {
                StopCoroutine(repairRoutine);
                repairRoutine = null;
            }
        }

        public void SetGauge()
        {
            if (repairRoutine != null || _gauge.Length == 0)
                return;

            var game = GameManager.Instance;
            if (game != null && !game.IsGamePlaying)
                return;

            _btn.SetActive(false);
            repairRoutine = StartCoroutine(FillGauge());
        }

        private IEnumerator FillGauge()
        {
            float interval = Mathf.Max(1, _timer) / 1000f;
            float elapsed = 0f;
            int nextBar = 0;

            while (nextBar < _gauge.Length)
            {
                yield return null;
                var game = GameManager.Instance;
                if (game != null && !game.IsGamePlaying)
                    continue;

                elapsed += Time.deltaTime;
                while (nextBar < _gauge.Length && elapsed >= interval * (nextBar + 1))
                {
                    _gauge[nextBar].SetActive(true);
                    nextBar++;
                }
            }

            repairRoutine = null;
            RepairCompleted?.Invoke();
            if (isActiveAndEnabled)
                transform.parent.parent.gameObject.SetActive(false);
        }

        private void ResetGauge()
        {
            foreach (var bar in _gauge)
                bar.SetActive(false);

            _btn.SetActive(true);
        }
    }
}
