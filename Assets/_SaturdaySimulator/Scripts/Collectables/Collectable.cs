using System;
using Baka.Audio;
using UnityEngine;

namespace SaturdaySimulator
{
    public class Collectable : MonoBehaviour
    {
        [SerializeField] protected ItemType _type;         // Determinants which type of item this is
        [SerializeField] private AudioData _collectSound;  // Reference to our collect sound effect
        [SerializeField] private GameObject _effectPrefab; // Reference to our effect prefab

        public ItemType Type => _type;
        
        private AudioSource _audioSource;

        private event Action Collected;     // Event called when we have collected this object

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            
            // Remove this object when Collected is invoked
            Collected += RemoveObject;
        }

        private void OnDestroy()
        {
            // Unsubscribe to all events
            Collected -= RemoveObject;
        
            // Prevents a warning/error from DOTween in case the component is still being used
            // transform.DOKill();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // We ignore all tags other than "Player" 
            if (!other.CompareTag("Player"))
                return;

            // Check if object has an Inventory component and grab it
            if (!other.TryGetComponent(out Inventory inventory))
                return;

            Collect(inventory);
        }
    
        // This virtual method may be overriden and is only called if the derived class calls base.Collect(inventory);
        protected virtual void Collect(Inventory inventory)
        {
            // Play a sound effect and spawn some effect
            PlaySound(_collectSound);
            EffectSpawner.Spawn(_effectPrefab, transform.position);
        
            // Inform all listeners that we have successfully done collecting
            Collected?.Invoke();
        }

        private void RemoveObject()
        {
            // Remove this gameObject
            Destroy(gameObject);
        }
        
        private void PlaySound(AudioData audioData)
        {
            // AudioHelper.PlaySound(audioData, _audioSource);
            AudioHelper.Play3DClip(audioData, _audioSource, transform.position);
            // AudioHelper.Play2DClip(audioData, _audioSource);
        }
    }

    public enum ItemType
    {
        Coin,
        Clothing
    }
}