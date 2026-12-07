using System.Linq;
using UnityEngine;
using WorkFolder.BK._00_Script;

namespace WorkFolder.PJH._00.Scripts.Monster
{
    public class MonsterSpawnManager : MonoBehaviour
    {
        [SerializeField] private GameObject[] monsters;
        [SerializeField] private bool keepFirstMonsterFixed;
        [SerializeField] private bool useBalancedRoster;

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

            if (useBalancedRoster)
                ArrangeBalancedRoster();
        }

        private void ArrangeBalancedRoster()
        {
            if (monsters.Length < 5)
                return;

            PlaceNextMonster(1, id => id == 1 || id == 3); // 전기양, 행맨
            PlaceNextMonster(2, id => id == 4 || id == 6); // 사람가구, 슬픈 조니
            PlaceNextMonster(3, id => id == 2 || id == 7 || id == 8); // 풀아이, 단절, 응시자

            if (GetMonsterId(monsters[1]) != 1)
                return;

            int fourthDayId = GetMonsterId(monsters[3]);
            if (fourthDayId == 2 || fourthDayId == 7)
            {
                int excludedId = fourthDayId == 2 ? 7 : 2;
                PlaceNextMonster(4, id => id != excludedId);
            }
        }

        private void PlaceNextMonster(int slot, System.Predicate<int> fitsDay)
        {
            int next = System.Array.FindIndex(monsters, slot, monster => fitsDay(GetMonsterId(monster)));
            if (next >= 0)
                (monsters[slot], monsters[next]) = (monsters[next], monsters[slot]);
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

        public int GetMonsterCountForDay(int day)
        {
            return Mathf.Clamp(monsterCountByDay[day - 1], 0, monsters.Length);
        }

        public void ApplyDay(int day)
        {
            ActiveMonsterCount = restoredMonsterCount ?? GetMonsterCountForDay(day);
            restoredMonsterCount = null;

            for (int i = 0; i < monsters.Length; i++)
            {
                monsters[i].SetActive(i < ActiveMonsterCount);
            }

            if (!useBalancedRoster)
                return;

            for (int i = 0; i < ActiveMonsterCount; i++)
                ResetForNewDay(monsters[i]);
        }

        private static void ResetForNewDay(GameObject monster)
        {
            monster.GetComponent<BK_MonsterGetRisk>()?.SetRisk(0);
            monster.GetComponent<Monster3Pattern>()?.ResetForNewDay();
            monster.GetComponent<MonsterPattern1>()?.ResetForNewDay();
            monster.GetComponent<Hangman>()?.ResetForNewDay();
            monster.GetComponent<ElectricSheepPattern>()?.ResetForNewDay();
            monster.GetComponent<SadJonypattern>()?.ResetForNewDay();
            monster.GetComponent<KHG_CctvMonster>()?.ResetForNewDay();

            if (monster.TryGetComponent<MonsterMoveV2>(out var movement) && movement.enabled)
                movement.ResetForNewDay();
        }
    }
}
