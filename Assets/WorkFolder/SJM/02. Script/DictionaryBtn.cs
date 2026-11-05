using System;
using UnityEngine;
using UnityEngine.Serialization;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class DictionaryBtn : MonoBehaviour
{
    private Sequence _sqn;
    [SerializeField] private TextMeshProUGUI _enemyNum;
    [SerializeField] private TextMeshProUGUI _enemyDesc;
    [SerializeField] private GameObject _dictionary001;
    private bool isEnable = false;
    [SerializeField] private float duration;

    [Header("Enemy SO")]
    [SerializeField] private List<MonsterData> monsterDataList;

    private void Awake()
    {
        transform.DOScale(new Vector3(0f, 0f, 0f), 0.00001f);  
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
            _enemyNum.text = $"관측체 0{index + 1}";
            if (_enemyDesc != null) _enemyDesc.text = "데이터가 없습니다.";
            return;
        }

        MonsterData data = monsterDataList[index];

        _enemyNum.text = $"관측체 {data.monsterID:D3}";

        if (_enemyDesc != null && data.monsterIntroduction != null && data.monsterIntroduction.Length > 0)
        {
            _enemyDesc.text = data.monsterIntroduction[0];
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

    public void DictionaryClose()
    {
        transform.DOScale(new Vector3(0, 0, 0), duration);
        isEnable = false;
    }
}