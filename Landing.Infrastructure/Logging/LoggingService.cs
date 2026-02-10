using Landing.Application.Common.Interfaces.Services;
using Landing.Domain.Enums;
using Serilog;
using System.Text;

namespace Landing.Infrastructure.Logging
{
    public class LoggingService : ILoggingService
    {
        private readonly ILogger _logger;

        public LoggingService()
        {
            Console.OutputEncoding = Encoding.UTF8; 
            _logger = Log.ForContext<LoggingService>();
        }

        private string CleanMessage(string? message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return "Operation failed (no message provided).";

            if (message.Contains("???"))
                return $"Operation failed (unreadable text): {message}";

            return message;
        }

        public void LogUserActivity(string userId, string action, string entity, string? entityId = null, string? details = null)
        {
            var logMessage = $"User Activity | User: {userId} | Action: {action} | Entity: {entity}";
            if (!string.IsNullOrEmpty(entityId))
                logMessage += $" | EntityId: {entityId}";
            if (!string.IsNullOrEmpty(details))
                logMessage += $" | Details: {details}";

            _logger.Information(CleanMessage(logMessage));
        }

        public void LogSystemOperation(string operation, string? details = null, LogLevel level = LogLevel.Information)
        {
            var logMessage = $"System Operation | Operation: {operation}";
            if (!string.IsNullOrEmpty(details))
                logMessage += $" | Details: {details}";

            logMessage = CleanMessage(logMessage);

            switch (level)
            {
                case LogLevel.Debug:
                    _logger.Debug(logMessage);
                    break;
                case LogLevel.Information:
                    _logger.Information(logMessage);
                    break;
                case LogLevel.Warning:
                    _logger.Warning(logMessage);
                    break;
                case LogLevel.Error:
                    _logger.Error(logMessage);
                    break;
                case LogLevel.Fatal:
                    _logger.Fatal(logMessage);
                    break;
            }
        }

        public void LogSecurityEvent(string userId, string action, string? ipAddress = null, string? details = null)
        {
            var logMessage = $"Security Event | User: {userId} | Action: {action}";
            if (!string.IsNullOrEmpty(ipAddress))
                logMessage += $" | IP: {ipAddress}";
            if (!string.IsNullOrEmpty(details))
                logMessage += $" | Details: {details}";

            _logger.Warning(CleanMessage(logMessage));
        }

        public void LogPerformanceMetric(string operation, TimeSpan duration, string? context = null)
        {
            var logMessage = $"Performance | Operation: {operation} | Duration: {duration.TotalMilliseconds:F2}ms";
            if (!string.IsNullOrEmpty(context))
                logMessage += $" | Context: {context}";

            logMessage = CleanMessage(logMessage);

            if (duration.TotalMilliseconds > 1000)
                _logger.Warning(logMessage);
            else
                _logger.Debug(logMessage);
        }

        public void LogDataAccess(string userId, string operation, string entity, string? entityId = null, string? details = null)
        {
            var logMessage = $"Data Access | User: {userId} | Operation: {operation} | Entity: {entity}";
            if (!string.IsNullOrEmpty(entityId))
                logMessage += $" | EntityId: {entityId}";
            if (!string.IsNullOrEmpty(details))
                logMessage += $" | Details: {details}";

            _logger.Information(CleanMessage(logMessage));
        }

        public void LogValidationFailure(string userId, string entity, string field, string reason)
        {
            var logMessage = $"Validation Failure | User: {userId} | Entity: {entity} | Field: {field} | Reason: {reason}";
            _logger.Warning(CleanMessage(logMessage));
        }

        public void LogBusinessRuleViolation(string userId, string entity, string rule, string? details = null)
        {
            var logMessage = $"Business Rule Violation | User: {userId} | Entity: {entity} | Rule: {rule}";
            if (!string.IsNullOrEmpty(details))
                logMessage += $" | Details: {details}";

            _logger.Warning(CleanMessage(logMessage));
        }
    }
}
