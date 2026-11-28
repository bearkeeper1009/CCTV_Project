using UnityEngine;

public class KHG_LightMonster : MonoBehaviour
{
    [Header("빛 설정")]
    [SerializeField] private Light targetLight;
    [SerializeField] private float darkIntensityThreshold = 0.5f;

    [Header("위험도 설정")]
    [SerializeField] private int riskPerInterval = 1;
    [SerializeField] private int darkRiskMultiplier = 2;
    [SerializeField] private float riskIntervalSeconds = 1f;
    [SerializeField] private int maxRisk = 100;

    public int Risk { get; private set; }

    private float timer;

    private void Update()
    {
        if (targetLight == null)
            return;

        timer += Time.deltaTime;

        if (timer >= riskIntervalSeconds)
        {
            timer -= riskIntervalSeconds;
            AddRisk();
        }
    }

    private void AddRisk()
    {
        int amount = riskPerInterval;

        // 조명이 꺼져 있거나 어두우면 위험도가 더 빨리 오른다.
        if (!targetLight.enabled ||
            targetLight.intensity < darkIntensityThreshold)
        {
            amount *= darkRiskMultiplier;
        }

        Risk = Mathf.Min(Risk + amount, maxRisk);
        Debug.Log("KHG 몬스터 위험도: " + Risk);
    }

    public void SetRisk(int value)
    {
        Risk = Mathf.Clamp(value, 0, maxRisk);
    }
}
