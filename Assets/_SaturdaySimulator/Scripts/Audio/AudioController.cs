using UnityEngine;

namespace SaturdaySimulator
{
    public class AudioController : MonoBehaviour
    {
        public static AudioController Instance { get; private set; }
        
        [SerializeField] private AudioSource _sfxSourcePrefab;

        public AudioSource[] SFXSources { get; private set; }

        private const int MaxSFXSources = 16;
        
        public AudioSource SFXSourcePrefab => _sfxSourcePrefab;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
            
            DontDestroyOnLoad(gameObject);

            Initialize();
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
    }
}