using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using WorkFolder.PJH._00.Scripts;
using WorkFolder.PJH._00.Scripts.Camera;
using Random = UnityEngine.Random;

namespace WorkFolder.BK._00_Script
{
    public class MonsterMoveV2 : MonoBehaviour
    {
        [SerializeField] private Transform[] points;       // CAM1~9 순서로
        [SerializeField] private CameraMove cameraMove;
        [SerializeField] private float roamTime = 10f;      // 평소 이동 간격
        [SerializeField] private float approachTime = 5f;   // 위험도 100일 때 이동 간격
        [SerializeField] private int startCam = 4;
        [SerializeField] private bool alwaysApproach;       // 사람 가구처럼 항상 다가오는 놈

        public int Cam { get; private set; }
        private BK_MonsterGetRisk risk;
        private float timer;

        public Func<bool> CanBeWatched { get; set; }

        public event Action OnDead;

        // 씬에 있는 모든 몬스터 목록 (칸 중복 체크용)
        private static readonly List<MonsterMoveV2> allMonsters = new List<MonsterMoveV2>();
        private static readonly List<int> freeCams = new List<int>();

        // 평소 랜덤 이동용 인접 카메라 표 이것이 왜 하드코딩인줄 아는 데스와?
        // that it is 그 칸 마다마다 이동 경로 so 이것은 만약에 4칸에서 위험도 100이 되면 5 6 2를 통해서 8로 향하는 고정된 위치로만 이동하는 레전드 하드 코딩 데스ㅋㅋㅋㅋ
        private static readonly int[][] links =
        {
            new int[] { },
            new[] { 9, 8 },     // 1
            new[] { 4, 9, 3 },  // 2
            new[] { 2, 6, 7 },  // 3
            new[] { 5, 6, 2 },  // 4
            new[] { 4, 9 },     // 5
            new[] { 4, 3 },     // 6
            new[] { 3, 8 },     // 7
            new[] { 1, 7 },     // 8
            new[] { 5, 2, 1 },  // 9
        };

        private void Awake() => risk = GetComponent<BK_MonsterGetRisk>();

        private void OnEnable() => allMonsters.Add(this);
        private void OnDisable() => allMonsters.Remove(this);

        private void Start() => MoveTo(startCam);

        private void Update()
        {
            if(!GameManager.Instance.IsGamePlaying) return;
            
            bool approaching = alwaysApproach || risk.Risk >= 100;

            timer += Time.deltaTime;
            if (timer < (approaching ? approachTime : roamTime)) return;
            if (IsWatched()) return;    // 보고 있으면 대기. 눈 돌리는 순간 바로 움직임
            timer = 0;

            if (!approaching)
            {
                Roam();
            }
            else if (Cam == 8)
            {
                ReachOffice();
            }
            else
            {
                MoveTo(NextCam(Cam));   // 위험도 100이면 다른 몬스터 있어도 그냥 이동
            }
        }

        // 평소 랜덤 이동: 다른 몬스터가 있는 칸은 제외
        private void Roam()
        {
            freeCams.Clear();
            foreach (int cam in links[Cam])
            {
                if (!IsOccupied(cam)) freeCams.Add(cam);
            }

            // 갈 수 있는 칸이 없으면 이번 턴은 제자리
            if (freeCams.Count == 0) return;

            MoveTo(freeCams[Random.Range(0, freeCams.Count)]);
        }

        // 나 말고 다른 몬스터가 그 칸에 있는지
        private bool IsOccupied(int cam)
        {
            foreach (var m in allMonsters)
            {
                if (m != this && m.Cam == cam) return true;
            }
            return false;
        }

        private bool IsWatched()
        {
            return cameraMove.CurrentCameraIndex == Cam - 1 &&
                   (CanBeWatched?.Invoke() ?? true);
        }

        private int NextCam(int cam)
        {
            switch (cam)
            {
                case 1: return 8;
                case 2: return Random.value < 0.5f ? 3 : 9;
                case 3: return 7;
                case 4: return new[] { 6, 2, 5 }[Random.Range(0, 3)];
                case 5: return 9;
                case 6: return 3;
                case 7: return 8;
                case 9: return 1;
                default: return 8;
            }
        }

        // 다른 스크립트에서도 쓰는 용도: 유인, 원위치 등
        public void MoveTo(int cam)
        {
            Cam = cam;
            transform.position = points[cam - 1].position;
        }

        // 공략 성공 시 (사람 가구 원위치 등)
        public void ResetTo(int cam)
        {
            MoveTo(cam);
            timer = 0;
        }

        private void ReachOffice()
        {
            enabled = false;
            Debug.Log("관리실 도착 → 사망");
            OnDead?.Invoke();
            // 여기서 HandDead 실행
        }
    }
}