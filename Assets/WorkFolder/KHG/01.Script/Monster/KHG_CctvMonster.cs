using UnityEngine;
using UnityEngine.Video;
using WorkFolder.BK._00_Script;
using WorkFolder.PJH._00.Scripts;

public class KHG_CctvMonster : MonoBehaviour, IMonster
{
    [SerializeField] private VideoClip deadClip;
    
    [Header("위치 설정")]
    [SerializeField] private Transform startingPoint;
    [SerializeField] private Transform[] approachPoints;

    [Header("시간 설정")]
    [SerializeField] private float unseenTimeToMove = 10f;
    [SerializeField] private float observeTimeToReturn = 8f;
    [SerializeField, Min(0f)] private float officeGraceTime;
    
    private BK_MonsterDetecidInCamera cameraDetector;
    private MonsterMoveV2 monsterMove;

    private float unseenTimer;
    private float observedTimer;
    private int nextPointIndex;

    private void Awake()
    {
        try
        {
            cameraDetector = GetComponent<BK_MonsterDetecidInCamera>();
            monsterMove = GetComponent<MonsterMoveV2>();

            if (monsterMove != null)
                monsterMove.enabled = false;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"컴포넌트 초기화 중 오류가 발생했습니다: {e}", this);
        }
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

        if (!GameManager.Instance.IsGamePlaying) return;    
        
        
        if (startingPoint == null)
        {
            Debug.LogWarning("Starting Point가 연결되지 않았습니다.", this);
            return;
        }

        bool isObserved =
            cameraDetector != null &&
            cameraDetector.IsInCameraRange(transform.position);

        if (isObserved)
        {
            unseenTimer = 0f;
            observedTimer += Time.deltaTime;

            if (observedTimer >= observeTimeToReturn)
                ResetPosition(true);

            return;
        }

        observedTimer = 0f;

        if (approachPoints == null || approachPoints.Length == 0)
            return;

        unseenTimer += Time.deltaTime;
        if (nextPointIndex >= approachPoints.Length)
        {
            if (unseenTimer >= officeGraceTime)
                monsterMove.ReachOffice();

            return;
        }

        if (unseenTimer < unseenTimeToMove)
            return;

        unseenTimer = 0f;
        Transform nextPoint = approachPoints[nextPointIndex];
        if (nextPoint == null)
            return;

        TeleportTo(nextPoint, true);
        nextPointIndex++;
        if (nextPointIndex == approachPoints.Length && officeGraceTime <= 0f)
            monsterMove.ReachOffice();
    }

    public void ResetForNewDay()
    {
        ResetPosition(false);
    }

    private void ResetPosition(bool notifySensor)
    {
        if (startingPoint != null)
            TeleportTo(startingPoint, notifySensor);

        observedTimer = 0f;
        unseenTimer = 0f;
        nextPointIndex = 0;
    }

    private void TeleportTo(Transform point, bool notifySensor)
    {
        if (transform.position == point.position)
            return;

        transform.position = point.position;
        if (notifySensor)
            MonsterMoveV2.NotifyCameraEntered(point);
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