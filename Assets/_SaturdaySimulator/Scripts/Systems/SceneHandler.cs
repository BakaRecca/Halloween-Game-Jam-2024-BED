using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace SaturdaySimulator
{
    public enum SceneType
    {
        MainMenu = 0,
        Game1_GetDressed = 1
    }
    
    public class SceneHandler : MonoBehaviour
    {
        private static SceneHandler _instance;

        public bool IsLoading { get; private set; }
        public event Action SceneLoaded;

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
            
            Locator.ProvideSceneLoader(this);
        }

        public void LoadScene(SceneType scene)
        {
            IsLoading = true;
            
            EventSystem.current.SetSelectedGameObject(null);
            
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            
            SceneManager.LoadScene((int)scene);
        }

        private void OnSceneLoaded(Scene arg0, LoadSceneMode arg1)
        {
            SceneLoaded?.Invoke();
        }
    }
}
