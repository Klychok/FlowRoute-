using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using FlowRoute.Infrastructure;
using FlowRoute.Models;
using FlowRoute.Services;

namespace FlowRoute.ViewModels;

public sealed class DashboardViewModel : ObservableObject
{
    private readonly DpiEngineService _engineService;
    private readonly StrategyService _strategyService;

    private string _statusKey = "Engine.Status.Stopped";
    private string _statusText = string.Empty;
    private string _currentStrategyName = "Engine.NoneSelected";
    private bool _isEngineRunning;
    private StrategyModel? _selectedStrategy;

    public DashboardViewModel()
    {
        _engineService = new DpiEngineService();
        _strategyService = new StrategyService();
        Strategies = new ObservableCollection<StrategyModel>();

        _engineService.StateChanged += (_, isRunning) =>
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                IsEngineRunning = isRunning;
                StatusKey = isRunning ? "Engine.Status.Running" : "Engine.Status.Stopped";
            });
        };

        LanguageService.Instance.LanguageChanged += (_, _) => UpdateStatusText();
        UpdateStatusText();

        ToggleEngineCommand = new AsyncRelayCommand(ToggleEngineAsync);
        RestartCommand = new AsyncRelayCommand(RestartAsync, () => IsEngineRunning);

        _ = LoadStrategiesAsync();
    }

    public ObservableCollection<StrategyModel> Strategies { get; }

    public StrategyModel? SelectedStrategy
    {
        get => _selectedStrategy;
        set
        {
            if (SetProperty(ref _selectedStrategy, value) && value != null)
            {
                _currentStrategyName = value.Name;
                OnPropertyChanged(nameof(CurrentStrategyName));
            }
        }
    }

    public string StatusKey
    {
        get => _statusKey;
        set
        {
            if (SetProperty(ref _statusKey, value))
            {
                UpdateStatusText();
            }
        }
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public string CurrentStrategyName
    {
        get => _currentStrategyName;
        private set => SetProperty(ref _currentStrategyName, value);
    }

    public bool IsEngineRunning
    {
        get => _isEngineRunning;
        set
        {
            if (SetProperty(ref _isEngineRunning, value))
            {
                ((AsyncRelayCommand)RestartCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public ICommand ToggleEngineCommand { get; }
    public ICommand RestartCommand { get; }

    private void UpdateStatusText()
    {
        StatusText = LanguageService.Instance.Get(StatusKey);
    }

    private async Task LoadStrategiesAsync()
    {
        var list = await _strategyService.LoadStrategiesAsync();
        Application.Current.Dispatcher.Invoke(() =>
        {
            Strategies.Clear();
            foreach (var item in list)
            {
                Strategies.Add(item);
            }
            SelectedStrategy = Strategies.FirstOrDefault();
        });
    }

    private async Task ToggleEngineAsync()
    {
        if (IsEngineRunning)
        {
            await StopAsync();
        }
        else
        {
            await StartAsync();
        }
    }

    private async Task StartAsync()
    {
        if (SelectedStrategy == null) return;

        StatusKey = "Engine.Status.Starting";
        CurrentStrategyName = SelectedStrategy.Name;
        await _engineService.StartAsync(SelectedStrategy.Arguments);
    }

    private async Task StopAsync()
    {
        StatusKey = "Engine.Status.Stopping";
        await _engineService.StopAsync();
    }

    private async Task RestartAsync()
    {
        await StopAsync();
        await StartAsync();
    }
}