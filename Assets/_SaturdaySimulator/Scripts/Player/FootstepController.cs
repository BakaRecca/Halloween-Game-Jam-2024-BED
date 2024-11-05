using System;
using System.Collections.Generic;
using Baka.Audio;
using UnityEngine;

namespace SaturdaySimulator
{
    public class FootstepController : MonoBehaviour
    {
        [SerializeField] private AudioSource[] _audioSources;
        [SerializeField] private List<AudioData> _footstepSounds;
        
        public string Tag { get; set; }
        
        private const string WoodTag  = "Wood";
        private const string BedTag  = "Bed";

        private int WoodIndex = 0;
        private int BedIndex = 1;

        private enum SoundType
        {
            Footstep = 0,
            Land
        }

        private void Awake()
        {
            var soundTypes = Enum.GetNames(typeof(SoundType)).Length;
            
            WoodIndex *= soundTypes;
            BedIndex *= soundTypes;
        }

        public void SetAudioSources(AudioSource[] audioSources)
        {
            _audioSources = audioSources;
        }

        public void PlayFootstep() => AudioHelper.PlaySound(GetAudioData((int)SoundType.Footstep), _audioSources);

        public void PlayLand() => AudioHelper.PlaySound(GetAudioData((int)SoundType.Land), _audioSources);

        private AudioData GetAudioData(int soundType)
        {
            int tagIndex = Tag switch
            {
                WoodTag => WoodIndex,
                BedTag  => BedIndex,
                _       => 0
            };

            return _footstepSounds[tagIndex + soundType];
        }
    }
}
