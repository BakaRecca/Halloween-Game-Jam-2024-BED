using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SaturdaySimulator
{
    public class CrankGame : MonoBehaviour
    {
        private static readonly int CrankID = Animator.StringToHash("Crank");
        private static readonly int OpenID = Animator.StringToHash("Open");

        [Header("Crank")]
        [SerializeField] private Animator _crankAnimator;
        
        [Header("Capsule")]
        [SerializeField] private Animator _capsuleAnimator;
        [SerializeField] private Transform _capsuleSmall;
        [SerializeField] private Transform _capsuleBig;
        [SerializeField] private SpriteRenderer _black;

        [Header("Coin")]
        [SerializeField] private Transform _coin;
        
        [Header("References")]
        [SerializeField] private InputActionReference _crankActionReference;
        [SerializeField] private SpriteRenderer _card;
        private InputAction _crankAction;

        [SerializeField] private MonsterDataSO[] _monsters;
        
        private void Awake()
        {
            _crankAction = _crankActionReference.ToInputAction();
            
            _crankAction.performed += OnCrankAction;
            _crankAction.Enable();
        }

        private void Start()
        {
            // Locator.Game.StateChanged += OnGameStateChanged;
            
            _card.transform.localScale = Vector3.zero;
        }

        private void OnDestroy()
        {
            // Locator.Game.StateChanged -= OnGameStateChanged;
            
            _crankAction.performed -= OnCrankAction;
            _crankAction.Disable();
        }
        
        private void OnCrankAction(InputAction.CallbackContext ctx)
        {
            _crankAction.performed -= OnCrankAction;
            _crankAction.Disable();
            PutCoin();
        }

        private void PutCoin()
        {
            CrankRoutine();
        }

        private Tweener _tweener;
        
        /*
         * Coin
           
           START:	106
           END	:	10
           
           Capsule Small
           
           START:	16
           END:	-32
           
           Capsule Big
           
           START:	96
           END:	-32
         */

        private float coinStart = 106f;
        private float coinEnd = 10f;
        [SerializeField] private float coinDuration = 0.5f;
        [SerializeField] private Ease coinEase = Ease.OutBounce;
        
        private float capsuleSmallStart = 16f;
        private float capsuleSmallEnd = -32f;
        [SerializeField] private float capsuleSmallDuration = 0.5f;
        [SerializeField] private Ease capsuleSmallEase = Ease.OutBounce;
        
        private float capsuleBigStart = 96f;
        private float capsuleBigEnd = -32f;
        [SerializeField] private float capsuleBigDuration = 0.5f;
        [SerializeField] private Ease capsuleBigEase = Ease.OutBounce;
        
        private void CrankRoutine()
        {
            _tweener?.Kill();

            float coinX = _coin.transform.position.x;

            _coin.transform.position = new Vector2(coinX, coinStart);
            _tweener = _coin.DOMoveY(coinEnd, coinDuration).SetUpdate(true).SetEase(coinEase).OnComplete(StartCrank);
            
            // _crankAnimator.SetTrigger(CrankID);
        }

        private void StartCrank()
        {
            // Debug.Log("StartCrank");
            _crankAnimator.SetTrigger(CrankID);
            
            _tweener?.Kill();

            float capsuleX = _capsuleSmall.transform.position.x;

            _capsuleSmall.transform.position = new Vector2(capsuleX, 800);
            _tweener = _capsuleSmall.DOMoveY(800, 2f).SetUpdate(true).SetEase(capsuleSmallEase).OnComplete(SmallCapsule);
        }
        
        private void SmallCapsule()
        {
            // Debug.Log("SmallCapsule");
            _tweener?.Kill();

            float capsuleX = _capsuleSmall.transform.position.x;

            _capsuleSmall.transform.position = new Vector2(capsuleX, capsuleSmallStart);
            _tweener = _capsuleSmall.DOMoveY(capsuleSmallEnd, capsuleSmallDuration).SetUpdate(true).SetEase(capsuleSmallEase).OnComplete(FadeToBlack);
        }
        
        [SerializeField] float fadeDuration = 1.0f;
        [SerializeField] private Ease fadeBlackEase = Ease.Linear;

        private void FadeToBlack()
        {
            // Debug.Log("FadeToBlack");
            _tweener?.Kill();
            _tweener = _black.DOFade(1f, fadeDuration).SetUpdate(true).SetEase(fadeBlackEase).OnComplete(BigCapsule);
        }

        private void BigCapsule()
        {
            // Debug.Log("BigCapsule");
            _crankAnimator.SetTrigger(CrankID);
            
            _tweener?.Kill();

            float capsuleX = _capsuleBig.transform.position.x;

            _capsuleBig.transform.position = new Vector2(capsuleX, capsuleBigStart);
            _tweener = _capsuleBig.DOMoveY(capsuleBigEnd, capsuleBigDuration).SetUpdate(true).SetEase(capsuleBigEase).OnComplete(RevealCapsule);
        }

        [SerializeField] float endDuration = 6.0f;
        
        private void RevealCapsule()
        {
            // Debug.Log($"RevealCapsule: {endDuration}");
            _capsuleAnimator.SetTrigger(OpenID);
            
            _tweener?.Kill();
            _tweener = _coin.DOMoveY(0f, 1.0f).SetUpdate(true).SetEase(Ease.Linear).OnComplete(ShowCard);
        }

        [SerializeField] private float _scaleDuration = 1f;

        [SerializeField] private Ease cardEase = Ease.OutBounce;
        
        private void ShowCard()
        {
            // Debug.Log("BackToMain");
            int index = PlayerSave.GetRandomMonster();

            _card.sprite = _monsters[index+1].MonsterSprite;
            _card.transform.localScale = Vector3.zero;
            
            _tweener?.Kill();
            _tweener = _card.transform.DOScale(1f, _scaleDuration).SetUpdate(true).SetEase(cardEase).OnComplete(PulseCard);
        }
        
        [SerializeField] private float _pulseDuration = 1f;
        [SerializeField] private Ease pulseEase = Ease.OutBounce;
        
        private void PulseCard()
        {
            // Debug.Log("BackToMain");
            // _card.transform.localScale = Vector3.zero;
            
            _tweener?.Kill();
            _tweener = _card.transform.DOScale(2f, _pulseDuration).SetUpdate(true).SetEase(pulseEase).OnComplete(BackToMain);
        }

        private void BackToMain()
        {
            Locator.Scene.Load(SceneType.MainMenu);
        }
    }
}
