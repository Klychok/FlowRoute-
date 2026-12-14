using System.Net.Http;
using System.Text.Json;

namespace FlowRoute.Services;

public sealed class UpdateService : IDisposable
{
    private static readonly Uri ManifestUri =
        new("https://raw.githubusercontent.com/flowroute/flowroute/main/version.json");

    private readonly HttpClient _http;

    public UpdateService()
    {
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("FlowRoute/1.0");
    }

    public async Task<UpdateCheckResult> CheckAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _http.GetAsync(ManifestUri, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            var manifest = await JsonSerializer
                .DeserializeAsync<UpdateManifest>(stream, cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            if (manifest is null || string.IsNullOrWhiteSpace(manifest.Version))
                return UpdateCheckResult.Failed();

            var current = typeof(UpdateService).Assembly.GetName().Version ?? new Version(1, 0, 0);
            if (Version.TryParse(manifest.Version, out var remote) && remote > current)
                return UpdateCheckResult.Available(manifest.Version, manifest.Url ?? string.Empty);

            return UpdateCheckResult.UpToDate();
        }
        catch (HttpRequestException exception)
        {
            Logger.Instance.Warn($"Update check failed: {exception.Message}");
            return UpdateCheckResult.Failed();
        }
        catch (TaskCanceledException)
        {
            return UpdateCheckResult.Failed();
        }
        catch (JsonException exception)
        {
            Logger.Instance.Warn($"Update manifest invalid: {exception.Message}");
            return UpdateCheckResult.Failed();
        }
    }

    public void Dispose() => _http.Dispose();

    private sealed record UpdateManifest(string Version, string? Url);
}

public sealed record UpdateCheckResult(bool IsAvailable, bool IsSuccess, string Version, string Url)
{
    public static UpdateCheckResult Available(string version, string url) => new(true, true, version, url);
    public static UpdateCheckResult UpToDate() => new(false, true, string.Empty, string.Empty);
    public static UpdateCheckResult Failed() => new(false, false, string.Empty, string.Empty);
}