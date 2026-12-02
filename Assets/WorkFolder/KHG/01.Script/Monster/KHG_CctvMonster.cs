using UnityEngine;
using WorkFolder.BK._00_Script;

public class KHG_CctvMonster : MonoBehaviour, IMonster
{
    [Header("위치 설정")]
    [SerializeField] private Transform startingPoint;
    [SerializeField] private Transform[] approachPoints;

    [Header("시간 설정")]
    [SerializeField] private float unseenTimeToMove = 10f;
    [SerializeField] private float observeTimeToReturn = 8f;

    private BK_MonsterDetecidInCamera cameraDetector;
    private MonsterMove monsterMove;

    private float unseenTimer;
    private float observedTimer;
    private int nextPointIndex;

    private void Awake()
    {
        cameraDetector = GetComponent<BK_MonsterDetecidInCamera>();
        monsterMove = GetComponent<MonsterMove>();

        if (monsterMove != null)
            monsterMove.enabled = false;
    }

    private void Update()
    {
        if (startingPoint == null)
        {
            Debug.LogWarning("Starting Point가 연결되지 않았습니다.", this);
            return;
        }

        bool isObserved =
            cameraDetector != null &&
            cameraDetector.IsInCameraRange(transform.position);

        Camera cam = Camera.main;
        Vector3 viewPos = cam != null
            ? cam.WorldToViewportPoint(transform.position)
            : Vector3.zero;

        Debug.Log($"관찰: {isObserved}, 화면 좌표: {viewPos}, 누적 시간: {observedTimer:F1}", this);

        if (isObserved)
        {
            unseenTimer = 0f;
            observedTimer += Time.deltaTime;

            if (observedTimer >= observeTimeToReturn)
            {
                TeleportTo(startingPoint.position);

                observedTimer = 0f;
                unseenTimer = 0f;
                nextPointIndex = 0;

                Debug.Log("8초 관찰 완료: 시작 위치로 이동했습니다.", this);
            }

            return;
        }

        observedTimer = 0f;

        if (approachPoints == null || nextPointIndex >= approachPoints.Length)
            return;

        unseenTimer += Time.deltaTime;

        if (unseenTimer >= unseenTimeToMove)
        {
            Transform nextPoint = approachPoints[nextPointIndex];

            if (nextPoint != null)
            {
                TeleportTo(nextPoint.position);
                nextPointIndex++;
            }

            unseenTimer = 0f;
        }
    }

    private void TeleportTo(Vector3 position)
    {
        if (monsterMove != null)
            monsterMove.MonstersMove(position);
        else
            transform.position = position;
    }

    public void MonsterPattern()
    {
        throw new System.NotImplementedException();
    }

    public void KillPlayer()
    {
        throw new System.NotImplementedException();
    }
}