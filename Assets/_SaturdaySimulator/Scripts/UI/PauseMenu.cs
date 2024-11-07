using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SaturdaySimulator
{
    public class PauseMenu : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputActionReference _pauseActionReference;
    
        [Header("UI")]
        [SerializeField] private Selectable _firstSelected;
    
        [Header("UI Elements")]
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _retryButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _mainMenuButton;
        
        private Canvas _canvas;
    
        private InputAction _pauseAction;
    
        private GameManager Game => Locator.Game;

        #region Unity Event Functions
    
        private void Awake()
        {
            Initialize();
        }
    
        private void Start()
        {
            Game.StateChanged += OnGameStateChanged;
        }

        private void OnDestroy()
        {
            Game.StateChanged -= OnGameStateChanged;
        
            _pauseAction.performed -= OnPauseAction;
        }
    
        #endregion

        #region Initializaton

        private void Initialize()
        {
            _canvas = GetComponentInChildren<Canvas>(true);
            // _canvas.enabled = true;
            _canvas.gameObject.SetActive(false);
            
            _pauseAction = _pauseActionReference.ToInputAction();
        
            // Buttons
            _resumeButton.onClick.AddListener(OnResumeButtonClicked);
            _retryButton.onClick.AddListener(OnRetryButtonClicked);
            _settingsButton.onClick.AddListener(OnSettingsButtonClicked);
            _mainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);
        }
    
        #endregion

        #region Logic

        public void OpenMenu()
        {
            Game.ChangeState(GameManager.GameState.Menu);
        
            // _canvas.enabled = true;
            _canvas.gameObject.SetActive(true);
            EventSystem.current.SetSelectedGameObject(_firstSelected.gameObject);
        }

        private void CloseMenu()
        {
            // _canvas.enabled = false;
            _canvas.gameObject.SetActive(false);
        
            Game.ChangeState(GameManager.GameState.Playing);
        }

        #endregion

        #region Events

        #region Input
    
        private void OnGameStateChanged(GameManager.GameState state)
        {
            if (state == GameManager.GameState.Playing || state == GameManager.GameState.Menu)
            {
                _pauseAction.performed -= OnPauseAction;
                _pauseAction.performed += OnPauseAction;
                // _pauseAction.Enable();
                // Debug.Log($"Pause action enabled");
            }
            else
            {
                _pauseAction.performed -= OnPauseAction;
                // _pauseAction.Disable();
                // Debug.Log($"Pause action disabled");
            }
        }

        private void OnPauseAction(InputAction.CallbackContext obj)
        {
            Debug.Log("OnPauseAction Performed");
        
            if (_canvas.gameObject.activeInHierarchy)
                CloseMenu();
            else
                OpenMenu();
        }
    
        #endregion

        #region Buttons

        private void OnResumeButtonClicked()
        {
            CloseMenu();
        }
    
        private void OnRetryButtonClicked()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    
        private void OnSettingsButtonClicked()
        {
            _canvas.gameObject.SetActive(false);
        }
    
        private void OnMainMenuButtonClicked()
        {
            throw new NotImplementedException();
        }
    
        #endregion
    
        #endregion
    }
}
