using System;
using UnityEngine;
using WorkFolder.BK._00_Script;

namespace WorkFolder.PJH._00.Scripts.Monster
{
    public class MonsterRiskAnimator : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        private BK_MonsterGetRisk monsterRisk;

        private void Awake()
        {
            monsterRisk = GetComponent<BK_MonsterGetRisk>();
        }

        private void OnEnable()
        {
            monsterRisk.RiskChanged += ApplyRisk;
            ApplyRisk(monsterRisk.Risk);
        }
        
        private void OnDisable()
        {
            monsterRisk.RiskChanged -= ApplyRisk;
        }

        private void ApplyRisk(int risk)
        {
            animator.SetInteger("Danger", risk);
        }
    }
}