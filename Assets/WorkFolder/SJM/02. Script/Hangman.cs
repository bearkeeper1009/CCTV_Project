using UnityEngine;

namespace WorkFolder.BK._00_Script
{
    public class Hangman : MonoBehaviour
    {
        [Header("조건 및 할당량 차감 설정")]
        [SerializeField] private int _targetRisk = 100;
        [SerializeField] private int _minEnergy = 50;

        private BK_MonsterGetRisk _monsterRisk;
        private MonsterGetEnergy _monsterEnergy;

        private bool _hasReducedOnce;

        private void Awake()
        {
            _monsterRisk = GetComponent<BK_MonsterGetRisk>();
            _monsterEnergy = GetComponent<MonsterGetEnergy>();
        }

        private void Update()
        {
            if (_monsterRisk == null || _monsterEnergy == null) return;

            int currentRisk = _monsterRisk.Risk;

            if (currentRisk < _targetRisk)
            {
                _hasReducedOnce = false;
                return;
            }

            if (_hasReducedOnce) return;

            ReduceQuotaToMinimum();
            _hasReducedOnce = true;
        }

        private void ReduceQuotaToMinimum()
        {
            int currentEnergy = _monsterEnergy.Energy;
            int amountToSubtract = currentEnergy - _minEnergy;

            // 이미 최소 에너지(50) 이하라면 차감할 양이 없음
            if (amountToSubtract <= 0)
            {
                Debug.Log($"[{name}] 현재 에너지({currentEnergy})가 최소치({_minEnergy}) 이하라 차감하지 않습니다.");
                return;
            }

            if (AllEnageCode.Instance != null)
            {
                AllEnageCode.Instance.GetAllEnage(-amountToSubtract);
            }

            Debug.LogWarning($"[{name}] Risk({_monsterRisk.Risk})가 {_targetRisk} 이상입니다. 에너지 {_minEnergy}까지 {amountToSubtract} 한 번에 감소");
        }
    }
}