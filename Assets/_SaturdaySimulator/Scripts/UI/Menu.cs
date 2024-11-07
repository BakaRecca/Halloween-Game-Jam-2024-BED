using UnityEngine;
using UnityEngine.UI;

namespace SaturdaySimulator
{
    public interface IMenuService
    {
        public void OpenMenu();
        public void CloseMenu();
    }
    
    public class Menu : MonoBehaviour, IMenuService
    {
        [Header("UI")]
        [SerializeField] protected Selectable _firstSelected;

        [Header("Audio")]
        [SerializeField] private AudioClip _openSound;
        [SerializeField] private AudioClip _closeSound;

        private AudioSource _audioSource;
        
        protected Canvas _canvas;
        
        protected const int CloseDelayMilli = 10;
        protected const int OpenDelayMilli = 10;

        protected virtual void Initialize()
        {
            _canvas = GetComponentInChildren<Canvas>(true);
            _canvas.gameObject.SetActive(false);
            
            _audioSource = GetComponent<AudioSource>();
        }
        
        public virtual void OpenMenu()
        {
            _canvas.gameObject.SetActive(true);
            PlaySound(_openSound);
        }

        public virtual void CloseMenu()
        {
            _canvas.gameObject.SetActive(false);
            PlaySound(_closeSound);
        }
        
        private void PlaySound(AudioClip clip)
        {
            if (clip == null)
                return;
            
            _audioSource.clip = clip;
            _audioSource.Play();
        }
    }
}