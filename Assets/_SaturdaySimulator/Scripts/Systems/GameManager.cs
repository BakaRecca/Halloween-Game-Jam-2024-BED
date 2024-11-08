using System;
using Baka.Utilities;
using DG.Tweening;
using UnityEngine;

namespace SaturdaySimulator
{
    public class GameManager : MonoBehaviour
    {
        private static GameManager _instance;
        
        [SerializeField] private bool _useTimeScale;
        
        public enum GameState
        {
            Intro,
            Playing,
            Menu,
            Result
        }
        
        [SerializeField] private GameState _currentState;

        public GameState CurrentState => _currentState;
        public event Action<GameState> StateChanged;

        [SerializeField, ReadOnly] private float _timer;
        public float Timer => _timer;
        public string TimeTextFormated => TimeSpan.FromSeconds(_timer).ToString(@"m\:ss\.ff");
        
        private GameState _validateState;

        private void OnValidate()
        {
            if (!Application.isPlaying)
                return;
            
            if (_validateState != _currentState)
                StateChanged?.Invoke(_validateState = _currentState);
        }

        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
            {
                Destroy(gameObject);
                return;
            }

            Locator.ProvideGame(this);
            
            StateChanged += OnStateChanged;
        }

        private void OnDestroy()
        {
            StateChanged -= OnStateChanged;
        }

        private void Start()
        {
            _validateState = _currentState;
            
            StateChanged?.Invoke(_currentState);
        }

        private void FixedUpdate()
        {
            UpdateState();
        }
        
        private void UpdateState()
        {
            // _currentState = GetState();
        
            switch (_currentState)
            {
                case GameState.Intro:
                    _timer = 0f;
                    break;
                case GameState.Playing:
                    _timer += Time.deltaTime;
                    break;
                case GameState.Menu:
                    break;
                case GameState.Result:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        // private GameState GetState()
        // {
        //     return _currentState;
        // }

        public void ChangeState(GameState newState)
        {
            if (newState == _currentState)
                return;
            
            _currentState = newState;

            // if (_currentState == GameState.Playing)
            // {
            //     // int tweensKilled = DOTween.KillAll();
            //     Debug.Log($"Tweens killed: {DOTween.KillAll()}");
            // }
            
            StateChanged?.Invoke(_currentState);
        }

        private void OnStateChanged(GameState state)
        {
            if (_useTimeScale)
                Time.timeScale = _currentState != GameState.Playing ? 0f : 1f;
        }
    }
}
