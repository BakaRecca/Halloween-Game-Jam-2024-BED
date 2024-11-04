using System;
using UnityEngine;

namespace SaturdaySimulator
{
    public class PlatformerController2D : MonoBehaviour
    {
        private Rigidbody2D _body;
        
        [Header("Movement")]
        [SerializeField] private Vector2 _direction;
        [SerializeField] private Vector2 _velocity;
        [SerializeField] private float _maxSpeed = 5f;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
        }

        public void HorizontalMovement(float inputX)
        {
            
            _direction.x = inputX;
            _velocity.x = _direction.x * _maxSpeed;
            
            _body.linearVelocity = _velocity;
        }
    }
}
