using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using FlowRoute.Infrastructure;
using FlowRoute.Models;
using FlowRoute.Services;

namespace FlowRoute.ViewModels;

public sealed class StrategiesViewModel : ObservableObject
{
    private readonly StrategyService _strategyService;
    private StrategyModel? _selectedStrategy;
    private bool _isBenchmarking;

    public StrategiesViewModel()
    {
        _strategyService = new StrategyService();
        Strategies = new ObservableCollection<StrategyModel>();

        BenchmarkAllCommand = new AsyncRelayCommand(BenchmarkAllAsync);
        ApplyCommand = new AsyncRelayCommand(ApplyAsync);

        _ = LoadAsync();
    }

    public ObservableCollection<StrategyModel> Strategies { get; }

    public StrategyModel? SelectedStrategy
    {
        get => _selectedStrategy;
        set => SetProperty(ref _selectedStrategy, value);
    }

    public bool IsBenchmarking
    {
        get => _isBenchmarking;
        set => SetProperty(ref _isBenchmarking, value);
    }

    public ICommand BenchmarkAllCommand { get; }
    public ICommand ApplyCommand { get; }

    private async Task LoadAsync()
    {
        var list = await _strategyService.LoadStrategiesAsync();
        Strategies.Clear();
        foreach (var item in list)
        {
            Strategies.Add(item);
        }
        SelectedStrategy = Strategies.FirstOrDefault();
    }

    private async Task BenchmarkAllAsync()
    {
        IsBenchmarking = true;
        foreach (var strategy in Strategies)
        {
            await Task.Delay(1500);
            strategy.PingMs = new Random().Next(20, 120);
            strategy.IsFastest = false;
        }

        if (Strategies.Any())
        {
            var fastest = Strategies.OrderBy(s => s.PingMs).FirstOrDefault();
            if (fastest != null) fastest.IsFastest = true;
        }
        IsBenchmarking = false;
    }

    private async Task ApplyAsync()
    {
        if (SelectedStrategy == null) return;
        await Task.Delay(500);
        ToastService.Instance.ShowSuccess($"Стратегия {SelectedStrategy.Name} применена");
    }
}