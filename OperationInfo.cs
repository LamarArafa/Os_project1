using System;

namespace OSFileManager
{
    // Describes ONE operation (a single line in the log)
    public class OperationInfo
    {
        public string OperationName { get; set; } = "";     // e.g. "Copy", "Delete"
        public string FilePath { get; set; } = "";
        public string Status { get; set; } = "";            // e.g. "Running", "Success", "Failed"
        public string Message { get; set; } = "";
        public DateTime OperationTime { get; set; } = DateTime.Now;

        // Extra (not in the naming sheet): which thread did the work, as in the sample image
        public int ThreadId { get; set; } = Environment.CurrentManagedThreadId;

        public override string ToString() =>
            $"[{OperationTime:hh:mm:ss tt}] [Thread-{ThreadId}] {OperationName}: {Message}";
    }
}
