using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SaturdaySimulator
{
    public class CollectionMenu : Menu
    {
        #region Variables
        
        [Header("References")]
        [SerializeField] private InputActionReference _returnActionReference;
        [SerializeField] private Menu _previousMenu;

        [Header("UI Elements")]
        // [SerializeField] private RectTransform _titleLabel;
        [SerializeField] private Image _cardImage;
        [SerializeField] private Sprite _uknownCardSprite;
        [SerializeField] private Button _returnButton;
        
        private InputAction _returnAction;
        
        public static CollectionMenu Instance { get; private set; }
        
        #endregion

        #region Unity Event Functions
    
        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
            {
                Destroy(gameObject);
                return;
            }
            
            Initialize();
        }

        private void Start()
        {
            // Input
            _returnAction = _returnActionReference.ToInputAction();
        }

        private void OnDestroy()
        {
            _returnAction.performed -= OnReturnAction;
        }

        #endregion

        #region Initializaton

        protected override void Initialize()
        // private void Initialize()
        {
            base.Initialize();
            
            // Buttons
            _returnButton.onClick.AddListener(OnReturnClicked);
        }

        #endregion

        private GameObject _previousSelected;
        
        #region IMenuService
        
        public override void OpenMenu()
        {
            // Debug.Log($"{name} - Opening Menu");
            
            base.OpenMenu();
            
            _previousSelected = EventSystem.current.currentSelectedGameObject;
            
            EventSystem.current.SetSelectedGameObject(_firstSelected.gameObject);
            
            _returnAction.performed += OnReturnAction;
            _returnAction.Enable();
        }

        public override void CloseMenu()
        {
            // await Task.Delay(100);
            // Debug.Log($"{name} - Closing Menu");
            
            _returnAction.performed -= OnReturnAction;
            _returnAction.Disable();
            
            base.CloseMenu();
            
            EventSystem.current.SetSelectedGameObject(_previousSelected);
        }

        public void ShowCard(Sprite cardImage)
        {
            if (cardImage != null)
                _cardImage.sprite = cardImage;
            else
                _cardImage.sprite = _uknownCardSprite;
        }

        #endregion

        #region Events
        
        private void OnReturnAction(InputAction.CallbackContext ctx)
        {
            // Debug.Log("OnReturnAction Performed");
            if (_canvas.gameObject.activeSelf)
            {
                OnReturnClicked();
            }
        }

        #region Buttons

        private void OnReturnClicked()
        {
            // Debug.Log("OnQuitClicked");
            _previousMenu.OpenMenu();
            CloseMenu();
        }
    
        #endregion
    
        #endregion
    }
}
