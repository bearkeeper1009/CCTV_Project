using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using WorkFolder.BK._00_Script;
using WorkFolder.PJH._00.Scripts;
using WorkFolder.PJH._00.Scripts.Camera;

public class ObservationMonster : MonoBehaviour, IMonster
{
    private const int FatalRisk = 100;

    [Header("관측 설정")]
    [SerializeField] private CameraMove cameraMove;
    [SerializeField, Min(1)] private int observationCamera = 4;
    [SerializeField, Min(0.1f)] private float observationInterval = 1f;
    [SerializeField, Min(0)] private int energyPerTick = 1;
    [SerializeField, Min(0)] private int powerDrainPerTick = 2;
    [SerializeField, Range(1, FatalRisk)] private int riskPerTick = 10;

    [Header("사망 영상")]
    [SerializeField] private VideoClip deadClip;

    private BK_MonsterDetecidInCamera cameraDetector;
    private BK_MonsterGetRisk monsterRisk;
    private MonsterGetEnergy monsterEnergy;
    private CancellationTokenSource observationCts;
    private bool hasKilledPlayer;

    private void Awake()
    {
        cameraDetector = GetComponent<BK_MonsterDetecidInCamera>();
        monsterRisk = GetComponent<BK_MonsterGetRisk>();

        if (monsterRisk != null)
            monsterRisk.enabled = false;

        monsterEnergy = GetComponent<MonsterGetEnergy>();
        if (monsterEnergy != null)
            monsterEnergy.enabled = false;

        if (TryGetComponent<MonsterMoveV2>(out var monsterMove))
            monsterMove.enabled = false;
    }

    private void OnEnable()
    {
        if (monsterRisk != null)
            monsterRisk.RiskChanged += OnRiskChanged;
    }

    private void OnDisable()
    {
        if (monsterRisk != null)
            monsterRisk.RiskChanged -= OnRiskChanged;

        StopObservation();
    }

    private void Update()
    {
        var game = GameManager.Instance;
        if (!CanObserve(game))
        {
            StopObservation();
            return;
        }

        if (observationCts != null)
            return;

        observationCts = new CancellationTokenSource();
        ObserveAsync(game, observationCts).Forget();
    }

    private async UniTask ObserveAsync(GameManager game, CancellationTokenSource source)
    {
        var token = source.Token;
        var electrical = game.ElectricalManager;

        try
        {
            while (!token.IsCancellationRequested)
            {
                var interval = TimeSpan.FromSeconds(observationInterval);
                await UniTask.Delay(interval, cancellationToken: token);

                if (token.IsCancellationRequested || !CanObserve(game))
                    return;

                int drain = Mathf.Clamp(powerDrainPerTick, 0, Mathf.Max(0, electrical.CurrentEt));
                electrical.UseElectrical(drain);
                monsterRisk.SetRisk(Mathf.Min(FatalRisk, monsterRisk.Risk + riskPerTick));

                if (!hasKilledPlayer && energyPerTick > 0)
                    monsterEnergy.AddEnergy(energyPerTick);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        finally
        {
            if (ReferenceEquals(observationCts, source))
                observationCts = null;

            source.Dispose();
        }
    }

    private void StopObservation()
    {
        var source = observationCts;
        observationCts = null;
        source?.Cancel();
    }

    private bool CanObserve(GameManager game)
    {
        return !hasKilledPlayer && monsterRisk != null && monsterEnergy != null
            && game != null && game.IsGamePlaying && IsObserved();
    }

    private bool IsObserved()
    {
        if (cameraMove != null)
            return cameraMove.CurrentCameraIndex == observationCamera - 1;

        return cameraDetector != null && Camera.main != null
            && cameraDetector.IsInCameraRange(transform.position);
    }

    private void OnRiskChanged(int risk)
    {
        if (risk >= FatalRisk)
            MonsterPattern();
    }

    public void MonsterPattern()
    {
        KillPlayer();
    }

    public void KillPlayer()
    {
        var game = GameManager.Instance;
        if (hasKilledPlayer || game == null)
            return;

        hasKilledPlayer = true;
        StopObservation();
        game.StopGame();
        if (deadClip != null && game.MonsterDeadPlayer != null)
            game.MonsterDeadPlayer.ShowVideo(deadClip);
        else
            SceneManager.LoadScene("PlayerDeadScene");
    }
}
