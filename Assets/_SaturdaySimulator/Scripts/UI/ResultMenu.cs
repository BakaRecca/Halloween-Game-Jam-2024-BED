using System.Threading.Tasks;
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
    
        [Header("UI Elements")]
        [SerializeField] private Button _continueButton;
        
        private static GameSettings Settings => Locator.GameSettings;
        
        #endregion

        #region Unity Event Functions
    
        private void Awake()
        {
            Initialize();
        }

        private void OnDestroy()
        {
        }

        private void OnApplicationQuit()
        {
            Settings.Save();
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

        #region Buttons
    
        private void OnContinueClicked()
        {
            Debug.Log("OnContinueClicked");
        }
    
        #endregion
    
        #endregion
    }
}
