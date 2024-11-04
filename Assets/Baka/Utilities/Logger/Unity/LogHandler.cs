using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Baka.Utilities.Logger
{
    public class LogHandler : ILogHandler
    {
        #region Variables

        public LogMode Mode = LogMode.Critical;

        private static LogHandler s_instance;
        private readonly ILogHandler _defaultLogHandler = Debug.unityLogger.logHandler;
        
        public static LogHandler Get()
        {
            if (s_instance != null)
                return s_instance;
            
            s_instance = new LogHandler();
            Debug.unityLogger.logHandler = s_instance;
            
            return s_instance;
        }

        #endregion

        #region ILogHandler

        public void LogFormat(LogType logType, Object context, string format, params object[] args)
        {
            switch (logType)
            {
                // Exceptions are captured by LogException and should always be logged.
                case LogType.Exception:
                    return;
                case LogType.Error:
                case LogType.Assert:
                    _defaultLogHandler.LogFormat(logType, context, format, args);
                    return;
            }

            if (Mode == LogMode.Critical)
                return;

            if (logType == LogType.Warning)
            {
                _defaultLogHandler.LogFormat(logType, context, format, args);
                return;
            }

            if (Mode != LogMode.Verbose)
                return;
            
            _defaultLogHandler.LogFormat(logType, context, format, args);
        }

        public void LogException(Exception exception, Object context)
        {
            _defaultLogHandler.LogException(exception, context);
        }

        #endregion
    }
}