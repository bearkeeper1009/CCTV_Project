using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using WorkFolder.PJH._00.Scripts;
using WorkFolder.PJH._00.Scripts.Camera;
using Random = UnityEngine.Random;

namespace WorkFolder.BK._00_Script
{
    public class Monster3Pattern : MonoBehaviour,IMonster
    {
     [SerializeField]private Button[]  buttons;
     [SerializeField]private CameraMove _cameraMove;
     private BK_MonsterGetRisk _risk;
     private MonsterMoveV2 _monsterMove;
     private bool onPatton = false;
     private Action OnPattern;
     [SerializeField] private VideoClip clip;
     

     private bool onOffFu;//내가 왜 이걸 하고 있더라 힘들다

     public float timer;
     

     private void Awake()
     {
         _risk = GetComponent<BK_MonsterGetRisk>();
         _monsterMove = GetComponent<MonsterMoveV2>();
     }

     private void OnEnable()
     {
         OnPattern += MonsterPattern;
         _monsterMove.OnDead += KillPlayer;
     }
     
     private void Update()
     {
         if (_risk.Risk >= 100)
         {
             OnPattern.Invoke();
             _risk.SetRisk(0);
             onOffFu = true;
             return;
         }

         if (onOffFu)
         { 
             timer += Time.deltaTime;   
         }
         if (timer >= 30)
         {
             foreach (Button button in buttons)
             {
                 button.onClick.RemoveListener(Test);
             }
             _risk.SetRisk(0);
             timer = 0;
             onOffFu = false;
         }
     }
     private void OnDisable()
     {
         OnPattern -= MonsterPattern;
         _monsterMove.OnDead -= KillPlayer;
     }


     public void MonsterPattern()
     {
            foreach (Button button in buttons)
            {
                button.onClick.AddListener(Test);
            }
     }

     public void KillPlayer()
     {
         GameManager.Instance.MonsterDeadPlayer.ShowVideo(clip);
     }

     public void Test()
     {
         _cameraMove.SwichCamera(Random.Range(0, buttons.Length));
        
     }
    }
}