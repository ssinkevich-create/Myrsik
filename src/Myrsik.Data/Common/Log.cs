using NLog;
using System;
using Microsoft.Extensions.Logging;

namespace Myrsik.Data.Common
{
    public class Log
    {
        private static ILogger<Log> _logger;
        public static void Initialize(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<Log>();
        }


        public static void Info(string message)
        {
            _logger.LogInformation(message);
        }

        public static void Error(string message)
        {
            _logger.LogError(message);
        }

        public static void Error(Exception ex)
        {
            _logger.LogError(ex.ToString());
        }

        public static void Warn(string message)
        {
            _logger.LogWarning(message);
        }

        public static void Debug(string message)
        {
            _logger.LogDebug(message);
        }

        public static void Fatal(string message)
        {
            _logger.LogCritical(message);
        }
    }
}
