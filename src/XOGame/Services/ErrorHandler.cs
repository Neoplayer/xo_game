using System;
using System.Collections.Generic;

namespace XOGame.Services
{
    /// <summary>
    /// Handles application errors and logging
    /// </summary>
    public class ErrorHandler
    {
        private readonly List<string> _errorLog = new List<string>();

        /// <summary>
        /// Logs an error message
        /// </summary>
        /// <param name="message">Error message to log</param>
        public void LogError(string message)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var errorEntry = $"[{timestamp}] ERROR: {message}";
            _errorLog.Add(errorEntry);
        }

        /// <summary>
        /// Logs an exception
        /// </summary>
        /// <param name="exception">Exception to log</param>
        public void LogException(Exception exception)
        {
            var message = $"Exception: {exception.Message}\nStack Trace: {exception.StackTrace}";
            LogError(message);
        }

        /// <summary>
        /// Gets all error logs
        /// </summary>
        /// <returns>List of error log entries</returns>
        public IReadOnlyList<string> GetErrorLogs()
        {
            return _errorLog.AsReadOnly();
        }

        /// <summary>
        /// Clears all error logs
        /// </summary>
        public void ClearLogs()
        {
            _errorLog.Clear();
        }

        /// <summary>
        /// Checks if there are any errors logged
        /// </summary>
        /// <returns>True if there are errors</returns>
        public bool HasErrors()
        {
            return _errorLog.Count > 0;
        }
    }
}
