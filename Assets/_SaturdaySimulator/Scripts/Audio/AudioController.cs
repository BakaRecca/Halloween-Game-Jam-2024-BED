using UnityEngine;

namespace SaturdaySimulator
{
    public class AudioController : MonoBehaviour
    {
        private static AudioController _instance;
        
        [SerializeField] private AudioSource _sfxSourcePrefab;

        public AudioSource[] SFXSources { get; private set; }

        private const int MaxSFXSources = 16;
        
        public AudioSource SFXSourcePrefab => _sfxSourcePrefab;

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