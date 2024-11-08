using System.Collections;
using System.Threading.Tasks;
using Baka.Audio;
using DG.Tweening;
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
        [SerializeField] private AudioData _counterSound;
    
        [Header("UI Elements")]
        [SerializeField] private TextMeshProUGUI _timeText;
        [SerializeField] private TextMeshProUGUI _timeBonusText;
        [SerializeField] private TextMeshProUGUI _coinBonusText;
        [SerializeField] private TextMeshProUGUI _coinsTotalText;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Color _maxColor = new Color(0f, 1f, 1f, 1f);

        [Header("Bonus Data")]
        [SerializeField] private float _minBonusTime;
        [SerializeField] private float _maxBonusTime;
        [SerializeField] private int _bonusLevels;
        [SerializeField] private int _bonusPerLevel;
        
        private static GameSettings Settings => Locator.Settings;
        
        #endregion

        #region Unity Event Functions
    
        private void Awake()
        {
            Initialize();
        }

        private void Start()
        {
            InitAudio();
            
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
        
        public override void OpenMenu()
        {
            // Debug.Log($"{name} - Opening Menu");
            
            base.OpenMenu();

#if PLATFORM_WEBGL
            StartCoroutine(OpenMenuRoutine());
#else
            OpenMenuAsync();
#endif
        }
        
        public async void OpenMenuAsync()
        {
            // Debug.Log($"{name} - Opening Menu");
            
            await AnimateValuesAsync();
            
            EventSystem.current.SetSelectedGameObject(_firstSelected.gameObject);
            
            await Task.Yield();
        }

        private IEnumerator OpenMenuRoutine()
        {
            yield return AnimateValuesRoutine();
            
            EventSystem.current.SetSelectedGameObject(_firstSelected.gameObject);

            yield return null;
        }

        private async Task AnimateValuesAsync()
        {
            int timeBonus = CalculateBonusCoins(Locator.Game.Timer);
            
            const int zero = 0;
            
            _timeText.text = Locator.Game.TimeTextFormated;
            
            _timeBonusText.text = zero.ToString(_bonusLevels * _bonusPerLevel > 9 ? "00" : "0");
            _coinBonusText.text = zero.ToString(PlayerSave.BonusCoins > 9 ? "00" : "0");
            _coinsTotalText.text = PlayerSave.Coins.ToString();
            
            DOTween.KillAll();
            
            await AnimateValueAsync(0, timeBonus, 0.5f, _timeBonusText, _bonusLevels * _bonusPerLevel > 9 ? "00" : "0", CalculateBonusCoins(0));
            await AnimateValueAsync(0, PlayerSave.BonusCoins, 0.5f, _coinBonusText, PlayerSave.BonusCoins > 9 ? "00" : "0", CoinManager.MaxAmountOfCoins);
            await AnimateValueAsync(PlayerSave.Coins, PlayerSave.Coins + PlayerSave.BonusCoins + timeBonus, 0.5f, _coinsTotalText, "");
            
            if (timeBonus >= CalculateBonusCoins(0))
                _timeBonusText.color = _maxColor;
            _timeBonusText.text = timeBonus.ToString(_bonusLevels * _bonusPerLevel > 9 ? "00" : "0");
            
            if (PlayerSave.BonusCoins >= CoinManager.MaxAmountOfCoins)
                _coinBonusText.color = _maxColor;
            _coinBonusText.text = PlayerSave.BonusCoins.ToString(PlayerSave.BonusCoins > 9 ? "00" : "0");
            
            PlayerSave.Coins += PlayerSave.BonusCoins + timeBonus;
            
            _coinsTotalText.text = PlayerSave.Coins.ToString();
            
            PlayerSave.BonusCoins = 0;
        }
        
        private IEnumerator AnimateValuesRoutine()
        {
            int timeBonus = CalculateBonusCoins(Locator.Game.Timer);

            const int zero = 0;
            
            _timeText.text = Locator.Game.TimeTextFormated;
            
            _timeBonusText.text = zero.ToString(_bonusLevels * _bonusPerLevel > 9 ? "00" : "0");
            _coinBonusText.text = zero.ToString(PlayerSave.BonusCoins > 9 ? "00" : "0");
            _coinsTotalText.text = PlayerSave.Coins.ToString();
            
            yield return AnimateValueRoutine(0, timeBonus, 0.5f, _timeBonusText, _bonusLevels * _bonusPerLevel > 9 ? "00" : "0", CalculateBonusCoins(0));
            yield return AnimateValueRoutine(0, PlayerSave.BonusCoins, 0.5f, _coinBonusText, PlayerSave.BonusCoins > 9 ? "00" : "0", CoinManager.MaxAmountOfCoins);
            yield return AnimateValueRoutine(PlayerSave.Coins, PlayerSave.Coins + PlayerSave.BonusCoins + timeBonus, 0.5f, _coinsTotalText, "");
            
            if (timeBonus >= CalculateBonusCoins(0))
                _timeBonusText.color = _maxColor;
            _timeBonusText.text = timeBonus.ToString(_bonusLevels * _bonusPerLevel > 9 ? "00" : "0");
            
            if (PlayerSave.BonusCoins >= CoinManager.MaxAmountOfCoins)
                _coinBonusText.color = _maxColor;
            _coinBonusText.text = PlayerSave.BonusCoins.ToString(PlayerSave.BonusCoins > 9 ? "00" : "0");
            
            PlayerSave.Coins += PlayerSave.BonusCoins + timeBonus;
            
            _coinsTotalText.text = PlayerSave.Coins.ToString();
            
            PlayerSave.BonusCoins = 0;
        }
        
        private IEnumerator AnimateValueRoutine(float from, float to, float duration, TextMeshProUGUI label, string format, int maxReached = int.MaxValue)
        {
            float timer = Time.unscaledTime + duration;
            float timePercent = 0f;
            
            int counter;

            int times = Mathf.FloorToInt(to - from);
            int delay = Mathf.FloorToInt(duration / times);
            
            while (timePercent < 1f)
            {
                yield return new WaitForSeconds(delay);
                PlaySound(_counterSound);

                timePercent = 1f - Mathf.Clamp01((timer - Time.unscaledTime) / duration);
                
                counter = Mathf.FloorToInt(Mathf.Lerp(from, to, timePercent));
                
                if (counter >= maxReached)
                    label.color = _maxColor;
                
                label.text = counter.ToString(format);
            }
        }

        private async Task AnimateValueAsync(float from, float to, float duration, TextMeshProUGUI label, string format, int maxReached = int.MaxValue)
        {
            float timer = Time.unscaledTime + duration;
            float timePercent = 0f;
            
            int counter;

            int times = Mathf.FloorToInt(to - from);
            int delay = Mathf.FloorToInt(duration / times * 1000);
            
            while (timePercent < 1f)
            {
                await Task.Delay(delay);
                PlaySound(_counterSound);

                timePercent = 1f - Mathf.Clamp01((timer - Time.unscaledTime) / duration);
                
                counter = Mathf.FloorToInt(Mathf.Lerp(from, to, timePercent));
                
                if (counter >= maxReached)
                    label.color = _maxColor;
                
                label.text = counter.ToString(format);
            }
        }

        private int CalculateBonusCoins(float time)
        {
            float timePercent = Mathf.InverseLerp(_maxBonusTime, _minBonusTime, time);
            return Mathf.FloorToInt(timePercent * _bonusLevels * _bonusPerLevel);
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
            // OpenMenu();
            if (state == GameManager.GameState.Result)
            {
                OpenMenu();
            }
        }

        #region Buttons
    
        private void OnContinueClicked()
        {
            // Debug.Log("OnContinueClicked");
            _continueButton.interactable = false;
            
            Locator.Scene.Load(_nextScene);
        }
    
        #endregion
    
        #endregion
    }
}
