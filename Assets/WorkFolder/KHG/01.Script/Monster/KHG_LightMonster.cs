using UnityEngine;
using WorkFolder.PJH._00.Scripts;

public class KHG_LightMonster : MonoBehaviour
{
    [SerializeField] private int riskPerInterval = 1;
    [SerializeField] private int darkRiskMultiplier = 2;
    [SerializeField] private float riskSeconds = 1f;
    [SerializeField] private int maxRisk = 100;

    public int Risk { get; private set; }

    private float timer;

    private void Update()
    {
        if (riskSeconds <= 0f)
            return;

        timer += Time.deltaTime;

        if (timer >= riskSeconds)
        {
            timer -= riskSeconds;
            AddRisk();
        }
    }

    private void AddRisk()
    {
        if (GameManager.Instance == null ||
            GameManager.Instance.CameraManager == null)
        {
            return;
        }

        int amount = riskPerInterval;

        if (!GameManager.Instance.CameraManager.IsNightVisionON)
            amount *= darkRiskMultiplier;

        Risk = Mathf.Min(Risk + amount, maxRisk);
        Debug.Log("몬스터 위험도: " + Risk);
    }

    public void SetRisk(int value)
    {
        Risk = Mathf.Clamp(value, 0, maxRisk);
    }
}