using UnityEngine;
using UnityEngine.InputSystem;

namespace  Tilemap
{
    public class AgentMovement : MonoBehaviour
    {
        private Vector2 _moveDir;
        private Rigidbody2D _rigid;
        [SerializeField] private float _speed = 7f;

    
        private void Awake()
        {
            _rigid = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            _rigid.linearVelocity = _moveDir * _speed;
        }

        public void OnMove(InputValue value)
        { 
            _moveDir = value.Get<Vector2>(); 
        }
    }

}
