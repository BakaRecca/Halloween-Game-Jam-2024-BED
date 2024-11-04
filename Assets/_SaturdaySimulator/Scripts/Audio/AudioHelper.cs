using Baka.Audio;
using UnityEngine;

namespace SaturdaySimulator
{
    public static class AudioHelper
    {
        private static readonly bool _log = false;

        public static void PlaySound(AudioData audioData, AudioSource source)
        {
            if (_log)
                Debug.Log($"AudioController [PlaySound] - name: {audioData.name}, volume: {audioData.Volume}, pitch: {audioData.Pitch}");
            
            // AudioSource.PlayClipAtPoint(audioData.AudioClip, Vector3.zero, audioData.Volume);
            // AudioSource source = GetAvailableSource(_sfxSources);

            if (!source)
                return;

            source.clip = audioData.Clip;
            source.volume = audioData.Volume;
            source.pitch = audioData.Pitch;
            source.Play();
        }
        
        // public void PlaySound(AudioClip clip, float volume = 1f, float pitch = 1f)
        // {
        //     if (_log)
        //         Debug.Log($"AudioController [PlaySound] - name: {clip.name}, volume: {volume}, pitch: {pitch}");
        //     
        //     // AudioSource.PlayClipAtPoint(audioData.AudioClip, Vector3.zero, audioData.Volume);
        //     AudioSource source = GetAvailableSource(_sfxSources);
        //
        //     if (source == null)
        //         return;
        //
        //     source.clip = clip;
        //     source.volume = volume;
        //     source.pitch = pitch;
        //     source.Play();
        // }
        
        private const float SoundBuffer = 0.01f;
        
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
            return PlayClipAtPoint(audioData, source, position, 0.5f);
        }
    
        /// <summary>
        /// Plays an AudioClip at a given position in world space one time.
        /// </summary>
        /// <param name="audioData">Audio data to play.</param>
        /// <param name="source">AudioSource to play grab settings from.</param>
        /// <param name="position">Position in world space from which sound originates.</param>
        /// <param name="spatialBlend">Goes from 0 (2D) and 1 (3D).</param>
        /// <returns></returns>
        public static AudioSource PlayClipAtPoint(AudioData audioData, AudioSource source, Vector3 position = default, float spatialBlend = 1f)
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

        // /// <summary>
        // /// Plays an AudioClip with 2D sound one time.
        // /// </summary>
        // /// <param name="clip">Audio data to play.</param>
        // /// <param name="volume">Playback volume.</param>
        // /// <returns></returns>
        // public static AudioSource Play2DClip(AudioClip clip, float volume = 1f)
        // {
        //     return PlayClipAtPoint(clip, default, 0f, volume);
        // }
        //
        // /// <summary>
        // /// Plays an AudioClip at a given position in world space one time.
        // /// </summary>
        // /// <param name="clip">Audio data to play.</param>
        // /// <param name="position">Position in world space from which sound originates.</param>
        // /// <param name="spatialBlend">Goes from 0 (2D) and 1 (3D).</param>
        // /// <param name="volume">Playback volume.</param>
        // /// <returns></returns>
        // public static AudioSource PlayClipAtPoint(AudioClip clip, Vector3 position = default, float spatialBlend = 1f, float volume = 1f)
        // {
        //     if (clip == null)
        //     {
        //         Debug.LogWarning($"PlayClipAtPoint was called with a null AudioClip.");
        //         return null;
        //     }
        //
        //     GameObject gameObject = new GameObject("SoundPlayer - One shot audio") { transform = { position = position } };
        //
        //     AudioSource audioSource = gameObject.AddComponent<AudioSource>();
        //     audioSource.clip = clip;
        //     audioSource.spatialBlend = spatialBlend;
        //     audioSource.volume = volume;
        //     audioSource.Play();
        //
        //     Object.Destroy(gameObject, clip.length + SoundBuffer);
        //     return audioSource;
        // }
    }
}