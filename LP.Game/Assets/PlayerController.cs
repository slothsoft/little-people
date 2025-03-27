using UnityEngine;

namespace LP.Game
{
    public class PlayerController : MonoBehaviour {
        public float movementSpeed = 2f;
        private Rigidbody2D _rigidbody;
        
        void Start()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        
        }

        void Update()
        {
            var movementDirection = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            movementDirection.Normalize();
            _rigidbody.linearVelocity = movementDirection * movementSpeed;
        }
    }
}
