namespace Baka.Utilities.Logger
{
    public abstract class LoggerBase
    {
        protected string _className;

        public void SetClassName(string className)
        {
            _className = className;
        }
        
        protected static string MethodName(string name)
        {
            return string.IsNullOrWhiteSpace(name) ? name : $" - [{name}]";
        }
    }
}