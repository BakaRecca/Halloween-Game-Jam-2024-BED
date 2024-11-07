using DG.Tweening;
using TMPro;
using UnityEngine;

namespace SaturdaySimulator
{
    public class ButtonAnimator : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] private AudioClip _selectedSound;
        [SerializeField] private AudioClip _submitSound;
    
        [Header("UI")]
        // (off) 110 -> (on) 142 width | 16 height
        [SerializeField] private Vector2 _normalSize = new Vector2(110f, 16f);
        [SerializeField] private Vector2 _selectedSize = new Vector2(142f, 16f);
    
        [SerializeField] private Color _normalColor = new Color32(93, 93, 93, 255);
        [SerializeField] private Color _selectedColor = new Color32(19,19,19, 255);
    
        [Header("Animation")]
        [SerializeField] private float _selectDuration = 0.25f;
        [SerializeField] private float _normalDuration = 0.25f;

        private RectTransform _rectTransform;
        private TextMeshProUGUI _label;

        private Tweener _tweener;
        private AudioSource _audioSource;
    
        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _label = GetComponentInChildren<TextMeshProUGUI>();
            _audioSource = GetComponent<AudioSource>();
        }

        private void OnDestroy()
        {
            _tweener?.Kill();
        }

        public void OnSelected()
        {
            _label.color = _selectedColor;
        
            PlaySound(_selectedSound);
        
            _tweener?.Kill();
            _tweener = _rectTransform.DOSizeDelta(_selectedSize, _selectDuration).SetUpdate(true).SetEase(Ease.InOutCirc);
        }

        public void OnDeselected()
        {
            _label.color = _normalColor;
        
            _tweener?.Kill();
            _tweener = _rectTransform.DOSizeDelta(_normalSize, _normalDuration).SetUpdate(true).SetEase(Ease.InOutCirc);
        }

        public void OnSubmit()
        {
            PlaySound(_submitSound);
        }

        private void PlaySound(AudioClip clip)
        {
            if (clip == null || _audioSource.enabled == false)
                return;
        
            _audioSource.clip = clip;
            _audioSource.Play();
        }
    }
}
