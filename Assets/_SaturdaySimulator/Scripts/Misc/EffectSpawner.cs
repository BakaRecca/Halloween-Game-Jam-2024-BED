using UnityEngine;

namespace SaturdaySimulator
{
    public abstract class EffectSpawner
    {
        public static void Spawn(GameObject effectPrefab, Vector3 position, float lifespan = 1f)
        {
            // Do we have an effect to spawn?
            if (effectPrefab == null)
                return;
    
            // Spawn the effect and remove it after some time (lifespan)
            var effect = Object.Instantiate(effectPrefab, position, effectPrefab.transform.rotation);
            Object.Destroy(effect, lifespan);
        }
    }
}