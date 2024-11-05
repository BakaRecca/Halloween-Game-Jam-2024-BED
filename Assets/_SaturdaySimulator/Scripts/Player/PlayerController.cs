using Baka.Audio;
using Baka.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SaturdaySimulator
{
    [SelectionBase]
    public class PlayerController : MonoBehaviour
    {
        #region Variables
        
        [Header("Sound")]
        [SerializeField] private AudioData _jumpSound;
        
        [Header("Input")]
        [SerializeField] private InputActionReference _moveActionRef;
        [SerializeField] private InputActionReference _jumpActionRef;
        
        private InputAction _moveAction;
        private InputAction _jumpAction;
        
        private PlatformerController2D _controller;
        private AudioSource[] _audioSources;
        private Animator _animator;
        private FootstepController _footstepController;

        private readonly int IdleAnim = Animator.StringToHash("Idle");
        private readonly int RunAnim = Animator.StringToHash("Run");
        private readonly int JumpAnim = Animator.StringToHash("Jump");
        
        private const float StickDeadzoneMin = 0.5f;
        
        [SerializeField, ReadOnly] private Vector2 _movementInput;
        [SerializeField, ReadOnly] private PlayerState _currentState;

        private enum PlayerState
        {
            Idle,
            Run,
            Jumping
        }
        
        #endregion

        #region Unity Event Functions

        private void Awake()
        {
            _controller = GetComponent<PlatformerController2D>();
            _animator = GetComponentInChildren<Animator>();
            _footstepController = GetComponentInChildren<FootstepController>();

            _moveAction = _moveActionRef.ToInputAction();
            _jumpAction = _jumpActionRef.ToInputAction();

            SetupAudio();
            
            GameManager.Instance.StateChanged += OnGameStateChanged;
        }

        private void Start()
        {
            _footstepController.SetAudioSources(_audioSources);
        }

        private void OnDestroy()
        {
            GameManager.Instance.StateChanged -= OnGameStateChanged;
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
            _controller.Landed += OnLanded;
            
            _controller.enabled = true;
            if (_controller.Collider2D != null)
                _controller.Collider2D.enabled = true;
            if (_controller.Body2D != null)
                _controller.Body2D.simulated = true;
        }

        private void OnDisable()
        {
            _moveAction.Disable();
            _jumpAction.Disable();
            
            _moveAction.performed -= OnMove;
            _moveAction.canceled -= OnMove;
            
            _jumpAction.performed -= OnJump;
            _jumpAction.canceled -= OnJump;
            
            _controller.Jumped -= OnJumped;
            _controller.Landed -= OnLanded;
            
            _controller.enabled = false;
            _controller.Collider2D.enabled = false;
            _controller.Body2D.simulated = false;
        }
        
        private void Update()
        {
            if (GameManager.Instance?.CurrentState != GameManager.GameState.Playing)
                return;
            
            _currentState = GetState();
            UpdateState();
            
            _controller.SetDirectionX((int)_movementInput.x);
        }
        
        #endregion

        #region Logic
        
        private PlayerState GetState()
        {
            if (!_controller.OnGround)
            {
                if (_currentState != PlayerState.Jumping) // Enter
                {
                    // Debug.Log($"Entered {PlayerState.Jumping}");
                    PlayAnimation(JumpAnim);
                }
                    
                return PlayerState.Jumping;
            }

            if (Mathf.Abs(_controller.CurrentVelocity.x) > PlatformerController2D.MovementThreshold)
            {
                if (_currentState != PlayerState.Run) // Enter
                {
                    // Debug.Log($"Entered {PlayerState.Run}, speed: {Mathf.Abs(_controller.CurrentVelocity.x)}");
                    PlayAnimation(RunAnim);
                }
                
                return PlayerState.Run;
            }

            if (_currentState != PlayerState.Idle) // Enter
            {
                // Debug.Log($"Entered {PlayerState.Idle}, speed: {Mathf.Abs(_controller.CurrentVelocity.x)}");
                PlayAnimation(IdleAnim);
            }
            
            return PlayerState.Idle;
        }

        private void UpdateState()
        {
            switch (_currentState)
            {
                case PlayerState.Idle:
                    break;
                case PlayerState.Run:
                    break;
                case PlayerState.Jumping:
                    break;
            }
        }
        
        private void OnGameStateChanged(GameManager.GameState gameState)
        {
            if (gameState != GameManager.GameState.Playing)
            {
                OnDisable();
            }
            else
            {
                OnEnable();
            }
        }

        #endregion

        #region Animation

        private void PlayAnimation(int stateHashName) => _animator.CrossFade(stateHashName, 0, 0);

        #endregion
        
        #region Input
        
        private void OnMove(InputAction.CallbackContext ctx)
        {
            var xInput = ctx.ReadValue<Vector2>().x;
            
            _movementInput.x = Mathf.Abs(xInput) > StickDeadzoneMin ? Mathf.Sign(xInput) : 0f;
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
        
        private void OnJumped()
        {
            _currentState = PlayerState.Jumping;
            
            PlaySound(_jumpSound);
        }

        private void OnLanded()
        {
            var box = _controller.Collider2D;
            
            var hit = Physics2D.BoxCast(box.bounds.center, box.size, 0f, Vector2.down, _controller.GroundCheckDistance, _controller.GroundMask);
            
            if (hit)
            {
                _footstepController.Tag = hit.collider.tag;
                _footstepController.PlayLand();
            }
        }
        
        #endregion

        #region Sound

        private const int MaxAudioSources = 8;
        
        private void SetupAudio()
        {
            var o = new GameObject("Audio");
            o.transform.SetParent(transform);
            o.transform.localPosition = Vector3.zero;
            
            _audioSources = new AudioSource[MaxAudioSources];

            for (int i = 0; i < MaxAudioSources; i++)
            {
                var source = Instantiate(AudioController.Instance.SFXSourcePrefab, o.transform);
                source.transform.localPosition = Vector3.zero;
                source.name = $"Channel_{i}";
                _audioSources[i] = source;
            }
        }
        
        private void PlaySound(AudioData audioData) => AudioHelper.PlaySound(audioData, _audioSources);

        #endregion
    }
}
