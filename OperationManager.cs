using System;

namespace OSFileManager
{
    // Thread-safe counter of operations.
    // Increment when an operation STARTS, Decrement when it ENDS (success or failure),
    // so GetOperationCount() = number of operations running right now.
    public class OperationManager
    {
        private int operationCount;     // running now
        private int totalOperations;    // started since the app opened
        private readonly object countLock = new object();

        public event Action? CountChanged;

        public void IncrementOperationCount()
        {
            lock (countLock)
            {
                operationCount++;
                totalOperations++;
            }

            CountChanged?.Invoke();
        }

        public void DecrementOperationCount()
        {
            lock (countLock)
            {
                if (operationCount > 0)
                    operationCount--;
            }

            CountChanged?.Invoke();
        }

        public int GetOperationCount()
        {
            lock (countLock)
            {
                return operationCount;
            }
        }

        // Extra: total number of operations started (for the status bar)
        public int GetTotalOperations()
        {
            lock (countLock)
            {
                return totalOperations;
            }
        }
    }
}
