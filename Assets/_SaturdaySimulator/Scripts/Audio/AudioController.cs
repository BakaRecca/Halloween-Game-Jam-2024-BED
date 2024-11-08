using System;
using UnityEngine;
using UnityEngine.Audio;

namespace SaturdaySimulator
{
    public class AudioController : MonoBehaviour
    {
        private static AudioController _instance;
        
        [SerializeField] private AudioSource _sfxSourcePrefab;
        [SerializeField] private AudioSource _systemSourcePrefab;
        [SerializeField] private AudioMixer _audioMixer;

        public AudioSource[] SFXSources { get; private set; }

        private const int MaxSFXSources = 16;
        
        public AudioSource SFXSourcePrefab => _sfxSourcePrefab;
        public AudioSource SystemSourcePrefab => _systemSourcePrefab;
        
        private static GameSettings _settings => Locator.Settings;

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

            Initialize();
            
            Locator.ProvideAudio(this);
        }

        private void Start()
        {
            SetMixerVolume(MixerType.Music, _settings.MusicVolume);
            SetMixerVolume(MixerType.SFX, _settings.SFXVolume);
            SetMixerVolume(MixerType.System, _settings.SystemVolume);
            SetMixerVolume(MixerType.Master, _settings.MasterVolume);
            
            _settings.OnMasterVolumeChanged += SetMasterMixerVolume;
            _settings.OnMusicVolumeChanged += SetMusicMixerVolume;
            _settings.OnSFXVolumeChanged += SetSFXMixerVolume;
            _settings.OnSystemVolumeChanged += SetSystemSoundMixerVolume;
        }

        private void Initialize()
        {
            var o = new GameObject("SFX");
            o.transform.SetParent(transform);
            o.transform.localPosition = Vector3.zero;
            
            SFXSources = new AudioSource[MaxSFXSources];
            
            for (int i = 0; i < MaxSFXSources; i++)
            {
                var source = Instantiate(_sfxSourcePrefab, o.transform);
                source.transform.localPosition = Vector3.zero;
                source.name = $"Channel_{i}";
                SFXSources[i] = source;
            }
        }

        #region Events
        
        private void SetMasterMixerVolume(float volumePercent)
        {
            SetMixerVolume(MixerType.Master, volumePercent);
        }
        
        private void SetMusicMixerVolume(float volumePercent)
        {
            SetMixerVolume(MixerType.Music, volumePercent);
        }
        
        private void SetSFXMixerVolume(float volumePercent)
        {
            SetMixerVolume(MixerType.SFX, volumePercent);
        }
        
        private void SetSystemSoundMixerVolume(float volumePercent)
        {
            SetMixerVolume(MixerType.System, volumePercent);
        }
        
        #endregion

        private void SetMixerVolume(MixerType mixerType, float volumePercent)
        {
            // Debug.Log($"AudioController [SetMixerVolume] - type: {mixerType.ToString()}.volume(db): {VolumeToDB(volumePercent):F7} - Volume(%): {volumePercent:P1}");

            _audioMixer.SetFloat(MixerNameByType(mixerType), VolumeToDB(volumePercent));
        }
        
        private static string MixerNameByType(MixerType mixerType)
        {
            return mixerType switch
            {
                MixerType.Master => "MasterVolume",
                MixerType.Music  => "MusicVolume",
                MixerType.SFX    => "SFXVolume",
                MixerType.System => "SystemVolume",
                _                => throw new ArgumentOutOfRangeException(nameof(mixerType), mixerType, null)
            };
        }
        
        public enum MixerType
        {
            Master,
            Music,
            SFX,
            System
        }

        private static float VolumeToDB(float volumePercent)
        {
            float t = Mathf.Lerp(0.0001f, 1f, volumePercent);
            return Mathf.Log10(t) * 20;
        }
    }
}