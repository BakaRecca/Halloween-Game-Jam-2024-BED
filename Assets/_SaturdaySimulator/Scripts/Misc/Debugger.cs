using System;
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
            
#if UNITY_EDITOR            
            _reloadAction.ToInputAction().Enable();
            _reloadAction.ToInputAction().performed += _ => ReloadScene();
#endif
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                PlayerSave.UnlockAll();
            }
            else if (Input.GetKeyDown(KeyCode.L))
            {
                PlayerSave.LockAll();
            }
            // else if (Input.GetKeyDown(KeyCode.T))
            // {
            //     PlayerSave.TEST();
            // }
        }

#if UNITY_EDITOR
        private static void ReloadScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
#endif
    }
}
