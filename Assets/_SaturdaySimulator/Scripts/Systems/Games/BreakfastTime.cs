using Baka.Utilities;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Vector2 = UnityEngine.Vector2;

namespace SaturdaySimulator
{
    public class BreakfastTime : MonoBehaviour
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

            for (int i = 0; i < _maxChannels; i++)
            {
                _channels[i] = i;
            }
            
            _channels.Shuffle();
            
            for (int i = 0; i < _maxChannels; i++)
            {
                if (_channels[i] == (int)ChannelType.Cartoon)
                {
                    _cartoonIndex = i;

                    return;
                }
            }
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
                // Stop playing (Input)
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

        #region Logic

        private enum ChannelType
        {
            Test,
            Static,
            Ad,
            News,
            Cartoon
        }

        private int _maxChannels = 5;
        [SerializeField, ReadOnly] private int _cartoonIndex;
        [SerializeField, ReadOnly] private int _currentWatchingChannel;
        [SerializeField, ReadOnly] private int _watchIndex;
        [SerializeField, ReadOnly] private ChannelType _currentChannelType;

        [SerializeField] private float _minSwitchTime;
        [SerializeField] private float _maxSwitchTime;

        [SerializeField, ReadOnly] private float _switchTime;

        [SerializeField, ReadOnly] private int[] _channels;
        
        private int GetNewCartoonChannel()
        {
            int cartoonIndex;
            
            do
            {
                cartoonIndex = Random.Range(0, _maxChannels-1);
            } while(cartoonIndex == _cartoonIndex || cartoonIndex == _watchIndex);

            return cartoonIndex;
        }

        private float NewSwitchTime() => Random.Range(_minSwitchTime, _maxSwitchTime);

        private float SWITCH_TIME_STAMP;
        private float NEXT_SWITCH_TIME;
        private float CURRENT_TIME => Time.time;
        private bool IsTimeToSwitch => SWITCH_TIME_STAMP + NEXT_SWITCH_TIME - CURRENT_TIME <= 0f;

        private void CheckSwitchTime()
        {
            if (!IsTimeToSwitch) 
                return;

            SWITCH_TIME_STAMP = CURRENT_TIME;
            NEXT_SWITCH_TIME = NewSwitchTime();
            
            SwitchCartoon();
            
            // if (Time.time )
            /*
             * TID
             * TID + Duration
             * SWITCH_TIME_STAMP + NEXT_SWITCH_TIME - CURRENT_TIME(Time.time) <= 0f;
             */
        }
        
        [ContextMenu("Cartoon Switch")]
        public void SwitchCartoon()
        {
            int prevCartoonChannel = _cartoonIndex;
            _cartoonIndex = GetNewCartoonChannel();
         
            Debug.Log($"Switching cartoon - prevIndex: {prevCartoonChannel}, newIndex: {_cartoonIndex}");
            
            _channels.Swap(prevCartoonChannel, _cartoonIndex);
        }
        
        private void ChangeTVChannel()
        {
            _remoteAnimator.SetTrigger(PressedTriggerIndex);
            _watchIndex = (_watchIndex + 1) % _maxChannels;
            // _currentWatchingChannel = (_currentWatchingChannel + 1) % _maxChannels;
            
            // // Show channel
            // _tvAnimator.SetInteger(TVChannelIndex, _currentWatchingChannel);
        }

        [SerializeField] private float _happyIncreasedValue = 1f;
        [SerializeField] private float _happyDecreasedValue = 0.25f;

        private void UpdateMeter()
        {
            if (_watchIndex == _cartoonIndex)
            {
                Debug.Log($"CARTOON!: {(ChannelType)_watchIndex} {_cartoonIndex}, _currentWatchingChannelIndex: {_watchIndex}");
                _satisfactionValue += _happyIncreasedValue * Time.deltaTime;
                // Debug.Break();
            }
            else
            {
                _satisfactionValue -= _happyDecreasedValue * Time.deltaTime;
            }
            
            _satisfactionValue = Mathf.Clamp(_satisfactionValue, 0f, 100f);
        }

        private void GameLoop()
        {
            if (Input.GetKeyDown(KeyCode.C))
                SwitchCartoon();
            
            CheckSwitchTime();
            UpdateMeter();
            
            // Show channel
            _tvAnimator.SetInteger(TVChannelIndex, _channels[_watchIndex]);
            _currentWatchingChannel = _channels[_watchIndex];
            _currentChannelType = (ChannelType)_currentWatchingChannel;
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
            //
            // PlayerSave.BonusCoins = _coinsCollected;
            //
            Locator.Game.ChangeState(GameManager.GameState.Result);
        }

        #endregion
    }
}