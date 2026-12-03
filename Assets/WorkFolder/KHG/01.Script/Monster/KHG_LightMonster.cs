using System;
using UnityEngine;
using UnityEngine.Video;
using WorkFolder.BK._00_Script;
using WorkFolder.PJH._00.Scripts;
using WorkFolder.PJH._00.Scripts.Gimmick;

public class KHG_LightMonster : MonoBehaviour, IMonster
{
    [SerializeField] private int riskPerInterval = 1;
    [SerializeField] private int darkRiskMultiplier = 2;
    [SerializeField] private float riskSeconds = 1f;
    [SerializeField] private int maxRisk = 100;

    [SerializeField] private LightGimmick lightGimmick;
    [SerializeField, Range(1, 9)] private int monsterCamNumber = 1;

    private BK_MonsterGetRisk _monsterRisk;
    private MonsterMoveV2 monsterMove;
    public int Risk => _monsterRisk.Risk;

    [SerializeField] private VideoClip deadClip;
    


    private float timer;


    private void Awake()
    {
        _monsterRisk = GetComponent<BK_MonsterGetRisk>();
        monsterMove = GetComponent<MonsterMoveV2>();
    }

    private void OnEnable()
    {
        monsterMove.OnDead += KillPlayer;
    }

    private void OnDisable()
    {
        monsterMove.OnDead -= KillPlayer;
    }

    private void Update()
    {
        if (riskSeconds <= 0f || lightGimmick == null || _monsterRisk == null ||
            GameManager.Instance == null || !GameManager.Instance.IsGamePlaying)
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
        bool isLightOn = lightGimmick.IsLightOn(monsterCamNumber - 1);
        int amount = isLightOn ? riskPerInterval : riskPerInterval * darkRiskMultiplier;
        
        SetRisk(Risk + amount);
    }

    public void SetRisk(int value)
    {
        _monsterRisk.SetRisk(Mathf.Clamp(value, 0, maxRisk));
    }

    public void MonsterPattern()
    {
        throw new System.NotImplementedException();
    }

    public void KillPlayer()
    {
        GameManager.Instance.MonsterDeadPlayer.ShowVideo(deadClip);
    }
}