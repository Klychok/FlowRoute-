using System.IO;
using System.Text;

namespace FlowRoute.Services;

public sealed class Logger
{
    private readonly object _sync = new();
    private readonly string _logPath;
    private readonly string _crashPath;

    public static Logger Instance { get; } = new();

    private Logger()
    {
        var logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
        Directory.CreateDirectory(logDirectory);
        _logPath = Path.Combine(logDirectory, $"flowroute-{DateTime.Now:yyyyMMdd}.log");
        _crashPath = Path.Combine(logDirectory, "crash.log");
    }

    public string LogPath => _logPath;
    public string CrashPath => _crashPath;

    public event EventHandler<string>? MessageWritten;

    public void Info(string message) => Write("INFO", message, null, null);
    public void Warn(string message) => Write("WARN", message, null, null);
    public void Error(string message, Exception? exception = null) => Write("ERROR", message, exception, null);
    public void Crash(string message, Exception? exception) => Write("CRASH", message, exception, _crashPath);

    private void Write(string level, string message, Exception? exception, string? targetPath)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        var builder = new StringBuilder();
        builder.Append('[').Append(timestamp).Append("] [").Append(level).Append("] ").Append(message);
        if (exception is not null)
        {
            builder.AppendLine();
            builder.Append(exception);
        }
        var line = builder.ToString();

        lock (_sync)
        {
            try
            {
                File.AppendAllText(targetPath ?? _logPath, line + Environment.NewLine);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        MessageWritten?.Invoke(this, line);
    }
}