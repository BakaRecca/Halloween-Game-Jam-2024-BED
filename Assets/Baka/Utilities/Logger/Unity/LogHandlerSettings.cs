using UnityEngine;

namespace Baka.Utilities.Logger
{
    public class LogHandlerSettings : MonoBehaviour
    {
        [Tooltip("Only logs of this level or higher will appear in the console.")]
        [SerializeField] private LogMode _editorLogMode = LogMode.Critical;

        private static LogHandlerSettings s_logHandlerSettings;

        // [SerializeField] private PopUpUI _popUp;
        
        public static LogHandlerSettings Instance
        {
            get
            {
                if (s_logHandlerSettings != null) return s_logHandlerSettings;
                return s_logHandlerSettings = FindFirstObjectByType<LogHandlerSettings>();
            }
        }

        private void Awake()
        {
            LogHandler.Get().Mode = _editorLogMode;
            // DontDestroyOnLoad(gameObject);
            // Debug.Log($"Starting project with Log Level: {_editorLogMode.ToString()}");
        }

        public void OnValidate()
        {
            LogHandler.Get().Mode = _editorLogMode;
        }

        // public void SpawnErrorPopup(string errorMessage)
        // {
        //     _popUp.ShowPopup(errorMessage);
        // }
    }
}