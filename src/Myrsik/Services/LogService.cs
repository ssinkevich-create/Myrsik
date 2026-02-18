using Myrsik.Data.Interfaces;
using Microsoft.Extensions.Logging;
using System;

namespace Myrsik.Services
{
    public class LogService : ILogService
    {
        private readonly ILogger<LogService> _logger;

        public LogService(ILogger<LogService> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Info(string message)
        {
            _logger.LogInformation(message);
        }

        public void Error(string message)
        {
            _logger.LogError(message);
        }

        public void Error(Exception ex)
        {
            _logger.LogError(ex, ex.Message);
        }

        public void Error(Exception ex, string message)
        {
            _logger.LogError(ex, message);
        }

        public void Warning(string message)
        {
            _logger.LogWarning(message);
        }

        public void Debug(string message)
        {
            _logger.LogDebug(message);
        }

        public void Fatal(string message)
        {
            _logger.LogCritical(message);
        }
    }
}