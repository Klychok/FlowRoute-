using System.Collections.Generic;

namespace FlowRoute.Models;

public sealed class StrategyModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Arguments { get; set; } = string.Empty;
    public List<int> TcpPorts { get; set; } = new();
    public List<int> UdpPorts { get; set; } = new();

    public int PingMs { get; set; }
    public bool IsFastest { get; set; }
}