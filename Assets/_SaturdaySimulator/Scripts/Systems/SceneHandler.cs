using System;
using System.Threading.Tasks;
using Baka.Utilities;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace SaturdaySimulator
{
    public enum SceneType
    {
        MainMenu = 0,
        Game1_GetDressed = 1,
        Game3_MorningCartoons = 2,
        Game7_TreeClimbing = 3,
        Gatcha = 4
    }
    
    public class SceneHandler : MonoBehaviour
    {
        #region Variables
        
        private static SceneHandler _instance;

        [SerializeField, ReadOnly] private SceneType _currentScene;
        public bool IsLoading { get; private set; }
        public event Action SceneLoaded;
        
        [Header("Transition")]
        [SerializeField] private float _fadeInDuration = 1f;
        [SerializeField] private float _fadeOutDuration = 1f;
        
        private Tweener _tweener;
        [SerializeField] private CanvasGroup _canvasGroup;
        
        #endregion

        #region Unity Event Functions

        private void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
            {
                Destroy(gameObject);
                return;
            }
            
            DontDestroyOnLoad(gameObject);
            
            // _canvasGroup = GetComponentInChildren<CanvasGroup>(true);
            
            Locator.ProvideSceneLoader(this);
        }

        private async void Start()
        {
            var killed = DOTween.KillAll();
            Debug.Log($"SceneHandler.Start - Killed: {killed} Tweens");
            
            await FadeIn();
        }

        private void OnDestroy()
        {
            _tweener?.Kill();
        }
        
        private void OnApplicationQuit()
        {
            PlayerSave.Save();
            PlayerPrefs.Save();
            
            var killed = DOTween.KillAll();
            // var killed = DOTween.KillAll();
            Debug.Log($"SceneHandler.OnApplicationQuit - Killed: {killed} Tweens");
        }
        
        #endregion

        #region Loading

        public void Reload()
        {
            Load(_currentScene);
        }

        public async void Load(SceneType scene)
        {
            IsLoading = true;
            
            _currentScene = scene;
            
            EventSystem.current.SetSelectedGameObject(null);
            
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;

            await FadeOut();
            
            DOTween.KillAll();
            
            SceneManager.LoadScene((int)scene);
        }

        private async void OnSceneLoaded(Scene arg0, LoadSceneMode arg1)
        {
            await FadeIn();
            
            // SceneLoaded?.Invoke();
        }
        
        #endregion

        #region Transitions
        
        private async Task FadeIn()
        {
            // Debug.Log($"Fade In {_canvasGroup != null}");
            
            _tweener?.Kill();
            
            IsLoading = true;

            _canvasGroup.alpha = 1f;
            _tweener = _canvasGroup.DOFade(0f, _fadeInDuration).SetUpdate(true).OnComplete( () => IsLoading = false);
            
            while (IsLoading)
            {
                await Task.Yield();
            }
            
            SceneLoaded?.Invoke();
            
            // Debug.Log($"Fade In Completed!");
        }
        
        private async Task FadeOut()
        {
            // Debug.Log($"Fade Out {_fadeOutDuration}");
            
            _tweener?.Kill();
            
            IsLoading = true;
            
            _canvasGroup.alpha = 0f;
            _tweener = _canvasGroup.DOFade(1f, _fadeOutDuration).SetUpdate(true).OnComplete( () => IsLoading = false);

            while (IsLoading)
            {
                await Task.Yield();
            }
            
            // Debug.Log($"Fade Out Completed!");
        }
        
        #endregion
    }
}
