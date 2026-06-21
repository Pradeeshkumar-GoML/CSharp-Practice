using StudentManagement.Core.Interfaces;

namespace StudentManagement.Logging;

public class ConsoleLogger : ILogger
{
    private readonly string _logFilePath;
    private readonly object _lock = new object();

    public ConsoleLogger(string logFilePath)
    {
        _logFilePath = logFilePath;
        var dir = Path.GetDirectoryName(_logFilePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            try
            {
                Directory.CreateDirectory(dir);
            }
            catch { }
        }
    }

    public void Info(string message) => Log("INFO", message);
    public void Error(string message, Exception? ex = null) => 
        Log("ERROR", ex != null ? $"{message} | {ex.Message}" : message);
    public void Warning(string message) => Log("WARNING", message);

    private void Log(string level, string message)
    {
        var logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
        Console.WriteLine(logMessage);

        lock (_lock)
        {
            try
            {
                var dir = Path.GetDirectoryName(_logFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                    
                File.AppendAllText(_logFilePath, logMessage + Environment.NewLine);
            }
            catch { }
        }
    }
}
