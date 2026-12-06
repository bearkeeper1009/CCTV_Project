using UnityEngine;
using UnityEngine.Video;
using WorkFolder.BK._00_Script;
using WorkFolder.PJH._00.Scripts;

public class KHG_LightMonster : MonoBehaviour
{
    [SerializeField] private VideoClip deadClip;

    private MonsterMoveV2 monsterMove;

    private void Awake()
    {
        if (!TryGetComponent(out monsterMove))
            Debug.LogError("MonsterMoveV2 컴포넌트를 찾을 수 없습니다.", this);
    }

    private void OnEnable()
    {
        if (monsterMove != null)
            monsterMove.OnDead += KillPlayer;
    }

    private void OnDisable()
    {
        if (monsterMove != null)
            monsterMove.OnDead -= KillPlayer;
    }

    public void KillPlayer()
    {
        GameManager.Instance.MonsterDeadPlayer.ShowVideo(deadClip);
    }
}
