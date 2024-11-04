using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace SaturdaySimulator
{
    public class Debugger : MonoBehaviour
    {
        [SerializeField] private InputActionReference _reloadAction;

        private void Awake()
        {
            _reloadAction.ToInputAction().Enable();
            _reloadAction.ToInputAction().performed += _ => ReloadScene();
        }

        private static void ReloadScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}