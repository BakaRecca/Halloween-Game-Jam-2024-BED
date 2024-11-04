using UnityEngine;

namespace Baka.Audio
{
    public interface IAudioService
    {
        public void PlaySound(AudioData audioData);
        public void PlaySound(AudioClip clip, float volume = 1f, float pitch = 1f);
        public void PlaySystemSound(AudioData audioData);
        public void PlaySystemSound(AudioClip clip, float volume = 1f, float pitch = 1f);
        public void PlayMusic(AudioData audioData);
        public void PlayMusic(AudioClip clip, float volume = 1f, float pitch = 1f, bool loop = true);
        public void StopMusic();
        public void PauseMusic();
        public void UnPauseMusic();
        public void SetMixerVolume(MixerType mixerType, float volumePercent);
    }
    
    public enum MixerType
    {
        Master,
        Music,
        SFX,
        SystemSound
    }

    public class AudioClipSettings
    {
        public float Volume = 1f;
        public float Pitch = 1f;
    }
}