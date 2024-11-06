using System;
using Baka.Utilities;
using UnityEngine;

namespace SaturdaySimulator
{
    public class PlatformerController2D : MonoBehaviour
    {
        #region Variables
    
        [SerializeField] private int _directionX = 1;       // Our moving direction
    
        [Header("Speed")]
        [SerializeField] private float _maxSpeed = 3;      // Max speed in units per second
        [SerializeField] private float _acceleration = 30; // How fast we accelerate
        [SerializeField] private float _deceleration = 5;  // How fast we decelerate
    
        [SerializeField] private float _accelerateTime = 0.2f;  // How fast we will reach max speed
        [SerializeField] private float _decelerateTime = 0.15f; // How fast we will reach 0 speed
    
        [SerializeField] private Vector2 _velocity;     // Our current velocity
        public Vector2 CurrentVelocity => _velocity;
    
        [Header("Jump")]
        [SerializeField] private int _maxJumps = 2;                 // Max amount of jumps
        [SerializeField] private float _jumpPower = 17.5f;          // How strong our jump is
        [SerializeField] private float _gravityUp = 4f;             // Gravity scale while moving upwards
        [SerializeField] private float _gravityDown = 5f;           // Gravity scale while moving downwards
        [SerializeField] private LayerMask _groundMask;             // Our grounded LayerMask
        [SerializeField] private float _groundCheckDistance = 0.1f; // Physics Cast distance amount
        [SerializeField] private float _coyoteTime = 0.2f;
        [SerializeField] private float _jumpBufferTime = 0.2f;
        private float _coyoteTimeCounter;
        private float _jumpBufferCounter;
    
        public LayerMask GroundMask => _groundMask;
        public float GroundCheckDistance => _groundCheckDistance;
        
        public event Action Jumped;     // Invokes when jumped
        public event Action Landed;     // Invokes when landed

        public const float MovementThreshold = 0.001f;  // Threshold for minimum movement

        private Transform _transform;         // Cached reference to our Transform component

        public BoxCollider2D Collider2D { get; private set; }
        public Rigidbody2D Body2D { get; private set; }

        private int _currentJumps;              // How many times we jumped before touching ground

        public bool OnGround { get; private set; } = true; // Our flag to know if we're grounded

        #region Expression-Bodies
    
        public Vector2 Velocity => Body2D.linearVelocity;                    // Our current velocity from our physics body
    
        public bool IsMovingUpwards => Body2D.linearVelocity.y > MovementThreshold;
        public bool IsMovingDownwards => Body2D.linearVelocity.y < -MovementThreshold;
    
        public int MaxJumps => _maxJumps;

        #endregion
    
        #endregion

        #region Unity Event Functions

        private void Awake()
        {
            // Assign all our references
            _transform = GetComponent<Transform>();
            Body2D = GetComponent<Rigidbody2D>();
            Collider2D = GetComponent<BoxCollider2D>();
        
            CalculatePhysics();     // Calculate our initial physics variables

            Locator.Game.StateChanged += OnGameStateChanged;
        }

        private void OnDestroy()
        {
            Locator.Game.StateChanged -= OnGameStateChanged;
        }

        private void Update()
        {
            UpdateVelocity();   // Updates our moving velocity
        }
    
        private void FixedUpdate()
        {
            // Store the previous state of OnGround
            bool wasGrounded = OnGround;
        
            // Check and update state of OnGround
            OnGround = IsGrounded();

            // if (OnGround)
            //     ResetJumps();
        
            // Landed (Was not grounded previous state, but now is)
            // if (!wasGrounded && OnGround && Body2D.linearVelocityY < 0.01f)
            if (!wasGrounded && OnGround)
            {
                ResetJumps();
                
                Landed?.Invoke();
                // Debug.Log($"Landed: wasGrounded: {wasGrounded}, OnGround: {OnGround}, velocity.y: {_body2D.linearVelocityY}");
            }
            // Started Falling (Was grounded previous state, but now isn't)
            else if (wasGrounded && !OnGround && Body2D.linearVelocityY < 0.01f)
            {
                // Leaving this blank allows the character to still keep his jumps (coyote time)
                // Otherwise, you can remove them here
                // _currentJumps = _maxJumps;

                _coyoteTimeCounter = Time.unscaledTime;
            }

            GravityAdjust(); // Adjusts gravity
        }

        private void OnEnable()
        {
            Body2D.simulated = true;
            Collider2D.enabled = true;
        }

        private void OnDisable()
        {
            Body2D.simulated = false;
            Collider2D.enabled = false;
        }

