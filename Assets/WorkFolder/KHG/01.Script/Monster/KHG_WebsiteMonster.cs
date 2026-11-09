using UnityEngine;
using WorkFolder.BK._00_Script;

public class KHG_WebsiteMonster : MonoBehaviour
{
    private BK_MonsterGetRisk bm;

    [SerializeField] private GameObject[] websitePrefabs;
    [SerializeField] private Transform canvas;

    private bool spawned;

    private void Awake()
    {
        bm = GetComponent<BK_MonsterGetRisk>();
    }

    private void Update()
    {
        if (spawned || bm == null || bm.Risk <= 100)
            return;

        spawned = true;

        foreach (GameObject prefab in websitePrefabs)
        {
            if (prefab != null)
                Instantiate(prefab, canvas);
        }
    }
}