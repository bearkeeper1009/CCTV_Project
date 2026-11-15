using UnityEngine;
using UnityEngine.InputSystem;
using WorkFolder.BK._00_Script;

public class KHG_WebsiteMonster : MonoBehaviour
{
    [SerializeField] private GameObject[] websitePrefabs;
    [SerializeField] private RectTransform canvas;
    [SerializeField] private Vector2 windowSize = new Vector2(600f, 300f);

    private BK_MonsterGetRisk bm;
    private bool spawned;

    private void Awake()
    {
        bm = GetComponent<BK_MonsterGetRisk>();
    }

    private void Update()
    {
        if (!spawned && (Keyboard.current.tKey.wasPressedThisFrame || (bm != null && bm.Risk > 100)))
        {
            spawned = true;

            foreach (GameObject prefab in websitePrefabs)
            {
                if (prefab == null) continue;

                GameObject item = Instantiate(prefab, canvas);
                RectTransform rect = item.GetComponent<RectTransform>();

                rect.sizeDelta = windowSize;
                rect.anchoredPosition = new Vector2(
                    Random.Range(-600f, 600f),
                    Random.Range(-300f, 300f)
                );
            }
        }
    }
}