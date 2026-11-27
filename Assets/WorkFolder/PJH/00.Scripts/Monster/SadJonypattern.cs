using UnityEngine;
using WorkFolder.BK._00_Script;
using WorkFolder.PJH._00.Scripts;

public class SadJonypattern : MonoBehaviour, IMonster
{
    [SerializeField] private float patternTime = 8f;

    private BK_MonsterGetRisk monsterRisk;
    private BK_MonsterDetecidInCamera cameraDetector;
    private SpriteRenderer jony;
    private float currentTime;

    public bool IsPatternAndHide { get; private set; }

    private void Awake()
    {
        monsterRisk = GetComponent<BK_MonsterGetRisk>();
        cameraDetector = GetComponent<BK_MonsterDetecidInCamera>();
        jony = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        bool isNightVisionOn = GameManager.Instance.CameraManager.IsNightVisionON;

        MonsterPattern();
        ReleasePattern(isNightVisionOn);

        jony.enabled = !IsPatternAndHide || isNightVisionOn;
    }

    public void MonsterPattern()
    {
        if (IsPatternAndHide || monsterRisk.Risk < 100)
            return;

        IsPatternAndHide = true;
    }

    private void ReleasePattern(bool isNightVisionOn)
    {
        bool isObserving = IsPatternAndHide
                           && isNightVisionOn
                           && cameraDetector.IsInCameraRange(transform.position);

        if (!isObserving)
        {
            currentTime = 0f;
            return;
        }

        currentTime += Time.deltaTime;

        if (currentTime < patternTime)
            return;

        IsPatternAndHide = false;
        currentTime = 0f;
        monsterRisk.SetRisk(0);
    }
}