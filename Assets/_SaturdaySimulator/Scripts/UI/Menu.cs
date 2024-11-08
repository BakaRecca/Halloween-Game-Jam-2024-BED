using System.Threading.Tasks;
using Baka.Audio;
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
        private AudioSource[] _audioSources;

        private const int MaxAudioSources = 8;

        protected Canvas _canvas;
        
        protected const int CloseDelayMilli = 100;
        protected const int OpenDelayMilli = 100;

        protected virtual void Initialize()
        {
            _canvas = GetComponentInChildren<Canvas>(true);
            _canvas.gameObject.SetActive(false);
            
            _audioSource = GetComponent<AudioSource>();
        }

        protected void InitAudio()
        {
            var o = new GameObject("SFX");
            o.transform.SetParent(transform);
            o.transform.localPosition = Vector3.zero;
            
            _audioSources = new AudioSource[MaxAudioSources];
            
            for (int i = 0; i < MaxAudioSources; i++)
            {
                var source = Instantiate(Locator.Audio.SystemSourcePrefab, o.transform);
                source.transform.localPosition = Vector3.zero;
                source.name = $"Channel_{i}";
                _audioSources[i] = source;
            }
        }
        
        public virtual void OpenMenu()
        {
            _canvas.gameObject.SetActive(true);
            PlaySound(_openSound);
        }

        public virtual void CloseMenu()
        {
            PlaySound(_closeSound);
            
            // await Task.Delay(CloseDelayMilli);
            
            _canvas.gameObject.SetActive(false);
        }
        
        protected void PlaySound(AudioClip clip)
        {
            if (clip == null)
                return;
            
            _audioSource.clip = clip;
            _audioSource.Play();
        }

        protected void PlaySound(AudioData audioData)
        {
            AudioHelper.PlaySound(audioData, _audioSources);
        }
    }
}