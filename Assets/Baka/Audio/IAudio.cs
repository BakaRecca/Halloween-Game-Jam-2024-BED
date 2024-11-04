using UnityEngine;

namespace Baka.Audio
{
    public interface IAudio
    {
        public void Play(AudioClip clip, float volume = 1f);
        public void Stop(AudioClip clip);
        
    }
}
