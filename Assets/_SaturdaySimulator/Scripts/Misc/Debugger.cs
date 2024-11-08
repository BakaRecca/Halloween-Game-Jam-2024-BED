#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace SaturdaySimulator
{
    public class Debugger : MonoBehaviour
    {
        private static Debugger _instance;
        
        [SerializeField] private InputActionReference _reloadAction;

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
            
            _reloadAction.ToInputAction().Enable();
            _reloadAction.ToInputAction().performed += _ => ReloadScene();
        }

        private static void ReloadScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
#endif