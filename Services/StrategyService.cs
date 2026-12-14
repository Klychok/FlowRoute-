using System.IO;
using System.Text.Json;
using FlowRoute.Models;

namespace FlowRoute.Services;

public sealed class StrategyService
{
    private readonly string _filePath;

    public StrategyService()
    {
        _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "strategies.json");
    }

    public async Task<List<StrategyModel>> LoadStrategiesAsync()
    {
        if (!File.Exists(_filePath))
        {
            var defaults = GetDefaultStrategies();
            await SaveStrategiesAsync(defaults);
            return defaults;
        }

        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<StrategyModel>>(json) ?? new List<StrategyModel>();
        }
        catch
        {
            return GetDefaultStrategies();
        }
    }

    public async Task SaveStrategiesAsync(List<StrategyModel> strategies)
    {
        var json = JsonSerializer.Serialize(strategies, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json);
    }

    private static List<StrategyModel> GetDefaultStrategies()
    {
        return new List<StrategyModel>
        {
            new()
            {
                Id = "discord-youtube",
                Name = "Discord + YouTube",
                Description = "Базовая стратегия для обхода DPI",
                Arguments = "--wf-tcp=80,443 --wf-udp=443,50000-50100",
                TcpPorts = new List<int> { 80, 443 },
                UdpPorts = new List<int> { 443, 50000 }
            },
            new()
            {
                Id = "full-tunnel",
                Name = "Full Tunnel",
                Description = "Агрессивный обход для всех сервисов",
                Arguments = "--wf-tcp=1-65535 --wf-udp=1-65535",
                TcpPorts = new List<int> { 1, 65535 },
                UdpPorts = new List<int> { 1, 65535 }
            }
        };
    }
}