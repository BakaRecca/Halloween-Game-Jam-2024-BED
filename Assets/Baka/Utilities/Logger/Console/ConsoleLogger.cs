namespace Baka.Utilities.Logger
{
    public class ConsoleLogger : LoggerBase, ILog
    {
        #region Variables
        
        private readonly LogMode _mode;
        
        #endregion

        #region Constructors

        public ConsoleLogger(string className, LogMode mode = LogMode.Critical)
        {
            _className = className;
            _mode = mode;
        }

        #endregion

        #region ILog
        
        public void Log(string message, string methodName = "")
        {
            if (_mode != LogMode.Verbose)
                return;
            
            System.Console.WriteLine($"[{_className}]{MethodName(methodName)} - {message}");
        }

        public void LogWarning(string message, string methodName = "")
        {
            if (_mode is LogMode.None or LogMode.Critical)
                return;
            
            System.Console.WriteLine($"<color=yellow>[{_className}]{MethodName(methodName)}</color> - {message}");
        }

        public void LogError(string message, string methodName = "")
        {
            if (_mode == LogMode.None)
                return;
            
            System.Console.WriteLine($"<color=red>[{_className}]{MethodName(methodName)}</color> - {message}");
        }
        
        #endregion
    }
}