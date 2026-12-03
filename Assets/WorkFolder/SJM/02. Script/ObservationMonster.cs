using System;
using UnityEngine;
using UnityEngine.Video;
using WorkFolder.BK._00_Script;
using WorkFolder.PJH._00.Scripts;

public class ObservationMonster : MonoBehaviour, IMonster
{
    [SerializeField] private VideoClip deadClip;
    
    private BK_MonsterDetecidInCamera _detecidInCamera;
    private BK_MonsterGetRisk _monsterRisk;
    private MonsterGetEnergy _monsterEnergy;
    
    private MonsterMoveV2 _monsterMove;

    private void Awake()
    {
        _detecidInCamera = GetComponent<BK_MonsterDetecidInCamera>();
        _monsterRisk = GetComponent<BK_MonsterGetRisk>();
        _monsterEnergy = GetComponent<MonsterGetEnergy>();
        _monsterMove = GetComponent<MonsterMoveV2>();
    }

    private void OnEnable()
    {
        _monsterMove.OnDead +=  KillPlayer;
    }

    private void OnDisable()
    {
        _monsterMove.OnDead -=  KillPlayer;
    }

    public void MonsterPattern()
    {
        
    }

    public void KillPlayer()
    {
        GameManager.Instance.MonsterDeadPlayer.ShowVideo(deadClip);
    }
}
