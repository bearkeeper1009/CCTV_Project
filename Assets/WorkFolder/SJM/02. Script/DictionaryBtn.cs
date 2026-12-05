using System;
using UnityEngine;
using UnityEngine.Serialization;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using WorkFolder.BK._00_Script;

public class DictionaryBtn : MonoBehaviour
{
    private Sequence _sqn;
    [SerializeField] private TextMeshProUGUI _enemyNum;
    [SerializeField] private TextMeshProUGUI _enemyDesc;
    [SerializeField] private TextMeshProUGUI _enemyStatText; 
    [SerializeField] private GameObject _dictionary001;
    [SerializeField] private Image _enemyImage;
    [SerializeField] private TextMeshProUGUI _enemyName;
    private bool isEnable = false;
    [SerializeField] private float duration;

    [Header("Enemy SO")]
    [SerializeField] private List<MonsterData> monsterDataList;

    private void Awake()
    {
        transform.DOScale(new Vector3(0f, 0f, 0f), 0.00001f);  
    }

    private void Start()
    {
        DictionaryClose();
        Dictionary002();
    }

    public void DictionaryOpen()
    {
        _sqn = DOTween.Sequence();
        if (isEnable == false)
        {  
            transform.DOScale(new Vector3(0.63f, 0.63f, 0.63f), duration);  
            isEnable = true;
        }
        else
        {
            transform.DOScale(new Vector3(0, 0, 0), duration);  
            isEnable = false;
        }
    }

    private void ShowMonsterByIndex(int index)
    {
        if (monsterDataList == null || monsterDataList.Count <= index || monsterDataList[index] == null)
        {
            _enemyNum.text = $"관측체 0{index + 1} - 정보 없음";
            if (_enemyDesc != null) _enemyDesc.text = "데이터가 없습니다.";
            if (_enemyName != null) _enemyName.text = "알수없음";
            if (_enemyStatText != null) _enemyStatText.text = "";
            return;
        }
        
        MonsterData data = monsterDataList[index];

        _enemyNum.text = $"관측체 {data.monsterID:D3} ";
        _enemyName.text = data.monsterName;

        if (_enemyDesc != null && data.monsterIntroduction != null && data.monsterIntroduction.Length > 0)
        {
            _enemyDesc.text = data.monsterIntroduction[0];
        }

       
        if (_enemyStatText != null)
        {
            _enemyStatText.text = $"획득한 에너지              {data.getEnergy}\n" +
                                  $"위험도              {data.getRisk} / 100\n\n\n\n" +
                                  $"에너지                  +{data.energyDelayTime}/회\n" +
                                  $"위험도 딜레이            {data.riskDelayTime}초";
        }

        if (_enemyImage != null)
        {
            _enemyImage.sprite = data.monsterSprite;
        }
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
        transform.DOScale(new Vector3(0, 0, 0), duration);
        isEnable = false;
    }
}