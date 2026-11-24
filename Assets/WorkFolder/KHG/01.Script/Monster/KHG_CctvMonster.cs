using UnityEngine;
using WorkFolder.BK._00_Script;

public class KHG_CctvMonster : MonoBehaviour
{
    [SerializeField] private Transform controlRoom;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float observeTime = 8f;
    [SerializeField] private float waitTime = 20f;

    private BK_MonsterDetecidInCamera camera;
    private MonsterMove monsterMove;
    private Vector3 startingPosition;
    private float observedTimer;
    private float waitTimer;
    private bool isWaiting;

    private void Awake()
    {
        camera = GetComponent<BK_MonsterDetecidInCamera>();
        monsterMove = GetComponent<MonsterMove>();
        startingPosition = transform.position;

        // 기존 랜덤 이동과 겹치지 않게 비활성화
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
            }

            return;
        }

        bool isObserved = camera != null && camera.IsInCameraRange(transform.position);

        if (isObserved)
        {
            observedTimer += Time.deltaTime;

            if (observedTimer >= observeTime)
            {
                // 8초 관측되면 처음 위치로 순간이동
                if (monsterMove != null)
                    monsterMove.MonstersMove(startingPosition);
                else
                    transform.position = startingPosition;

                observedTimer = 0f;
                waitTimer = 0f;
                isWaiting = true;
                return;
            }
        }
        else
        {
            // 관측이 끊기면 8초 카운트를 다시 시작
            observedTimer = 0f;
        }

        // 평소에는 관리실을 향해 이동
        if (controlRoom != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, controlRoom.position, moveSpeed * Time.deltaTime);
        }
    }
}
