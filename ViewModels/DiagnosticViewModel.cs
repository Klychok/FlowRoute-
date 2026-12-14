using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using FlowRoute.Infrastructure;
using FlowRoute.Models;

namespace FlowRoute.ViewModels;

public sealed class DiagnosticViewModel : ObservableObject
{
    private bool _isRunning;

    public DiagnosticViewModel()
    {
        Results = new ObservableCollection<DiagnosticResult>
        {
            new() { Target = "Discord RTC", IsSuccess = true, PingMs = 24, JitterMs = 2 },
            new() { Target = "YouTube API", IsSuccess = true, PingMs = 35, JitterMs = 5 },
            new() { Target = "Cloudflare DNS", IsSuccess = true, PingMs = 12, JitterMs = 1 },
            new() { Target = "Google DNS", IsSuccess = true, PingMs = 14, JitterMs = 3 }
        };
        RunCommand = new AsyncRelayCommand(RunAsync);
    }

    public ObservableCollection<DiagnosticResult> Results { get; }

    public bool IsRunning
    {
        get => _isRunning;
        set => SetProperty(ref _isRunning, value);
    }

    public ICommand RunCommand { get; }

    private async Task RunAsync()
    {
        IsRunning = true;
        await Task.Delay(2000);
        IsRunning = false;
    }
}