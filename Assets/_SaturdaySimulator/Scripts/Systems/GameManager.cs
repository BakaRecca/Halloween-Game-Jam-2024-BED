using System;
using UnityEngine;

namespace SaturdaySimulator
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        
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
            if (_validateState != _currentState)
                StateChanged?.Invoke(_validateState = _currentState);
        }

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
            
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

        // private void Update()
        // {
        //     UpdateState();
        // }
        //
        // private void UpdateState()
        // {
        //     _currentState = GetState();
        //
        //     switch (_currentState)
        //     {
        //         case GameState.Intro:
        //             break;
        //         case GameState.Playing:
        //             break;
        //         case GameState.Menu:
        //             break;
        //         case GameState.Result:
        //             break;
        //         default:
        //             throw new ArgumentOutOfRangeException();
        //     }
        // }
        
        private GameState GetState()
        {
            return _currentState;
        }

        // public void ChangeState(GameState newState)
        // {
        //     if (newState == _currentState)
        //         return;
        //     
        //     _currentState = newState;
        //     
        //     Time.timeScale = _currentState != GameState.Playing ? 0f : 1f;
        //     
        //     StateChanged?.Invoke(_currentState);
        // }

        private void OnStateChanged(GameState state)
        {
            Time.timeScale = _currentState != GameState.Playing ? 0f : 1f;
        }
    }
}
