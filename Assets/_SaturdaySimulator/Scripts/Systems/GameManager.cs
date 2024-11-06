using System;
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

        private void Update()
        {
            UpdateState();
        }
        
        private void UpdateState()
        {
            _currentState = GetState();
        
            switch (_currentState)
            {
                case GameState.Intro:
                    break;
                case GameState.Playing:
                    break;
                case GameState.Menu:
                    break;
                case GameState.Result:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        private GameState GetState()
        {
            return _currentState;
        }

        public void ChangeState(GameState newState)
        {
            if (newState == _currentState)
                return;
            
            _currentState = newState;
            
            StateChanged?.Invoke(_currentState);
        }

        private void OnStateChanged(GameState state)
        {
            if (_useTimeScale)
                Time.timeScale = _currentState != GameState.Playing ? 0f : 1f;
        }
    }
}
