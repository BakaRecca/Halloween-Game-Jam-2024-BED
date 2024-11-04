namespace Baka.Utilities.Logger
{
    public interface ILog
    {
        public void Log(string message, string methodName = "");
        public void LogWarning(string message, string methodName = "");
        public void LogError(string message, string methodName = "");
    }
}