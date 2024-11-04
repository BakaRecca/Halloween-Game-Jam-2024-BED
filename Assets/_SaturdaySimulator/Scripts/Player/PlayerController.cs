using System.Threading.Tasks;
using Baka.Audio;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SaturdaySimulator
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private Vector2 _movementInput;
        [SerializeField] private PlayerState _currentState;
        
        [Header("Sound")]
        // [SerializeField] private AudioClip[] _footstepSounds;
        // [SerializeField] private AudioClip _jumpSound;
        // [SerializeField] private AudioClip _landSound;
        
        [SerializeField] private AudioData _footstepSound;
        [SerializeField] private AudioData _jumpSound;
        [SerializeField] private AudioData _landSound;
        
        [Header("Input")]
        [SerializeField] private InputActionReference _moveActionRef;
        [SerializeField] private InputActionReference _jumpActionRef;
        
        private InputAction _moveAction;
        private InputAction _jumpAction;
        
        private PlatformerController2D _controller;
        private AudioSource _audioSource;

        private enum PlayerState
        {
            Idle,
            Moving,
            Jumping
        }

        private void Awake()
        {
            _controller = GetComponent<PlatformerController2D>();
            _audioSource = GetComponent<AudioSource>();

            _moveAction = _moveActionRef.ToInputAction();
            _jumpAction = _jumpActionRef.ToInputAction();
        }

        private void OnEnable()
        {
            _moveAction.Enable();
            _jumpAction.Enable();
            
            _moveAction.performed += OnMove;
            _moveAction.canceled += OnMove;
            
            _jumpAction.performed += OnJump;
            _jumpAction.canceled += OnJump;

            _controller.Jumped += OnJumped;
            _controller.Landed += () => PlaySound(_landSound);
            
            // _controller.Jumped += () => AudioManager.PlaySound(_jumpSound, _audioSource);
            // _controller.Landed += () => AudioManager.PlaySound(_landSound, _audioSource);
            
            // _controller.Jumped += () => PlaySound(_jumpSound, RandomizedPitch(0.95f, 1.05f));
            // _controller.Landed += () => PlaySound(_landSound, RandomizedPitch(0.95f, 1.05f));
        }

        private void OnJumped()
        {
            _currentState = PlayerState.Jumping;
            
            PlaySound(_jumpSound);
        }

        private void OnDisable()
        {
            _moveAction.Disable();
            _jumpAction.Disable();
            
            _moveAction.performed -= OnMove;
            _moveAction.canceled -= OnMove;
            
            _jumpAction.performed -= OnJump;
            _jumpAction.canceled -= OnJump;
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
            CheckState();
            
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

        private const float FootstepDelayInSeconds = 0.3f;
        private float _footstepTimer = 0f;

        private void PlayFootstepSound()
        {
            _footstepTimer += Time.deltaTime;
            
            if (_footstepTimer >= FootstepDelayInSeconds)
            {
                _footstepTimer = 0f;
                PlaySound(_footstepSound);
            }
        }
        
        // private async void PlayFootstepAsync()
        // {
        //     float timer = FootstepDelayInSeconds / 2f;
        //     
        //     while (_currentState == PlayerState.Moving)
        //     {
        //         await Task.Yield();
        //
        //         timer -= Time.deltaTime;
        //
        //         if (!(timer <= 0f))
        //             continue;
        //         
        //         if (_currentState != PlayerState.Moving)
        //             break;
        //         
        //         // PlaySound(RandomizeFootstepSound(), RandomizedPitch());
        //         PlaySound(_footstepSound);
        //         timer = FootstepDelayInSeconds;
        //     }
        // }

        private void CheckState()
        {
            PlayerState previousState = _currentState;
            
            if (!_controller.OnGround)
                _currentState = PlayerState.Jumping;
            else if (Mathf.Abs(_controller.Velocity.x) > 0.1f)
            {
                if (previousState != PlayerState.Moving)
                {
                    // Debug.Log($"Player starts moving");
                    // PlayFootstepAsync();
                    _footstepTimer = 0f;
                }
                
                _currentState = PlayerState.Moving;
                PlayFootstepSound();
            }
            else
                _currentState = PlayerState.Idle;
        }

        private void PlaySound(AudioData audioData)
        {
            AudioHelper.PlaySound(audioData, _audioSource);
        }

        // private void PlaySound(AudioClip clip, float pitch = 1f)
        // {
        //     _audioSource.clip = clip;
        //     _audioSource.pitch = pitch;
        //     _audioSource.Play();
        // }
        //
        // private AudioClip RandomizeFootstepSound()
        // {
        //     var clip = _footstepSounds[Random.Range(0, _footstepSounds.Length)];
        //     return clip;
        // }
        //
        // private float RandomizedPitch(float min = 0.8f, float max = 1.2f)
        // {
        //     return Random.Range(min, max);
        // }
    }
}
