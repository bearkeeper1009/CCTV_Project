using UnityEngine;

namespace WorkFolder.PJH.SO
{
    [CreateAssetMenu(fileName = "GimmickSO", menuName = "PJH", order = 0)]
    public class GimmickDataSO : ScriptableObject
    {
        public Sprite mapSprite;
        public string camNumber;
        [TextArea(2, 4)] public string gimmickDescription;
    }
}