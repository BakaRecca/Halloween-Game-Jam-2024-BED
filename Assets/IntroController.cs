using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using SaturdaySimulator;
using UnityEngine;
using UnityEngine.InputSystem;

public class IntroController : MonoBehaviour
{
    [SerializeField] private InputActionReference _startActionRef;
    
    private InputAction _startAction;

    private static GameManager Game => Locator.Game;

    [SerializeField] private RectTransform _gameTitleLabel;

    private void Awake()
    {
        _startAction = _startActionRef.ToInputAction();
        
        _startAction.Enable();
        _startAction.performed += PressStart;
        
        _tweener.SetUpdate(true);
    }

    private void OnDestroy()
    {
        _startAction.Disable();
        _startAction.performed -= PressStart;
    }

    private void PressStart(InputAction.CallbackContext obj)
    {
        StartGame();
    }

    [SerializeField] private float _inY = 16;
    [SerializeField] private float _outY = 0;
    
    private TweenerCore<Vector3, Vector3, VectorOptions> _tweener;

    private const float SizeMarginScale = 1.2f;
    
    private void Start()
    {
        _inY = _gameTitleLabel.anchoredPosition.y;
        _outY = _gameTitleLabel.sizeDelta.y * SizeMarginScale;
        // Debug.Log($"Start: Label - pos.y: {_gameTitleLabel.position.y}, local.y: {_gameTitleLabel.localPosition.y}, anchor.y: {_gameTitleLabel.anchoredPosition.y}");
        
        FadeIn();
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

    private void FadeIn()
    {
        _gameTitleLabel.DOAnchorPosY(_inY, 1f).SetEase(Ease.OutBounce).SetUpdate(true).OnComplete(DoneIn);
    }
    
    private void FadeOut()
    {
        _gameTitleLabel.DOAnchorPosY(_outY, 1f).SetEase(Ease.InBack).SetUpdate(true).OnComplete(DoneOut);
    }
    
    private void DoneIn()
    {
        // Debug.Log($"Done fading IN: Label - pos.y: {_gameTitleLabel.position.y}, local.y: {_gameTitleLabel.localPosition.y}, anchor.y: {_gameTitleLabel.anchoredPosition.y}");
        _startAction.Enable();
    }
    
    private void DoneOut()
    {
        Game.ChangeState(GameManager.GameState.Playing);
        _startAction.Disable();
        // Debug.Log($"Done fading OUT: Label - pos.y: {_gameTitleLabel.position.y}, local.y: {_gameTitleLabel.localPosition.y}, anchor.y: {_gameTitleLabel.anchoredPosition.y}");
    }
}
