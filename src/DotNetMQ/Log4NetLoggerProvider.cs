using Microsoft.Extensions.Logging;

namespace DotNetMQ
{
    internal class Log4NetLoggerProvider : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName)
        {
            return new Log4NetLogger(categoryName);
        }

        public void Dispose()
        {
            // No resources to dispose for this provider
        }
    }
}