        private void OnGameStateChanged(GameManager.GameState state)
        {
            enabled = state == GameManager.GameState.Playing;
        }

        #endregion

        #region Initialize

        private void CalculatePhysics()
        {
            // Calculates and sets our physics variables
            _acceleration = Utilities.SpeedOverTime(_maxSpeed, _accelerateTime);
            _deceleration = Utilities.SpeedOverTime(_maxSpeed, _decelerateTime);
        }

        #endregion

        #region Logic
    
        #region Horizontal
    
        private void UpdateVelocity()
        {
            // Sets our velocity equal to our Rigidbody2D's velocity
            _velocity = Body2D.linearVelocity;
        
            // Do we have a directionX that's not 0 or if it's 
            if (_directionX != 0)
            {
                // If we're moving opposite to our desired direction, double the amount of acceleration
                // (Brakes faster, for a snappier and less slippery movement feeling)
                var factor = _directionX < 0 == _velocity.x > 0 ? 2f : 1f;
            
                // Add acceleration to our velocity
                _velocity.x += _acceleration * _directionX * factor * Time.deltaTime;
            
                // Clamp our velocity so our speed never accelerate over its max speed
                _velocity.x = Mathf.Clamp(_velocity.x, -_maxSpeed, _maxSpeed);
            }
            else
            {
                // Mathf.Sign returns either a positive or negative value
                var directionX = Mathf.Sign(Body2D.linearVelocity.x);
            
                // Take our absolute velocity value and subtract deceleration from it
                _velocity.x = Mathf.Abs(_velocity.x) - _deceleration * Time.deltaTime;
            
                // Then clamp our value back to zero if we subtracted too much
                // We don't want to go in reverse
                _velocity.x = _velocity.x < 0 ? 0 : _velocity.x * directionX;
            }
        
            // Assign our newly calculated velocity back to our Rigidbody2D
            Body2D.linearVelocity = _velocity;
        }

        public void SetDirectionX(int directionX)
        {
            // Sets our directionX to our new value
            _directionX = directionX;

            // do we have a direction of zero?
            if (_directionX == 0)
                return;
        
            // Updates our facing direction
            // Change our transforms scale.x to flip it horizontally
            var scale = _transform.localScale;
            scale.x = _directionX;
            _transform.localScale = scale;
        }

        public void FlipDirection()
        {
            // Set our current directionX to the opposite
            SetDirectionX(-_directionX);
        }
    
        #endregion

        #region Vertical

        private bool CanCoyoteJump => _coyoteTimeCounter + _coyoteTime - Time.unscaledTime > 0f;
        private bool HasBufferedJump => _jumpBufferCounter + _jumpBufferTime - Time.unscaledTime > 0f;

        private bool AllowedToJump()
        {
            if (OnGround)
            {
                if (HasBufferedJump)
                    return true;
            }
            else
            {
                if (CanCoyoteJump)
                    return true;

                if (_currentJumps > 0 && _currentJumps < _maxJumps)
                    return true;
            }
            
            return false;
        }

        public void Jump()
        {
            if (!AllowedToJump())
                return;
        
            // Increment our current jumps counter
            _currentJumps++;
        
            // Apply jump force to our physics body
            // Applies a smaller amount jumping midair (Game feel)
            var velocity = Body2D.linearVelocity;
            velocity.y = _jumpPower * (_currentJumps > 1 ? 0.75f : 1f);
            Body2D.linearVelocity = velocity;
        
            // Inform our listeners that we have jumped
            Jumped?.Invoke();
        }

        public void JumpDecrease()
        {
            // We ignore all this if we're not moving upwards
            if (!IsMovingUpwards)
                return;
        
            // Cuts the upwards velocity with some fraction
            var velocity = Body2D.linearVelocity;
            velocity.y *= 0.25f;
            Body2D.linearVelocity = velocity;
        }

        private bool IsGrounded()
        {
            // Check for ground with a boxcast
            return Physics2D.BoxCast(Collider2D.bounds.center, Collider2D.size, 0f, Vector2.down, _groundCheckDistance, _groundMask);
        }

        private void GravityAdjust()
        {
            // Changes our gravity scale according to if we're falling or moving upwards
            Body2D.gravityScale = Body2D.linearVelocity.y < 0 ? _gravityDown : _gravityUp;
        }

        public void ResetJumps()
        {
            // Reset current jumps to 0
            _currentJumps = 0;
            
            _coyoteTimeCounter = 0f;
        }

        public void SetJumpBuffer()
        {
            _jumpBufferCounter = Time.unscaledTime;
        }

        #endregion
    
        #endregion
    }
}