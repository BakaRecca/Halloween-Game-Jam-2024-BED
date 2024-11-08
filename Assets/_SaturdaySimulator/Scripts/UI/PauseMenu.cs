using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SaturdaySimulator
{
    public class PauseMenu : Menu
    {
        #region Variables
        
        [Header("References")]
        [SerializeField] private InputActionReference _pauseActionReference;

        [Header("UI")]
        [SerializeField] private Selectable _firstSelectedDefault;
    
        [Header("UI Elements")]
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _retryButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _mainMenuButton;
        
        private InputAction _pauseAction;
    
        private GameManager Game => Locator.Game;
        
        #endregion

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

        protected override void Initialize()
        {
            base.Initialize();
            
            // Input
            _pauseAction = _pauseActionReference.ToInputAction();
        
            // Buttons
            _resumeButton.onClick.AddListener(OnResumeButtonClicked);
            _retryButton.onClick.AddListener(OnRetryButtonClicked);
            _settingsButton.onClick.AddListener(OnSettingsButtonClicked);
            _mainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);
        }
    
        #endregion

        #region IMenuService

        public override async void OpenMenu()
        {
            // Debug.Log($"{name} - Opening Menu");

            base.OpenMenu();
            
            EventSystem.current.SetSelectedGameObject(_firstSelected.gameObject);

            if (_firstSelected == _firstSelectedDefault) 
                return;
            
            // Re-open menu
            // await Task.Yield();
                
            _pauseAction.performed += OnPauseAction;
            _pauseAction.Enable();
        }

        private void CloseMenu(bool saveSelection)
        {
            if (saveSelection)
            {
                // Debug.Log($"{name} - Closing \"Hides\" Menu");
                _firstSelected = EventSystem.current.currentSelectedGameObject.GetComponent<Selectable>();
                
                _pauseAction.performed -= OnPauseAction;
                _pauseAction.Disable();
            }
            else
            {
                // Debug.Log($"{name} - Closing Menu");
                _firstSelected = _firstSelectedDefault;
                Game.ChangeState(GameManager.GameState.Playing);
            }
            
            base.CloseMenu();
        }

        #endregion

        #region Events

        private void OnGameStateChanged(GameManager.GameState state)
        {
            if (state == GameManager.GameState.Playing || state == GameManager.GameState.Menu)
            {
                _pauseAction.performed -= OnPauseAction;
                _pauseAction.performed += OnPauseAction;
                _pauseAction.Enable();
                // Debug.Log($"Pause action enabled");
            }
            else
            {
                _pauseAction.performed -= OnPauseAction;
                _pauseAction.Disable();
                // Debug.Log($"Pause action disabled");
            }
        }
        
        #region Input

        private void OnPauseAction(InputAction.CallbackContext obj)
        {
            // Debug.Log("OnPauseAction Performed");
        
            if (_canvas.gameObject.activeInHierarchy)
            {
                CloseMenu(false);
                Game.ChangeState(GameManager.GameState.Playing);
            }
            else if (Game.CurrentState == GameManager.GameState.Playing)
            {
                OpenMenu();
                Game.ChangeState(GameManager.GameState.Menu);
            }
        }
    
        #endregion

        #region Buttons

        private void OnResumeButtonClicked()
        {
            CloseMenu(false);
        }
    
        private void OnRetryButtonClicked()
        {
            Locator.Scene.Reload();
        }
    
        private void OnSettingsButtonClicked()
        {
            CloseMenu(true);
        }
    
        private void OnMainMenuButtonClicked()
        {
            _mainMenuButton.interactable = false;
            Locator.Scene.Load(SceneType.MainMenu);
        }
    
        #endregion
    
        #endregion
    }
}
