using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SaturdaySimulator
{
    public class SettingsMenu : MonoBehaviour
    {
        // [Header("References")]
        // [SerializeField] private InputActionReference _pauseActionReference;
    
        [Header("UI")]
        [SerializeField] private Selectable _firstSelected;
    
        [Header("UI Elements")]
        // [SerializeField] private Button _resumeButton;
        // [SerializeField] private Button _retryButton;
        // [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _returnButton;
        
        private Canvas _canvas;
        
        private GameObject _previousSelected;
    
        // private InputAction _pauseAction;
    
        // private GameManager Game => Locator.Game;

        #region Unity Event Functions
    
        private void Awake()
        {
            Initialize();
        }
    
        private void Start()
        {
        }

        private void OnDestroy()
        {
            // _pauseAction.performed -= OnPauseAction;
        }
    
        #endregion

        #region Initializaton

        private void Initialize()
        {
            _canvas = GetComponentInChildren<Canvas>(true);
            // _canvas.enabled = false;
            _canvas.gameObject.SetActive(false);
            
            // _pauseAction = _pauseActionReference.ToInputAction();
        
            // Buttons
            _returnButton.onClick.AddListener(OnReturnButtonClicked);
        }
    
        #endregion

        #region Logic
        
        public void OpenMenu()
        {
            // _canvas.enabled = true;
            _canvas.gameObject.SetActive(true);
            
            _previousSelected = EventSystem.current.currentSelectedGameObject;
            
            EventSystem.current.SetSelectedGameObject(_firstSelected.gameObject);
        }

        private void CloseMenu()
        {
            // _canvas.enabled = false;
            _canvas.gameObject.SetActive(false);
            
            EventSystem.current.SetSelectedGameObject(_previousSelected);
        }

        #endregion

        #region Events

        #region Buttons
    
        private void OnReturnButtonClicked()
        {
            CloseMenu();
        }
    
        #endregion
    
        #endregion
    }
}
