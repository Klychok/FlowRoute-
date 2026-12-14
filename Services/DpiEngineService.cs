using System.Diagnostics;
using System.IO;
using System.Text;

namespace FlowRoute.Services;

public sealed class DpiEngineService : IDisposable
{
    private Process? _process;
    private readonly StringBuilder _logBuffer = new();

    public event EventHandler<string>? LogReceived;
    public event EventHandler<bool>? StateChanged;

    public bool IsRunning => _process is { HasExited: false };

    public async Task StartAsync(string arguments)
    {
        if (IsRunning) await StopAsync();

        var executablePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "winws.exe");
        if (!File.Exists(executablePath))
        {
            AppendLog($"[ERROR] Файл не найден: {executablePath}");
            return;
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = executablePath,
            Arguments = arguments,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        try
        {
            _process = new Process { StartInfo = startInfo };
            _process.OutputDataReceived += (_, e) => { if (e.Data != null) AppendLog(e.Data); };
            _process.ErrorDataReceived += (_, e) => { if (e.Data != null) AppendLog(e.Data); };

            _process.Start();
            _process.BeginOutputReadLine();
            _process.BeginErrorReadLine();

            StateChanged?.Invoke(this, true);
            AppendLog("[INFO] Движок DPI успешно запущен.");
        }
        catch (Exception ex)
        {
            AppendLog($"[ERROR] Ошибка запуска: {ex.Message}");
            StateChanged?.Invoke(this, false);
        }

        await Task.CompletedTask;
    }

    public async Task StopAsync()
    {
        if (_process is { HasExited: false })
        {
            try
            {
                _process.Kill(true);
                _process.WaitForExit(3000);
            }
            catch (Exception ex)
            {
                AppendLog($"[ERROR] Ошибка остановки: {ex.Message}");
            }
        }

        _process?.Dispose();
        _process = null;

        await CleanupWinDivertAsync();
        StateChanged?.Invoke(this, false);
        AppendLog("[INFO] Движок DPI остановлен.");
    }

    private async Task CleanupWinDivertAsync()
    {
        await RunCommandAsync("sc", "stop WinDivert");
        await RunCommandAsync("sc", "delete WinDivert");
    }

    private async Task RunCommandAsync(string command, string arguments)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = command,
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            using var proc = Process.Start(psi);
            if (proc != null) await proc.WaitForExitAsync();
        }
        catch
        {
        }
    }

    private void AppendLog(string message)
    {
        var line = $"[{DateTime.Now:HH:mm:ss}] {message}";
        _logBuffer.AppendLine(line);
        LogReceived?.Invoke(this, line);
    }

    public void Dispose()
    {
        _process?.Dispose();
    }
}