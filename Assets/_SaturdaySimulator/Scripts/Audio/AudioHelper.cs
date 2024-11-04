using Baka.Audio;
using UnityEngine;

namespace SaturdaySimulator
{
    public static class AudioHelper
    {
        private const bool _log = false;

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
    }
}