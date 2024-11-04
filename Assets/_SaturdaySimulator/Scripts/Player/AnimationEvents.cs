using UnityEngine;

namespace SaturdaySimulator
{
    public class AnimationEvents : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        public void Footstep()
        {
            _player.PlayFootstepSound();
        }
    }
}
