using UnityEngine;

namespace SaturdaySimulator
{
    public class FootstepController : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        public void Footstep()
        {
            _player.PlayFootstepSound();
        }
    }
}
