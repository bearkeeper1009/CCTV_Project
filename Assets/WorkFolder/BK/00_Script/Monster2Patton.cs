using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace WorkFolder.BK._00_Script
{
    public class Monster2Patton : MonoBehaviour, IMonster
    {
        private Vector2 moveDir;
        private Rigidbody2D rigid;
        [SerializeField] private float speed = 10f;

        private Vector2 minLimit;
        private Vector2 maxLimit;
        private Vector2 currentPos;
        private void Awake()
        {
            rigid = GetComponent<Rigidbody2D>();
        }
        private void Start()
        {
            minLimit = Camera.main.ViewportToWorldPoint(new Vector2(0, 0));
            maxLimit = Camera.main.ViewportToWorldPoint(new Vector2(1, 1));
        }

        private void Update()
        {
           MonsterPattern();
        }

        public void MonsterPattern()
        {
            moveDir = new Vector2(Random.Range(minLimit.x, maxLimit.x),Random.Range(minLimit.y, maxLimit.y));
            // gameObject.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360)); //회전 이긴한데 짜쳐
            rigid.linearVelocity = moveDir * speed;
            currentPos.x = Mathf.Clamp(transform.position.x, minLimit.x, maxLimit.x);
            currentPos.y = Mathf.Clamp(transform.position.y, minLimit.y, maxLimit.y);
            transform.position = currentPos;
        }

        public void KillPlayer()
        {
            throw new NotImplementedException();
        }
    }
    }   

