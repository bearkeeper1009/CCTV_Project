using UnityEngine;
using WorkFolder.BK._00_Script;

public class KHG_WebsiteMonster : MonoBehaviour
{
    private BK_MonsterGetRisk bm;
    [SerializeField] private GameObject website;

    private void Awake()
    {
        bm = GetComponent<BK_MonsterGetRisk>();
        website.SetActive(false);
    }
    private void Update()
    {
        Website();
    }
    private void Website()
    {
        var i = bm.Risk;
        if(i >= 100)
        {
            website.SetActive(true);
        }
        else
        {
            website.SetActive(false);
        }
    }
}
