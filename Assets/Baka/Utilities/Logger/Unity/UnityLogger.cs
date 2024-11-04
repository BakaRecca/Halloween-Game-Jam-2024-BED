using UnityEngine;

namespace Baka.Utilities.Logger
{
    [System.Flags]
    public enum TryMode
    {
        Nothing = 0,
        Try = 1 << 0,
        Catch = 1 << 1,
        Result = 1 << 2
        // ,Everything = 7
    }
    
    [System.Serializable]
    public class UnityLogger : LoggerBase, ILog
    {
        #region Variables

        [SerializeField] private LogMode _mode;
        [SerializeField] private TryMode _tryMode;

        public LogMode Mode => _mode;
        public TryMode TryMode => _tryMode;
        
        private Object _context;
        
        #endregion

        #region Constructors

        // public Logger(string className, Object context = null)
        // {
        //     _className = className;
        //     _context = context;
        // }
        
        // public Logger(string className, Object context = null, LogMode mode = LogMode.Critical)
        public UnityLogger(string className, LogMode mode, Object context = null)
        {
            _className = className;
            _mode = mode;
            _context = context;
        }
        
        public UnityLogger(string className, LogMode mode, TryMode tryMode, Object context = null)
        {
            _className = className;
            _mode = mode;
            _tryMode = tryMode;
            _context = context;
        }

        #endregion

        #region Initialize

        public void Initialize(string className, Object context)
        {
            _className = className;
            _context = context;
        }

        #endregion

        public void SetContext(Object context)
        {
            _context = context;
        }

        #region ILog

        public void Log(string message, string methodName = "")
        {
            if (_mode != LogMode.Verbose)
                return;
            
            Debug.Log($"[{_className}]{MethodName(methodName)} - {message}", _context);
        }
        
        public void LogWarning(string message, string methodName = "")
        {
            if (_mode is LogMode.None or LogMode.Critical)
                return;
            
            Debug.LogWarning($"<color=yellow>[{_className}]{MethodName(methodName)}</color> - {message}", _context);
        }
        
        public void LogError(string message, string methodName = "")
        {
            if (_mode == LogMode.None)
                return;
            
            Debug.LogError($"<color=red>[{_className}]{MethodName(methodName)}</color> - {message}", _context);
        }

        #endregion
        
        public void Log(string message, string methodName, TryMode tryMode)
        {
            if (!_tryMode.HasFlag(tryMode))
                return;
            
            Log(message, methodName);
        }
        
        public void LogWarning(string message, string methodName, TryMode tryMode)
        {
            if (!_tryMode.HasFlag(tryMode))
                return;
            
            LogWarning(message, methodName);
        }
        
        public void LogError(string message, string methodName, TryMode tryMode)
        {
            if (!_tryMode.HasFlag(tryMode))
                return;
            
            LogError(message, methodName);
        }
    }
}