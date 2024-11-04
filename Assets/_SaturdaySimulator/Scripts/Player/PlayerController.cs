using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SaturdaySimulator
{
    public class PlayerController : MonoBehaviour
    {
        // [SerializeField] private PlatformerController2D _controller;
        private CharacterController2D _controller;
        
        [SerializeField] private Vector2 _movementInput;

        [SerializeField] private PlayerState _currentState;
        
        [Header("Input")]
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _jumpAction;

        private enum PlayerState
        {
            Idle,
            Moving,
            Jumping
        }

        private void Awake()
        {
            _controller = GetComponent<CharacterController2D>();
        }

        private void OnEnable()
        {
            _moveAction.ToInputAction().Enable();
            _jumpAction.ToInputAction().Enable();
            
            // _moveAction.action.performed += OnMove;
            // _moveAction.action.canceled += OnMove;
            
            _moveAction.ToInputAction().performed += OnMove;
            _moveAction.ToInputAction().canceled += OnMove;
            
            // _jumpAction.action.performed += OnJump;
            // _jumpAction.action.canceled += OnJump;
            
            _jumpAction.ToInputAction().performed += OnJump;
            _jumpAction.ToInputAction().canceled += OnJump;
        }
        
        private void OnDisable()
        {
            _moveAction.ToInputAction().Disable();
            _jumpAction.ToInputAction().Disable();
            
            _moveAction.action.performed -= OnMove;
            _moveAction.action.canceled -= OnMove;
            
            _jumpAction.action.performed -= OnJump;
            _jumpAction.action.canceled -= OnJump;
        }

        private void OnMove(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
            {
                _movementInput.x = Mathf.Sign(ctx.ReadValue<Vector2>().x);
                // Debug.Log($"Move Performed: {ctx.ReadValue<Vector2>()}");
            }
            else if (ctx.canceled)
            {
                _movementInput.x = 0f;
                // Debug.Log($"Move Canceled: {ctx.ReadValue<Vector2>()}");
            }

            // _movementInput.x = ctx.ReadValue<Vector2>().x;
        }

        private void OnJump(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
            {
                _controller.Jump();
                // Debug.Log($"Jump Pressed: {ctx.ReadValueAsButton()}");
            }
            else if (ctx.canceled)
            {
                _controller.JumpDecrease();
                // Debug.Log($"Jump Canceled: {ctx.ReadValueAsButton()}");
            }
        }

        private void Update()
        {
            switch (_currentState)
            {
                case PlayerState.Idle:
                    break;
                case PlayerState.Moving:
                    break;
                case PlayerState.Jumping:
                    break;
            }
            
            _controller.SetDirectionX((int)_movementInput.x);
        }

        // private void FixedUpdate()
        // {
        //     // _controller.HorizontalMovement(_movementInput.x);
        // }
    }
}
