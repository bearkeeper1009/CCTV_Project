using UnityEngine;

namespace WorkFolder.BK._00_Script
{
    [CreateAssetMenu(fileName = "MonsterData", menuName = "Monster/MonsterData")]
    public class MonsterData : ScriptableObject
    {
        [Tooltip("몬스터ID")]public int monsterID = 0;
        [Tooltip("몬스터 이름")]public string monsterName = "테스트용";
        [Tooltip("몬스터 설명\n도감 UI용")] [TextArea]public string[] monsterIntroduction;
        [Tooltip("얻는 에너지의 양\n관측도이고 도감 UI해금 및 안전수칙 작성에 필요함")]public int getEnergy;
        [Tooltip("몬스터의 위험도\n이게 최종으로 올라가면 플레이어한테 다가옴")]public int getRisk;
        [Tooltip("에너지 딜레이 시간\n에너지 몇 초마다 얻을 지")]public int energyDelayTime;
        [Tooltip("위험도 시간\n위험도 몇 초마다 얻을 지")]public int riskDelayTime;
        [Tooltip("몬스터의 이미지 \n인게임 스프라이트 하고 도감UI")]public Sprite monsterSprite;
    }
}
