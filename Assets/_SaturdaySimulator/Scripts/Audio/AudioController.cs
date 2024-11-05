using UnityEngine;

namespace SaturdaySimulator
{
    public class AudioController : MonoBehaviour
    {
        public static AudioController Instance { get; private set; }
        
        [SerializeField] private AudioSource _sfxSource;
        
        public AudioSource SfxSource => _sfxSource;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
            
            DontDestroyOnLoad(gameObject);
        }
    }
}