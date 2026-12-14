namespace FlowRoute.Models;

public sealed class DiagnosticResult
{
    public string Target { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }
    public long PingMs { get; set; }
    public long JitterMs { get; set; }
}