using UnityEngine;
using UnityEngine.UI;

namespace SaturdaySimulator
{
    public class MainMenu : Menu//MonoBehaviour//Menu
    {
        #region Variables
        
        [Header("References")]
        [SerializeField] private Menu _previousMenu;

        [Header("Menus")]
        [SerializeField] private Menu _settingsMenu;
        [SerializeField] private Menu _collectionMenu;
    
        [Header("UI Elements")]
        [SerializeField] private RectTransform _titleLabel;
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _collectionButton;
        [SerializeField] private Button _creditsButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _quitButton;
        
        #endregion

        #region Unity Event Functions
    
        private void Awake()
        {
            Initialize();
        }

        private void Start()
        {
            OpenMenu();
        }

        private void OnDestroy()
        {
        }

        #endregion

        #region Initializaton

        protected override void Initialize()
        // private void Initialize()
        {
            base.Initialize();
            
            // Buttons
            _playButton.onClick.AddListener(OnPlayClicked);
            _collectionButton.onClick.AddListener(OnCollectionClicked);
            _creditsButton.onClick.AddListener(OnCreditsClicked);
            _settingsButton.onClick.AddListener(OnSettingsClicked);
            _quitButton.onClick.AddListener(OnQuitClicked);
        }

        #endregion

        #region IMenuService
        
        // public override async void OpenMenu()
        // {
        //     // Debug.Log($"{name} - Opening Menu");
        //     
        //     base.OpenMenu();
        //     
        //     EventSystem.current.SetSelectedGameObject(_firstSelected.gameObject);
        // }

        public override async void CloseMenu()
        {
            // await Task.Delay(100);
            // Debug.Log($"{name} - Closing Menu");
            
            base.CloseMenu();
        }

        #endregion

        #region Events

        #region Buttons
    
        private void OnPlayClicked()
        {
            // Debug.Log("OnPlayClicked");
            _playButton.interactable = false;
            
            Locator.Scene.Load(SceneType.Game1_GetDressed);
        }
        
        private void OnCollectionClicked()
        {
            // Debug.Log("OnCollectionClicked");
            _collectionMenu.OpenMenu();
            CloseMenu();
        }

        private void OnCreditsClicked()
        {
            Debug.Log("Credits" +
                      "\n    Alexander 'BG' Berggren - BG_pixlarn on itch\n    Eddie 'BakaRecca' Norberg - BakaRecca on itch\n    Daniel Göransson - BlindPhazon on itch");
        }
        
        private void OnSettingsClicked()
        {
            // Debug.Log("OnSettingsClicked");
            _settingsMenu.OpenMenu();
            CloseMenu();
        }

        private void OnQuitClicked()
        {
            // Debug.Log("OnQuitClicked");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    
        #endregion
    
        #endregion
    }
}
