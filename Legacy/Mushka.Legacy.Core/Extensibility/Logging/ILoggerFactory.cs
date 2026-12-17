namespace Mushka.Legacy.Core.Extensibility.Logging
{
    public interface ILoggerFactory
    {
        ILogger CreateLogger(string loggerName);
    }
}