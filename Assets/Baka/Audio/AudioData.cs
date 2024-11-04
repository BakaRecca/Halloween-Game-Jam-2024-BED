using UnityEngine;
using Random = UnityEngine.Random;

namespace Baka.Audio
{
    [CreateAssetMenu(fileName = "New AudioData", menuName = "Baka/Audio/Data")]
    public class AudioData : ScriptableObject
    {
        #region Variables
        
        [SerializeField] private AudioClip[] clips;
        [SerializeField, Range(0, 1)] private float volume;
        [SerializeField] private bool randomizePitch;
        [SerializeField] private float pitch;

        #region Properties
        
        public AudioClip Clip => clips.Length > 1 ? clips[Random.Range(0, clips.Length)] : clips[0];
        public float Volume => volume;
        public float Pitch => randomizePitch ? Random.Range(0.75f, 1.25f) : pitch;
        
        #endregion
        
        #endregion

        #region Unity Event Functions

        private void Reset()
        {
            volume = 1f;
            pitch = 1f;
        }

        #endregion

        #region Logic

        public void PreviewAudio(AudioSource previewSource)
        {
            if (previewSource.isPlaying)
                return;

            if (clips == null)
                return;

            previewSource.clip = Clip;
            previewSource.volume = volume;
            previewSource.pitch = Pitch;
            previewSource.Play();
        }
        
        #endregion
    }
}
