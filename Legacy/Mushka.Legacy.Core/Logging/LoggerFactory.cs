using Mushka.Legacy.Core.Extensibility.Logging;
using NLog;
using ILogger = Mushka.Legacy.Core.Extensibility.Logging.ILogger;

namespace Mushka.Legacy.Core.Logging
{
    internal class LoggerFactory : ILoggerFactory
    {
        private const string DefaultLoggerName = "Mushka.Accounting.";

        public ILogger CreateLogger(string loggerName) => new Logger(LogManager.GetLogger(DefaultLoggerName + loggerName));
    }
}