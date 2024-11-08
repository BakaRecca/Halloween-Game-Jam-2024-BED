using System.Threading.Tasks;
using Baka.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SaturdaySimulator
{
    public class SettingsMenu : Menu
    {
        #region Variables
        
        [Header("References")]
        [SerializeField] private InputActionReference _returnActionReference;
        [SerializeField] private Menu _previousMenu;
    
        [Header("UI Elements")]
        [SerializeField] private Slider _masterVolumeSlider;
        [SerializeField] private Slider _musicVolumeSlider;
        [SerializeField] private Slider _sfxVolumeSlider;
        [SerializeField] private Slider _systemVolumeSlider;
        [SerializeField] private Button _returnButton;
        
        [SerializeField, ReadOnly] private GameObject _previousSelected;
        
        private InputAction _returnAction;
        
        private static GameSettings Settings => Locator.Settings;
        
        #endregion

        #region Unity Event Functions
    
        private void Awake()
        {
            Initialize();
        }

        private void OnDestroy()
        {
            _returnAction.performed -= OnReturnAction;
            
            _masterVolumeSlider.onValueChanged.RemoveListener(MasterVolumeSliderValueChanged);
            _musicVolumeSlider.onValueChanged.RemoveListener(MusicVolumeSliderValueChanged);
            _sfxVolumeSlider.onValueChanged.RemoveListener(SFXVolumeSliderValueChanged);
            _systemVolumeSlider.onValueChanged.RemoveListener(SystemVolumeSliderValueChanged);
        }

        private void OnApplicationQuit()
        {
            Settings.Save();
            PlayerSave.Save();
            
            PlayerPrefs.Save();
        }

        #endregion

        #region Initializaton

        protected override void Initialize()
        {
            base.Initialize();
            
            // Input
            _returnAction = _returnActionReference.ToInputAction();
        
            // Sliders
            _masterVolumeSlider.onValueChanged.AddListener(MasterVolumeSliderValueChanged);
            _musicVolumeSlider.onValueChanged.AddListener(MusicVolumeSliderValueChanged);
            _sfxVolumeSlider.onValueChanged.AddListener(SFXVolumeSliderValueChanged);
            _systemVolumeSlider.onValueChanged.AddListener(SystemVolumeSliderValueChanged);
            
            _masterVolumeSlider.SetValueWithoutNotify(Settings.MasterVolume * 10);
            _musicVolumeSlider.SetValueWithoutNotify(Settings.MusicVolume * 10);
            _sfxVolumeSlider.SetValueWithoutNotify(Settings.SFXVolume * 10);
            _systemVolumeSlider.SetValueWithoutNotify(Settings.SystemVolume * 10);
            
            // Buttons
            _returnButton.onClick.AddListener(OnReturnButtonClicked);
        }

        private void MasterVolumeSliderValueChanged(float value)
        {
            Settings.SetAudioVolume(AudioController.MixerType.Master, value / 10f);
            // Debug.Log($"Master volume changed to: {value / 10f}");
        }
        
        private void MusicVolumeSliderValueChanged(float value)
        {
            Settings.SetAudioVolume(AudioController.MixerType.Music, value / 10f);
            // Debug.Log($"Music volume changed to: {value / 10f}");
        }

        private void SFXVolumeSliderValueChanged(float value)
        {
            Settings.SetAudioVolume(AudioController.MixerType.SFX, value / 10f);
            // Debug.Log($"SFX volume changed to: {value / 10f}");
        }
        
        private void SystemVolumeSliderValueChanged(float value)
        {
            Settings.SetAudioVolume(AudioController.MixerType.System, value / 10f);
            // Debug.Log($"System volume changed to: {value / 10f}");
        }

        #endregion

        #region IMenuService
        
        public override async void OpenMenu()
        {
            // Debug.Log($"{name} - Opening Menu");
            
            base.OpenMenu();
            
            _previousSelected = EventSystem.current.currentSelectedGameObject;
            
            EventSystem.current.SetSelectedGameObject(_firstSelected.gameObject);
            
            await Task.Yield();
            
            _returnAction.performed += OnReturnAction;
            _returnAction.Enable();
        }

        public override void CloseMenu()
        {
            // Debug.Log($"{name} - Closing Menu");
            
            _returnAction.performed -= OnReturnAction;
            _returnAction.Disable();
            
            base.CloseMenu();
            
            EventSystem.current.SetSelectedGameObject(_previousSelected);
        }

        #endregion

        #region Events
        
        #region Input

        private void OnReturnAction(InputAction.CallbackContext ctx)
        {
            // Debug.Log("OnReturnAction Performed");
            if (_canvas.gameObject.activeSelf)
            {
                OnReturnButtonClicked();
            }
        }
    
        #endregion

        #region Buttons
    
        private void OnReturnButtonClicked()
        {
            if (_previousMenu != null)
                _previousMenu.OpenMenu();
            
            CloseMenu();
        }
    
        #endregion
    
        #endregion
    }
}
