using System;
using UnityEngine;

namespace SaturdaySimulator
{
    public class GameSettings
    {
        public float MasterVolume;
        public float MusicVolume;
        public float SFXVolume;
        public float SystemVolume;
        
        public event Action<float> OnMasterVolumeChanged;
        public event Action<float> OnMusicVolumeChanged;
        public event Action<float> OnSFXVolumeChanged;
        public event Action<float> OnSystemVolumeChanged;

        private const string MasterVolumeKey = "MasterVolume";
        private const string MusicVolumeKey = "MusicVolume";
        private const string SFXVolumeKey = "SFXVolume";
        private const string SystemVolumeKey = "SystemVolume";

        public GameSettings()
        {
            Load();
        }

        public void Save()
        {
            PlayerPrefs.SetFloat(MasterVolumeKey, MasterVolume);
            PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
            PlayerPrefs.SetFloat(SFXVolumeKey, SFXVolume);
            PlayerPrefs.SetFloat(SystemVolumeKey, SystemVolume);
            
            // Debug.Log($"Saved Game Settings");
        }

        private void Load()
        {
            MasterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, 0.8f);
            MusicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 0.8f);
            SFXVolume = PlayerPrefs.GetFloat(SFXVolumeKey, 0.8f);
            SystemVolume = PlayerPrefs.GetFloat(SystemVolumeKey, 0.8f);
            
            // Screen.SetResolution(1280, 720, false);
            Screen.SetResolution(1280, 720, true);
            // Debug.Log($"Loaded Game Settings");
        }
        
        public void SetAudioVolume(AudioController.MixerType mixerType, float volumePercent)
        {
            switch (mixerType)
            {
                case AudioController.MixerType.Master:
                    MasterVolume = volumePercent;
                    OnMasterVolumeChanged?.Invoke(MasterVolume);
                    break;
                case AudioController.MixerType.Music:
                    MusicVolume = volumePercent;
                    OnMusicVolumeChanged?.Invoke(MusicVolume);
                    break;
                case AudioController.MixerType.SFX:
                    SFXVolume = volumePercent;
                    OnSFXVolumeChanged?.Invoke(SFXVolume);
                    break;
                case AudioController.MixerType.System:
                    SystemVolume = volumePercent;
                    OnSystemVolumeChanged?.Invoke(SystemVolume);
                    break;
            }
        }
    }
}