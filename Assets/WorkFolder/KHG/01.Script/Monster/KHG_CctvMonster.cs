using UnityEngine;
using WorkFolder.BK._00_Script;

public class KHG_CctvMonster : MonoBehaviour
{
    [Header("위치 설정")]
    [SerializeField] private Transform startingPoint;
    [SerializeField] private Transform[] approachPoints;

    [Header("시간 설정")]
    [SerializeField] private float unseenTimeToMove = 10f; //10초동안 안보면 움직임
    [SerializeField] private float observeTimeToReturn = 8f; //이건 알지? 8초동안 보면 시작 지점으로 렛츠고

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
            return;

        bool isObserved =
            cameraDetector != null &&
            cameraDetector.IsInCameraRange(transform.position);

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
            }

            return;
        }

        observedTimer = 0f;

        if (approachPoints == null ||
            nextPointIndex >= approachPoints.Length)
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
}


