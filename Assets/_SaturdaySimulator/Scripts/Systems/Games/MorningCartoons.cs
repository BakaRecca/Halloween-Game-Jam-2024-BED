using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Baka.Utilities;

namespace SaturdaySimulator
{
    public class MorningCartoons : MonoBehaviour
    {
        #region Variables
        
        [Header("UI")]
        [SerializeField] private Animator _satisfactionAnimator;
        private static readonly int HappyIndex = Animator.StringToHash("Happy");
        [SerializeField] private float _minHappyPosition = -4f;
        [SerializeField] private float _maxHappyPosition = 140f;
        [SerializeField, Range(0f, 100f)] private float _satisfactionValue;
        [SerializeField] private Image _fillMeter;
        private RectTransform _faceTransform;
        
        [Header("Player")]
        [SerializeField] private Animator _remoteAnimator;
        private static readonly int PressedTriggerIndex = Animator.StringToHash("Pressed");
        [SerializeField] private InputActionReference _remoteActionReference;
        private InputAction _remoteAction;
        
        [Header("TV")]
        [SerializeField] private Animator _tvAnimator;
        private static readonly int TVChannelIndex = Animator.StringToHash("Channel");

        private const int _maxChannels = 5;
        [SerializeField, ReadOnly] private int[] _channels;
        [SerializeField, ReadOnly] private int _watchIndex;
        [SerializeField, ReadOnly] private int _cartoonIndex;
        
        [Header("Settings")]
        [SerializeField] private float _minSwitchTime = 2f;
        [SerializeField] private float _maxSwitchTime = 4f;
        [SerializeField] private float _happyIncreasedValue = 10f;
        [SerializeField] private float _happyDecreasedValue = 2.5f;

        private float _switchTime;
        
        [Header("DEBUG")]
        [SerializeField, ReadOnly] private int _currentWatchingChannelIndex;
        [SerializeField, ReadOnly] private ChannelType _currentChannelType;
        
        private enum ChannelType
        {
            Test,
            Static,
            Ad,
            News,
            Cartoon
        }
        
        #endregion


        #region Unity Event Functions
        
        private void Awake()
        {
            _faceTransform = _satisfactionAnimator.GetComponent<RectTransform>();
            
            _remoteAction = _remoteActionReference.ToInputAction();
        }

        private void Start()
        {
            Locator.Game.StateChanged += OnGameStateChanged;

            _channels = new int[_maxChannels];

            SetupTVChannels();
        }

        private void OnDestroy()
        {
            Locator.Game.StateChanged -= OnGameStateChanged;
            
            _remoteAction.performed -= OnRemoteAction;
            _remoteAction.Disable();
        }

        public void Update()
        {
            GameLoop();
            UpdateUI();
            CheckWinConditions();
        }
        
        #endregion

        #region Events
        
        private void OnGameStateChanged(GameManager.GameState state)
        {
            if (state != GameManager.GameState.Playing)
            {
                _remoteAction.performed -= OnRemoteAction;
                _remoteAction.Disable();
                enabled = false;
                return;
            }
            
            _remoteAction.performed -= OnRemoteAction;
            _remoteAction.performed += OnRemoteAction;
            _remoteAction.Enable();
            enabled = true;
        }

        private void OnRemoteAction(InputAction.CallbackContext ctx)
        {
            ChangeTVChannel();
        }

        #endregion

        #region Initialize

        private void SetupTVChannels()
        {
            // Initialize TV-Channel ID's
            for (int i = 0; i < _maxChannels; i++)
                _channels[i] = i;
            
            _channels.Shuffle();
            
            // Find Cartoon Index
            for (int i = 0; i < _maxChannels; i++)
            {
                if (_channels[i] != (int)ChannelType.Cartoon)
                    continue;
                
                _cartoonIndex = i;
                return;
            }
        }

        #endregion
        
        #region Logic
        
        private void GameLoop()
        {
            if (Input.GetKeyDown(KeyCode.C))
                SwitchCartoon();
            
            CheckSwitchTime();
            UpdateMeter();
            UpdateTV();
        }

        #region Time Variables
        
        private float NewSwitchTime() => Random.Range(_minSwitchTime, _maxSwitchTime);

        private float SWITCH_TIME_STAMP;
        private float NEXT_SWITCH_TIME;
        private float CURRENT_TIME => Time.time;
        private bool IsTimeToSwitch => SWITCH_TIME_STAMP + NEXT_SWITCH_TIME - CURRENT_TIME <= 0f;
        
        #endregion

        private void CheckSwitchTime()
        {
            if (!IsTimeToSwitch) 
                return;

            SWITCH_TIME_STAMP = CURRENT_TIME;
            NEXT_SWITCH_TIME = NewSwitchTime();
            
            SwitchCartoon();
        }

        private void SwitchCartoon()
        {
            int prevCartoonChannel = _cartoonIndex;
            _cartoonIndex = GetNewCartoonChannel();
            
            _channels.Swap(prevCartoonChannel, _cartoonIndex);
        }
        
        private int GetNewCartoonChannel()
        {
            int cartoonIndex;
            
            do
            {
                cartoonIndex = Random.Range(0, _maxChannels-1);
            } while(cartoonIndex == _cartoonIndex || cartoonIndex == _watchIndex);

            return cartoonIndex;
        }
        
        private void UpdateMeter()
        {
            if (_watchIndex == _cartoonIndex)
                _satisfactionValue += _happyIncreasedValue * Time.deltaTime;
            else
                _satisfactionValue -= _happyDecreasedValue * Time.deltaTime;
            
            _satisfactionValue = Mathf.Clamp(_satisfactionValue, 0f, 100f);
        }

        private void UpdateTV()
        {
            _tvAnimator.SetInteger(TVChannelIndex, _channels[_watchIndex]);
            
            // DEBUG
            _currentWatchingChannelIndex = _channels[_watchIndex];
            _currentChannelType = (ChannelType)_currentWatchingChannelIndex;
        }
        
        private void ChangeTVChannel()
        {
            _remoteAnimator.SetTrigger(PressedTriggerIndex);
            _watchIndex = (_watchIndex + 1) % _maxChannels;
        }

        private void UpdateUI()
        {
            _satisfactionAnimator.SetInteger(HappyIndex, Mathf.FloorToInt(_satisfactionValue));
            _fillMeter.fillAmount = _satisfactionValue / 100f;

            float newY = Mathf.Lerp(_minHappyPosition, _maxHappyPosition, _satisfactionValue / 100f);
            
            _faceTransform.anchoredPosition = new Vector2(_faceTransform.anchoredPosition.x, newY);
        }
        
        private void CheckWinConditions()
        {
            if (_satisfactionValue < 100f)
                return;
            
            Locator.Game.ChangeState(GameManager.GameState.Result);
        }

        #endregion
    }
}