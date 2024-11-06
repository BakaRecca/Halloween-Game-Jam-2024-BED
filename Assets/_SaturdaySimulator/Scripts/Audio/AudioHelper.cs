using Baka.Audio;
using UnityEngine;

namespace SaturdaySimulator
{
    public static class AudioHelper
    {
        // private static readonly bool _log = false;

        private static AudioController Audio => Locator.Audio;

        private const float DefaultSpatialBlend = 0.4f;

        public static void PlaySound(AudioData audioData, AudioSource source)
        {
            // if (_log)
            //     Debug.Log($"AudioController [PlaySound] - name: {audioData.name}, volume: {audioData.Volume}, pitch: {audioData.Pitch}");

            if (!source)
                return;

            source.clip = audioData.Clip;
            source.volume = audioData.Volume;
            source.pitch = audioData.Pitch;
            source.Play();
        }

        public static void PlaySound(AudioData audioData, AudioSource[] sources)
        {
            PlaySound(audioData, GetAvailableAudioSource(sources));
        }
        
        // /// <summary>
        // /// Plays an AudioClip with 2D sound one time.
        // /// </summary>
        // /// <param name="clip">Audio data to play.</param>
        // /// <param name="volume">Playback volume.</param>
        // /// <returns></returns>
        public static AudioSource Play2DClip(AudioData audioData, AudioSource source)
        {
            return PlayClipAtPoint(audioData, source, default, 0f);
        }
        
        public static AudioSource Play3DClip(AudioData audioData, AudioSource source, Vector2 position)
        {
            return PlayClipAtPoint(audioData, source, position);
        }
        
        public static AudioSource Play3DClip(AudioData audioData, Vector2 position)
        {
            var source = GetAvailableAudioSource(Audio.SFXSources);
            return PlayClipAtPoint(audioData, source, position);
        }
    
        private const float SoundBuffer = 0.01f;
        
        /// <summary>
        /// Plays an AudioClip at a given position in world space one time.
        /// </summary>
        /// <param name="audioData">Audio data to play.</param>
        /// <param name="source">AudioSource to play grab settings from.</param>
        /// <param name="position">Position in world space from which sound originates.</param>
        /// <param name="spatialBlend">Goes from 0 (2D) and 1 (3D).</param>
        /// <returns></returns>
        public static AudioSource PlayClipAtPoint(AudioData audioData, AudioSource source, Vector3 position = default, float spatialBlend = DefaultSpatialBlend)
        {
            if (audioData.Clip == null)
            {
                Debug.LogWarning($"PlayClipAtPoint was called with a null AudioClip.");
                return null;
            }
        
            GameObject gameObject = new GameObject("SoundPlayer - One shot audio") { transform = { position = position } };
            
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.outputAudioMixerGroup = source.outputAudioMixerGroup;
            audioSource.clip = audioData.Clip;
            audioSource.spatialBlend = spatialBlend;
            audioSource.volume = audioData.Volume;
            audioSource.pitch = audioData.Pitch;
            audioSource.Play();
        
            Object.Destroy(gameObject, audioData.Clip.length + SoundBuffer);
            return audioSource;
        }
        
        public static AudioSource GetAvailableAudioSource(AudioSource[] audioSources)
        {
            foreach (var source in audioSources)
            {
                if (!source.isPlaying)
                    return source;
            }
            
            Debug.LogWarning($"All sources are playing! Consider adding more audio sources.");
            return audioSources[0];
        }
    }
}