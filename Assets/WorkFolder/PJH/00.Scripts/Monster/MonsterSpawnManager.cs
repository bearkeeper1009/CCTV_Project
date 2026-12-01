using UnityEngine;

namespace WorkFolder.PJH._00.Scripts.Monster
{
    public class MonsterSpawnManager : MonoBehaviour
    {
        [SerializeField] private GameObject[] monsters;

        [SerializeField] private int[] monsterCountByDay = { 1, 2, 3, 4, 5 };

        private void Awake()
        {
            for (int i = monsters.Length - 1; i > 0; i--)
            {
                int randomIndex =  Random.Range(0, i + 1);
                (monsters[i], monsters[randomIndex]) = (monsters[randomIndex], monsters[i]);
            }
        }

        public void ApplyDay(int day)
        {
            int count = Mathf.Min(monsterCountByDay[day - 1], monsters.Length);

            for (int i = 0; i < count; i++)
            {
                monsters[i].SetActive(true);
            }
        }
    }
}
