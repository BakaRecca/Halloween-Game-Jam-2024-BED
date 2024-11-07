using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SaturdaySimulator
{
    public class ResultMenu : Menu
    {
        #region Variables
        
        [Header("References")]
        [SerializeField] private Menu _previousMenu;
        [SerializeField] private SceneType _nextScene;
    
        [Header("UI Elements")]
        [SerializeField] private TMP_Text _timeText;
        [SerializeField] private TMP_Text _timeBonusText;
        [SerializeField] private TMP_Text _coinBonusText;
        [SerializeField] private TMP_Text _coinsTotalText;
        [SerializeField] private Button _continueButton;
        
        private static GameSettings Settings => Locator.Settings;
        
        #endregion

        #region Unity Event Functions
    
        private void Awake()
        {
            Initialize();
        }

        private void Start()
        {
            Locator.Game.StateChanged += OnGameStateChanged;
        }

        private void OnDestroy()
        {
            Locator.Game.StateChanged -= OnGameStateChanged;
        }

        #endregion

        #region Initializaton

        protected override void Initialize()
        {
            base.Initialize();
            
            // Buttons
            _continueButton.onClick.AddListener(OnContinueClicked);
        }

        #endregion

        #region IMenuService
        
        public override async void OpenMenu()
        {
            // Debug.Log($"{name} - Opening Menu");
            
            base.OpenMenu();
            
            // TODO: Make cool tween counter with values
            
            _timeText.text = Locator.Game.TimeTextFormated;
            _coinBonusText.text = PlayerSave.BonusCoins.ToString();
            _coinsTotalText.text = PlayerSave.Coins.ToString();
            
            PlayerSave.Coins += PlayerSave.BonusCoins;
            PlayerSave.BonusCoins = 0;
            
            EventSystem.current.SetSelectedGameObject(_firstSelected.gameObject);
            
            await Task.Yield();
        }

        // public override void CloseMenu()
        // {
        //     // Debug.Log($"{name} - Closing Menu");
        //     
        //     base.CloseMenu();
        // }

        #endregion

        #region Events
        
        private void OnGameStateChanged(GameManager.GameState state)
        {
            if (state == GameManager.GameState.Result)
            {
                OpenMenu();
            }
        }

        #region Buttons
    
        private void OnContinueClicked()
        {
            Debug.Log("OnContinueClicked");
            _continueButton.interactable = false;
            
            Locator.Scene.Load(_nextScene);
        }
    
        #endregion
    
        #endregion
    }
}
