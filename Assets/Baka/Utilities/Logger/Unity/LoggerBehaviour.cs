using UnityEngine;
using Object = UnityEngine.Object;

namespace Baka.Utilities.Logger
{
    public class LoggerBehaviour : MonoBehaviour
    {
        [SerializeField] private UnityLogger unityLogger;
        public UnityLogger UnityLogger => unityLogger;

        public void Initialize(string className, LogMode logMode = LogMode.Critical, Object context = null)
        {
            unityLogger = new UnityLogger(className, logMode, context == null ? gameObject : context);
        }

        public void Log(string message, string methodName = "")
        {
            unityLogger.Log(message, methodName);
        }
        
        public void LogWarning(string message, string methodName = "")
        {
            unityLogger.LogWarning(message, methodName);
        }
        
        public void LogError(string message, string methodName = "")
        {
            unityLogger.LogError(message, methodName);
        }
    }
}