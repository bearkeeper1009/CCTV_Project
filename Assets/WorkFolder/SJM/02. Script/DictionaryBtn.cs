using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using WorkFolder.BK._00_Script;

public class DictionaryBtn : MonoBehaviour
{
    private Tween scaleTween;
    [SerializeField] private TextMeshProUGUI _enemyNum;
    [SerializeField] private TextMeshProUGUI _enemyDesc;
    [SerializeField] private TextMeshProUGUI _enemyStatText; 
    [SerializeField] private GameObject _dictionary001;
    [SerializeField] private Image _enemyImage;
    [SerializeField] private TextMeshProUGUI _enemyName;
    private bool isEnable = false;
    [SerializeField] private float duration;

    public event System.Action Closed;

    [Header("Enemy SO")]
    [SerializeField] private List<MonsterData> monsterDataList;

    [Header("관측 기록")]
    [SerializeField] private TextMeshProUGUI archiveBehaviorHeading;
    [SerializeField] private RectTransform archiveGimmickSection;
    [SerializeField] private RectTransform archiveAppearanceSection;
    [SerializeField] private TextMeshProUGUI archiveAppearanceText;
    [SerializeField] private ObservationRecord[] archiveRecords;

    private Vector2 archiveAppearancePosition;

    [System.Serializable]
    private class ObservationRecord
    {
        public string behaviorHeading;
        [TextArea(2, 4)] public string behavior;
        [TextArea(2, 4)] public string gimmick;
        [TextArea(2, 4)] public string appearance;
    }

    private void Awake()
    {
        transform.localScale = Vector3.zero;
        if (archiveAppearanceSection != null)
            archiveAppearancePosition = archiveAppearanceSection.anchoredPosition;
    }

    private void Start()
    {
        Dictionary002();
    }

    public void DictionaryOpen()
    {
        if (isEnable)
        {
            DictionaryClose();
            return;
        }

        scaleTween?.Kill();
        scaleTween = transform.DOScale(0.63f, duration);
        isEnable = true;
    }

    public void SetPlayerEntryVisible(bool visible)
    {
        _dictionary001.SetActive(visible);
    }

    private void ShowMonsterByIndex(int index)
    {
        if (monsterDataList == null || monsterDataList.Count <= index || monsterDataList[index] == null)
        {
            _enemyNum.text = $"관측체 0{index + 1} - 정보 없음";
            if (_enemyName != null) _enemyName.text = "알수없음";
            if (archiveAppearanceText != null)
                UpdateArchiveText(-1);
            else
            {
                if (_enemyDesc != null) _enemyDesc.text = "데이터가 없습니다.";
                if (_enemyStatText != null) _enemyStatText.text = "";
            }
            return;
        }
        
        MonsterData data = monsterDataList[index];

        _enemyNum.text = $"관측체 {data.monsterID:D3} ";
        _enemyName.text = data.monsterName;

        if (archiveAppearanceText != null)
        {
            UpdateArchiveText(index);
        }
        else
        {
            if (_enemyDesc != null && data.monsterIntroduction != null && data.monsterIntroduction.Length > 0)
                _enemyDesc.text = data.monsterIntroduction[0];

            if (_enemyStatText != null)
            {
                _enemyStatText.text = $"획득한 에너지              {data.getEnergy}\n" +
                                      $"위험도              {data.getRisk} / 100\n\n\n\n" +
                                      $"에너지                  +{data.energyDelayTime}/회\n" +
                                      $"위험도 딜레이            {data.riskDelayTime}초";
            }
        }

        if (_enemyImage != null)
        {
            _enemyImage.sprite = data.monsterSprite;
        }
    }

    private void UpdateArchiveText(int index)
    {
        var record = archiveRecords != null && index >= 0 && index < archiveRecords.Length
            ? archiveRecords[index]
            : null;
        bool hasGimmick = !string.IsNullOrEmpty(record?.gimmick);

        archiveBehaviorHeading.text = string.IsNullOrEmpty(record?.behaviorHeading)
            ? "위험도 최대 시 행동"
            : record.behaviorHeading;
        _enemyDesc.text = record?.behavior ?? "데이터가 없습니다.";
        _enemyStatText.text = record?.gimmick ?? string.Empty;
        archiveGimmickSection.gameObject.SetActive(hasGimmick);
        archiveAppearanceText.text = record?.appearance ?? string.Empty;
        archiveAppearanceSection.anchoredPosition = hasGimmick
            ? archiveAppearancePosition
            : archiveGimmickSection.anchoredPosition;
    }

    public void Dictionary001()
    {
        ShowMonsterByIndex(0);
    }
    
    public void Dictionary002()
    {
        ShowMonsterByIndex(1);
    }
    
    public void Dictionary003()
    {
        ShowMonsterByIndex(2);
    }
    public void Dictionary004()
    {
        ShowMonsterByIndex(3);
    }
    public void Dictionary005()
    {
        ShowMonsterByIndex(4);
    }
    public void Dictionary006()
    {
        ShowMonsterByIndex(5);
    }
    public void Dictionary007()
    {
        ShowMonsterByIndex(6);
    }
    public void Dictionary008()
    {
        ShowMonsterByIndex(7);
    }
    public void Dictionary009()
    {
        ShowMonsterByIndex(8);
    }
    public void DictionaryClose()
    {
        if (!isEnable)
            return;

        scaleTween?.Kill();
        scaleTween = transform.DOScale(Vector3.zero, duration).OnComplete(() => Closed?.Invoke());
        isEnable = false;
    }

    private void OnDestroy()
    {
        scaleTween?.Kill();
    }
}
