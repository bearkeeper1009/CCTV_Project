using UnityEngine;
using WorkFolder.BK._00_Script;

public class KHG_CctvMonster : MonoBehaviour
{
    [SerializeField] private Transform controlRoom;
    [SerializeField] private float moveInterval = 3f;
    [SerializeField] private float observeTime = 8f;
    [SerializeField] private float waitTime = 20f;

    private BK_MonsterDetecidInCamera cameraDetector;
    private MonsterMove monsterMove;

    private Vector3 startingPosition;
    private float observedTimer;
    private float moveTimer;
    private float waitTimer;
    private bool isWaiting;

    private void Awake()
    {
        cameraDetector = GetComponent<BK_MonsterDetecidInCamera>();
        monsterMove = GetComponent<MonsterMove>();
        startingPosition = transform.position;

        // 기존 랜덤 이동이 새 이동과 겹치지 않게 비활성화
        if (monsterMove != null)
            monsterMove.enabled = false;
    }

    private void Update()
    {
        if (isWaiting)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                isWaiting = false;
                waitTimer = 0f;
                moveTimer = 0f;
            }

            return;
        }

        bool isObserved =
            cameraDetector != null &&
            cameraDetector.IsInCameraRange(transform.position);

        if (isObserved)
        {
            moveTimer = 0f; // 관측 중에는 관리실 이동 타이머를 멈춤
            observedTimer += Time.deltaTime;

            if (observedTimer >= observeTime)
            {
                TeleportTo(startingPosition);

                observedTimer = 0f;
                waitTimer = 0f;
                isWaiting = true;
            }

            return;
        }

        // 관측이 끊기면 8초 카운트를 다시 시작
        observedTimer = 0f;

        if (controlRoom == null)
            return;

        moveTimer += Time.deltaTime;

        if (moveTimer >= moveInterval)
        {
            TeleportTo(controlRoom.position);
            moveTimer = 0f;
        }
    }

    private void TeleportTo(Vector3 targetPosition)
    {
        if (monsterMove != null)
            monsterMove.MonstersMove(targetPosition);
        else
            transform.position = targetPosition;
    }
}
