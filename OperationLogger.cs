using System;
using System.Collections.Generic;

namespace OSFileManager
{
    // Thread-safe log. Many threads (copy, move, search...) can write at the same time.
    public class OperationLogger
    {
        private readonly List<OperationInfo> logs = new List<OperationInfo>();
        private readonly object logLock = new object();     // synchronization object

        // The form subscribes to these to update lstLog. They are raised on the
        // CALLER's thread, so the form must use Invoke/BeginInvoke inside the handler.
        public event Action<OperationInfo>? OperationLogged;
        public event Action? LogCleared;

        public void LogOperation(OperationInfo info)
        {
            lock (logLock)
            {
                logs.Add(info);
            }

            OperationLogged?.Invoke(info);      // outside the lock to avoid deadlocks
        }

        // Shortcut so other members don't have to build an OperationInfo themselves
        public void LogOperation(string operationName, string filePath, string status, string message)
        {
            LogOperation(new OperationInfo
            {
                OperationName = operationName,
                FilePath = filePath,
                Status = status,
                Message = message
            });
        }

        // Returns a COPY, so the caller can loop over it safely while other threads keep logging
        public List<OperationInfo> GetLogs()
        {
            lock (logLock)
            {
                return new List<OperationInfo>(logs);
            }
        }

        public void ClearLog()
        {
            lock (logLock)
            {
                logs.Clear();
            }

            LogCleared?.Invoke();
        }
    }
}
