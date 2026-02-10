using System.Net;
using Serilog;
namespace Landing.Application.Common.Models
{
    public class OperationResult<T>
    {
        public bool Success { get; private set; } = false;
        public string OperationName { get; private set; }
        public string Message { get; private set; } = string.Empty;
        public string? ExMessage { get; private set; } = string.Empty;
        public DateTime OperationDate { get; private set; } = DateTime.Now;
        public HttpStatusCode Status { get; private set; }
        public virtual T? Object { get; private set; }
        public virtual List<T>? List { get; set; } = [];
        public int? TotalCount { get; private set; }
        public OperationResult(string operationName)
        {
            OperationName = operationName;
            Status = HttpStatusCode.BadRequest;
        }
        public OperationResult<T> Succeed(string message)
        {
            SetSuccessState(message, HttpStatusCode.OK);
            LogOperation("SUCCESS", message);
            return this;
        }
        public OperationResult<T> Succeed(string message, HttpStatusCode status)
        {
            SetSuccessState(message, status);
            LogOperation("SUCCESS", message);
            return this;
        }
        public OperationResult<T> Succeed(string message, T? @object)
        {
            SetSuccessState(message, HttpStatusCode.OK, @object);
            LogOperation("SUCCESS", message);
            return this;
        }
        public OperationResult<T> Succeed(string message, HttpStatusCode status, T? @object)
        {
            SetSuccessState(message, status, @object);
            LogOperation("SUCCESS", message);
            return this;
        }
        public OperationResult<T> Succeed(string message, HttpStatusCode status, List<T>? list, int totalCount)
        {
            SetSuccessState(message, status, default, list, totalCount);
            LogOperation("SUCCESS", message);
            return this;
        }
        public OperationResult<T> Succeed(string message, string? exMessage, List<T>? list, int totalCount)
        {
            SetSuccessState(message, HttpStatusCode.OK, default, list, totalCount, exMessage);
            LogOperation("SUCCESS", message, exMessage);
            return this;
        }
        public OperationResult<T> Succeed(string message, T? @object, List<T>? list, int totalCount)
        {
            SetSuccessState(message, HttpStatusCode.OK, @object, list, totalCount);
            LogOperation("SUCCESS", message);
            return this;
        }
        public OperationResult<T> Succeed(string message, HttpStatusCode status, T? @object, List<T>? list, int totalCount)
        {
            SetSuccessState(message, status, @object, list, totalCount);
            LogOperation("SUCCESS", message);
            return this;
        }
        public OperationResult<T> Succeed(string message, HttpStatusCode status, List<T>? list)
        {
            SetSuccessState(message, status, default, list, list.Count);
            LogOperation("SUCCESS", message);
            return this;
        }
        public OperationResult<T> Succeed(string message, string? exMessage, List<T>? list)
        {
            SetSuccessState(message, HttpStatusCode.OK, default, list, list.Count, exMessage);
            LogOperation("SUCCESS", message, exMessage);
            return this;
        }
        public OperationResult<T> Succeed(string message, T? @object, List<T>? list)
        {
            SetSuccessState(message, HttpStatusCode.OK, @object, list, list.Count);
            LogOperation("SUCCESS", message);
            return this;
        }
        public OperationResult<T> Succeed(string message, HttpStatusCode status, T? @object, List<T>? list)
        {
            SetSuccessState(message, status, @object, list, list.Count);
            LogOperation("SUCCESS", message);
            return this;
        }
        public OperationResult<T> Failed(string message)
        {
            SetFailureState(message, HttpStatusCode.BadRequest);
            LogOperation("FAILURE", message);
            return this;
        }
        public OperationResult<T> Failed(string message, T? @object)
        {
            SetFailureState(message, HttpStatusCode.BadRequest, null, @object);
            LogOperation("FAILURE", message);
            return this;
        }
        public OperationResult<T> Failed(string message, string? exMessage)
        {
            SetFailureState(message, HttpStatusCode.BadRequest, exMessage);
            LogOperation("FAILURE", message, exMessage);
            return this;
        }
        public OperationResult<T> Failed(string message, string? exMessage, T? @object)
        {
            SetFailureState(message, HttpStatusCode.BadRequest, exMessage, @object);
            LogOperation("FAILURE", message, exMessage);
            return this;
        }
        public OperationResult<T> Failed(string message, HttpStatusCode status)
        {
            SetFailureState(message, status);
            LogOperation("FAILURE", message);
            return this;
        }
        public OperationResult<T> Failed(string message, HttpStatusCode status, T? @object)
        {
            SetFailureState(message, status, null, @object);
            LogOperation("FAILURE", message);
            return this;
        }
        public OperationResult<T> Failed(string message, string? exMessage, HttpStatusCode status)
        {
            SetFailureState(message, status, exMessage);
            LogOperation("FAILURE", message, exMessage);
            return this;
        }
        public OperationResult<T> Failed(string message, string? exMessage, HttpStatusCode status, T? @object)
        {
            SetFailureState(message, status, exMessage, @object);
            LogOperation("FAILURE", message, exMessage);
            return this;
        }
        public OperationResult<T> Failed(string message, List<T>? list)
        {
            SetFailureState(message, HttpStatusCode.BadRequest, null, default, list);
            LogOperation("FAILURE", message);
            return this;
        }
        public OperationResult<T> Failed(string message, HttpStatusCode status, List<T>? list)
        {
            SetFailureState(message, status, null, default, list);
            LogOperation("FAILURE", message);
            return this;
        }
        public OperationResult<T> Failed(string message, string? exMessage, List<T>? list)
        {
            SetFailureState(message, HttpStatusCode.BadRequest, exMessage, default, list);
            LogOperation("FAILURE", message, exMessage);
            return this;
        }
        public OperationResult<T> Failed(string message, string? exMessage, HttpStatusCode status, List<T>? list)
        {
            SetFailureState(message, status, exMessage, default, list);
            LogOperation("FAILURE", message, exMessage);
            return this;
        }
        private void SetSuccessState(string message, HttpStatusCode status, T? @object = default, List<T>? list = null, int? totalCount = null, string? exMessage = "")
        {
            Success = true;
            Message = message;
            Status = status;
            Object = @object;
            if (list != null) List = list;
            TotalCount = totalCount;
            ExMessage = exMessage;
        }
        private void SetFailureState(string message, HttpStatusCode status, string? exMessage = null, T? @object = default, List<T>? list = null)
        {
            Success = false;
            Message = message;
            Status = status;
            if (exMessage != null) ExMessage = exMessage;
            Object = @object;
            if (list != null) List = list;
            TotalCount = null;
        }
        private void LogOperation(string resultType, string message, string? errorMessage = null)
        {
            var logMessage = $"[{OperationName}] {resultType}: {message}";
            if (resultType == "SUCCESS")
            {
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    Log.Warning("{LogMessage} | Warning: {ErrorMessage}", logMessage, errorMessage);
                }
                else
                {
                    Log.Information("{LogMessage}", logMessage);
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    Log.Error("{LogMessage} | ErrorDetail: {ErrorMessage}", logMessage, errorMessage);
                }
                else
                {
                    Log.Warning("{LogMessage} | Note: Failure without detailed error message.", logMessage);
                }
            }
        }
    }
}