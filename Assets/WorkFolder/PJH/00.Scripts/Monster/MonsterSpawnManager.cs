using System.Linq;
using UnityEngine;
using WorkFolder.BK._00_Script;

namespace WorkFolder.PJH._00.Scripts.Monster
{
    public class MonsterSpawnManager : MonoBehaviour
    {
        [SerializeField] private GameObject[] monsters;
        [SerializeField] private bool keepFirstMonsterFixed;

        [SerializeField] private int[] monsterCountByDay = { 1, 2, 3, 4, 5 };

        private int? restoredMonsterCount;
        public int ActiveMonsterCount { get; private set; }

        private void Awake()
        {
            int firstRandomIndex = keepFirstMonsterFixed ? 1 : 0;
            for (int i = monsters.Length - 1; i > firstRandomIndex; i--)
            {
                int randomIndex = Random.Range(firstRandomIndex, i + 1);
                (monsters[i], monsters[randomIndex]) = (monsters[randomIndex], monsters[i]);
            }
        }


        private static int GetMonsterId(GameObject monster)
        {
            return monster.GetComponent<BK_MonsterHendle>().monsterData.monsterID;
        }

        public int[] GetMonsterOrderIds()
        {
            return monsters.Select(GetMonsterId).ToArray();
        }

        public bool RestoreRoster(int[] savedIds, int savedCount)
        {
            if (savedIds == null)
                return false;

            int[] currentIds = GetMonsterOrderIds();

            if (savedIds.Length != monsters.Length ||
                savedCount < 1 || savedCount > monsters.Length ||
                currentIds.Distinct().Count() != monsters.Length ||
                savedIds.Distinct().Count() != monsters.Length ||
                savedIds.Any(id => !currentIds.Contains(id)))
            {
                return false;
            }

            monsters = savedIds
                .Select(id => monsters[System.Array.IndexOf(currentIds, id)])
                .ToArray();

            restoredMonsterCount = savedCount;
            return true;
        }

        public void ApplyDay(int day)
        {
            int count = restoredMonsterCount ?? monsterCountByDay[day - 1];
            ActiveMonsterCount = Mathf.Clamp(count, 0, monsters.Length);
            restoredMonsterCount = null;

            for (int i = 0; i < monsters.Length; i++)
            {
                monsters[i].SetActive(i < ActiveMonsterCount);
            }
        }
    }
}
