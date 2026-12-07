using System;
using System.Collections.Generic;
using UnityEngine;
using WorkFolder.PJH._00.Scripts;
using WorkFolder.PJH._00.Scripts.Camera;
using Random = UnityEngine.Random;

namespace WorkFolder.BK._00_Script
{
    public class MonsterMoveV2 : MonoBehaviour
    {
        private const int OfficeCam = 8;    // 플레이어 바로 앞 칸
        private const int SpecialCam = 4;   // 특수공간: 일반 몬스터 진입 금지

        [SerializeField] private Transform[] points;       // CAM1~9 순서로
        [SerializeField] private CameraMove cameraMove;
        [SerializeField] private float roamTime = 10f;      // 평소 이동 간격
        [SerializeField] private float approachTime = 5f;   // 위험도 100일 때 이동 간격
        [SerializeField] private int startCam = 5;          // 4 넣지 말 것
        [SerializeField] private bool alwaysApproach;       // 사람 가구처럼 항상 다가오는 놈
        [SerializeField] private bool canEnterSpecialCam;   // CAM 4 쓰는 특수 몬스터만 체크

        public int Cam { get; private set; }
        private BK_MonsterGetRisk risk;
        private float timer;
        private bool wasApproaching;
        private bool isPatternChasing;

        public Func<bool> CanBeWatched { get; set; }
        
        public static event Action<Transform> OnCameraEntered; // PJH

        public static void NotifyCameraEntered(Transform cameraPoint) // PJH
        {
            OnCameraEntered?.Invoke(cameraPoint);
        }

        public event Action OnDead;

        // 씬에 있는 모든 몬스터 목록 (칸 중복 체크용)
        private static readonly List<MonsterMoveV2> allMonsters = new List<MonsterMoveV2>();
        private static readonly List<int> freeCams = new List<int>();

        // 평소 랜덤 이동용 인접 카메라 표 (지도 그대로, CAM 4는 CanEnter에서 걸러짐)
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

        private void Start()
        {
            if (Cam == 0)
                MoveTo(startCam);
        }

        public void BeginPatternChase()
        {
            isPatternChasing = true;
        }

        public void ResetForNewDay()
        {
            isPatternChasing = false;
            Cam = 0;
            timer = 0f;
            wasApproaching = false;
            MoveTo(startCam);
        }

        private void Update()
        {
            
            
            if (!GameManager.Instance.IsGamePlaying) return;

            if (Cam > 0 && GameManager.Instance.CameraManager.IsCameraLit(Cam - 1)) return;

            bool approaching = alwaysApproach || isPatternChasing || risk.Risk >= 100;

            // 배회 → 접근 모드로 바뀌는 순간
            if (approaching && !wasApproaching)
            {
                timer = 0;                                  // 밀린 시간으로 즉사 방지
                if (Cam == OfficeCam) RelocateFromOffice(); // CAM 8에서 100 되면 다른 곳으로 튕김
            }
            wasApproaching = approaching;

            // 배회 중일 때만 지켜보면 멈춤. 접근 모드(위험도 100)는 보고 있어도 다가옴
            if (!approaching && IsWatched()) return;

            timer += Time.deltaTime;
            if (timer < (approaching ? approachTime : roamTime)) return;
            timer = 0;

            if (!approaching)
            {
                Roam();
            }
            else if (Cam == OfficeCam)
            {
                ReachOffice();
            }
            else
            {
                MoveTo(NextCam(Cam));   // 위험도 100이면 다른 몬스터 있어도 그냥 이동
            }
        }

        // 평소 랜덤 이동: 다른 몬스터가 있는 칸, CAM 4 제외
        private void Roam()
        {
            freeCams.Clear();
            foreach (int cam in links[Cam])
            {
                if (CanEnter(cam) && !IsOccupied(cam)) freeCams.Add(cam);
            }

            // 갈 수 있는 칸이 없으면 이번 턴은 제자리
            if (freeCams.Count == 0) return;

            MoveTo(freeCams[Random.Range(0, freeCams.Count)]);
        }

        // CAM 8에서 위험도 100 됐을 때: 8, 4, 다른 몬스터 칸 빼고 랜덤 위치로
        private void RelocateFromOffice()
        {
            freeCams.Clear();
            for (int cam = 1; cam <= points.Length; cam++)
            {
                if (cam == OfficeCam || !CanEnter(cam) || IsOccupied(cam)) continue;
                freeCams.Add(cam);
            }

            if (freeCams.Count == 0) return;

            MoveTo(freeCams[Random.Range(0, freeCams.Count)]);
        }

        private bool CanEnter(int cam) => cam != SpecialCam || canEnterSpecialCam;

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

        // CAM 8로 가는 최단 경로 (CAM 4 안 거침) 이것
	// 평소 랜덤 이동용 인접 카메라 표 이것이 왜 하드코딩인줄 아는 데스와?
        // that it is 그 칸 마다마다 이동 경로 so 이것은 만약에 4칸에서 위험도 100이 되면 5 6 2를 통해서 8로 향하는 고정된 위치로만 이동하는 레전드 하드 코딩 데스ㅋㅋㅋㅋ
        private int NextCam(int cam)
        {
            switch (cam)
            {
                case 1: return 8;
                case 2: return Random.value < 0.5f ? 3 : 9;
                case 3: return 7;
                case 4: return new[] { 6, 2, 5 }[Random.Range(0, 3)];  // CAM 4 쓰는 특수 몬스터용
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
            if (!CanEnter(cam))
            {
                Debug.LogWarning($"{name}: CAM {SpecialCam}은 특수공간이라 이동 불가");
                return;
            }

            int previousCam = Cam;
            Transform cameraPoint = points[cam - 1];

            Cam = cam;
            transform.position = cameraPoint.position;

            if (previousCam > 0 && previousCam != Cam)
                NotifyCameraEntered(cameraPoint);
        }
        
        

        // 공략 성공 시 (사람 가구 원위치 등)
        public void ResetTo(int cam)
        {
            MoveTo(cam);
            timer = 0;
        }

        public void ReachOffice()
        {
            enabled = false;
            Debug.Log("관리실 도착 → 사망");
            OnDead?.Invoke();
            // 여기서 HandDead 실행
        }

        public static bool TryLureFromCamera(int sourceCam, int targetCam)
        {
            if (sourceCam == targetCam || targetCam < 1 || targetCam == OfficeCam)
                return false;

            foreach (var monster in allMonsters)
            {
                if (monster.Cam != sourceCam) continue;
                
                //이동위치가 배열에 있는지, 인덱스가 배열을 벗어나는지, 이동위치가 연결되어있는지, 이 몬스터가 여기갈수있는지
                //(까꿍이 확인용), 이미 목적지에 다른 몬스터가 있는지
                if (monster.points == null || targetCam > monster.points.Length ||
                    monster.points[targetCam - 1] == null ||
                    !monster.CanEnter(targetCam) || monster.IsOccupied(targetCam))
                    continue;
                
                monster.ResetTo(targetCam);
                monster.isPatternChasing = false;
                monster.risk?.SetRisk(0);
                return true;
            }
            return false;
        }
    }
}