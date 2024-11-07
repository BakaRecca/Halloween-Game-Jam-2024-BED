using System.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SaturdaySimulator
{
    public class IntroController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputActionReference _startActionRef;
    
        private InputAction _startAction;

        private static GameManager Game => Locator.Game;

        [Header("UI")]
        [SerializeField] private RectTransform _gameTitleLabel;
        [SerializeField] private RectTransform _gameDescriptionLabel;
        [SerializeField] private CanvasGroup _rootCanvasGroup;
        [SerializeField] private Button _startButton;
    
        [Header("Settings")]
        [SerializeField] private float _fadeOutDuration = 0.5f;
        [SerializeField] private float _bounceInDuration = 0.75f;
        [SerializeField] private float _bounceOutDuration = 0.75f;
    
        private Canvas _canvas;

        // [SerializeField]
        private float _titleInY = 32;
        // [SerializeField]
        private float _titleOutY;
    
        private float _descriptionInY = 32;
        // [SerializeField]
        private float _descriptionOutY;

        #region Tweens
    
        private TweenerCore<Vector2, Vector2, VectorOptions> _tweener;
        private Sequence _seq;
    
        private const float SizeMarginScale = 2.2f;
    
        #endregion
    
        private bool _isInitialized;

        private void Awake()
        {
            _canvas = GetComponentInChildren<Canvas>(true);
            
            _tweener?.Kill();
            _seq?.Kill();
            
            _canvas.gameObject.SetActive(true);
            // _canvas.enabled = false;
            
            _startAction = _startActionRef.ToInputAction();
        }
    
        private async void Start()
        {
            // await Task.Delay(100);
        
            _titleInY = _gameTitleLabel.anchoredPosition.y;
            _titleOutY = _gameTitleLabel.sizeDelta.y * SizeMarginScale;
        
            _descriptionInY = _gameDescriptionLabel.anchoredPosition.y;
            _descriptionOutY = _gameDescriptionLabel.sizeDelta.y * SizeMarginScale;

            _startAction.Enable();
            _startAction.performed += PressStart;
        
            _isInitialized = true;
            
            _canvas.enabled = true;
            
            // await Task.Delay(100);

            // Locator.Scene.SceneLoaded += FadeIn;
            
            FadeIn();
        }

        private void OnDestroy()
        {
            _startAction.Disable();
            _startAction.performed -= PressStart;
            
            Locator.Scene.SceneLoaded -= FadeIn;
        
            _tweener?.Kill();
            _seq?.Kill();
        }

        public void StartGame()
        {
            if (Game.CurrentState != GameManager.GameState.Playing)
            {
                FadeOut();
            }
            else
            {
                Game.ChangeState(GameManager.GameState.Intro);
                FadeIn();
            }
        }

        private async void FadeIn()
        {
            Debug.Log($"{name} - Fade In");
            
            _gameTitleLabel.anchoredPosition = new Vector2(_gameTitleLabel.anchoredPosition.x, _titleOutY);
            _gameDescriptionLabel.anchoredPosition = new Vector2(_gameDescriptionLabel.anchoredPosition.x, -_descriptionOutY);
        
            await Task.Delay(500);
            
            _tweener?.Kill();
            _seq?.Kill();
            _seq = DOTween.Sequence();
            _seq.Append(
                     _gameTitleLabel.DOAnchorPosY(_titleInY, _bounceInDuration).SetEase(Ease.OutBounce))
                .Append(
                     _gameDescriptionLabel.DOAnchorPosY(_descriptionInY, 1.0f).SetEase(Ease.InOutSine))
                .SetUpdate(true).OnComplete(DoneIn);
        }
    
        private async void FadeOut()
        {
            Debug.Log($"{name} - Fade Out");
            
            _startAction.performed -= PressStart;
            _startAction.Disable();
            
            await Task.Delay(100);
        
            _gameTitleLabel.anchoredPosition = new Vector2(_gameTitleLabel.anchoredPosition.x, _titleInY);
            _gameDescriptionLabel.anchoredPosition = new Vector2(_gameDescriptionLabel.anchoredPosition.x, _descriptionInY);
            _startButton.gameObject.SetActive(false);
        
            _tweener?.Kill();
            _seq?.Kill();
            _seq = DOTween.Sequence();
            _seq.Append(
                     _gameTitleLabel.DOAnchorPosY(_titleOutY, _bounceOutDuration).SetEase(Ease.InBack))
                 .Append(
                      _gameDescriptionLabel.DOAnchorPosY(-_descriptionOutY, 0.5f)).SetEase(Ease.InOutSine)
                .Append(
                     _rootCanvasGroup.DOFade(0f, _fadeOutDuration))
                .SetUpdate(true).OnComplete(DoneOut);
        }
    
        private void DoneIn()
        {
            _startAction.performed += PressStart;
            _startAction.Enable();
        }
    
        private void DoneOut()
        {
            Game.ChangeState(GameManager.GameState.Playing);
        }

        #region Input
    
        private void PressStart(InputAction.CallbackContext obj)
        {
            if (!_isInitialized)
                return;
        
            StartGame();
        }
    
        #endregion
    }
}
