using System;
using System.IO;

public enum LogLevel
{
    Info,
    Warning,
    Error
}

public class Logger
{
    private static readonly object lockObject = new object(); // Lock objesi
    private static Logger? _instance;

    // Singleton Design Pattern
    public static Logger Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new Logger();
            }
            return _instance;
        }
    }


    public void Log(string message, LogLevel level = LogLevel.Info)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        string logEntry = $"[{timestamp}] [{level.ToString().ToUpper()}] {message}";

        string logFilePath = GetDailyLogFilePath();

        lock (lockObject)
        {
            File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
        }
    }

    public void Info(string message) => Log(message, LogLevel.Info);
    public void Warning(string message) => Log(message, LogLevel.Warning);
    public void Error(string message) => Log(message, LogLevel.Error);

    private string GetDailyLogFilePath()
    {
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string fileName = $"log_{date}.txt";
        return Path.Combine("/Users/semihyapicioglu/Documents/Projects/ETicaretLog", fileName);
    }
}