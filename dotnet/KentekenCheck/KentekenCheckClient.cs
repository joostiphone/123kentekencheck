using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace KentekenCheck;

/// <summary>
/// .NET-client voor de 123kentekencheck.nl API.
///
/// Gebruik:
///   var client = new KentekenCheckClient("kc_jouw_api_key");
///   var vehicle = await client.VehicleAsync("93-TR-XG");
///   Console.WriteLine(vehicle.GetProperty("general").GetProperty("merk"));
/// </summary>
public sealed class KentekenCheckClient : IDisposable
{
    private readonly HttpClient _http;

    public KentekenCheckClient(string apiKey, string baseUrl = "https://123kentekencheck.nl/api/v1", HttpClient? httpClient = null)
    {
        _http = httpClient ?? new HttpClient();
        _http.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
        _http.DefaultRequestHeaders.Add("X-API-Key", apiKey);
        _http.DefaultRequestHeaders.Add("User-Agent", "kentekencheck-dotnet-client/1.0");
        _http.Timeout = TimeSpan.FromSeconds(15);
    }

    /// <summary>Volledige voertuigdata.</summary>
    public Task<JsonElement> VehicleAsync(string kenteken, CancellationToken ct = default)
        => GetAsync($"kenteken/{Normalize(kenteken)}", ct);

    /// <summary>APK-status en gebrekenhistorie.</summary>
    public Task<JsonElement> ApkAsync(string kenteken, CancellationToken ct = default)
        => GetAsync($"kenteken/{Normalize(kenteken)}/apk", ct);

    /// <summary>Terugroepacties.</summary>
    public Task<JsonElement> RecallsAsync(string kenteken, CancellationToken ct = default)
        => GetAsync($"kenteken/{Normalize(kenteken)}/terugroepacties", ct);

    /// <summary>Waarde-indicatie en wegenbelasting.</summary>
    public Task<JsonElement> ValuationAsync(string kenteken, CancellationToken ct = default)
        => GetAsync($"kenteken/{Normalize(kenteken)}/waarde", ct);

    private static string Normalize(string kenteken)
        => Regex.Replace(kenteken, "[^a-zA-Z0-9]", string.Empty).ToUpperInvariant();

    private async Task<JsonElement> GetAsync(string path, CancellationToken ct)
    {
        using var response = await _http.GetAsync(path, ct).ConfigureAwait(false);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            var message = json.TryGetProperty("message", out var m) ? m.GetString() : null;
            throw new KentekenCheckException(message ?? $"API-fout (HTTP {(int)response.StatusCode})", (int)response.StatusCode);
        }

        return json;
    }

    public void Dispose() => _http.Dispose();
}

public sealed class KentekenCheckException : Exception
{
    public int StatusCode { get; }

    public KentekenCheckException(string message, int statusCode) : base(message)
        => StatusCode = statusCode;
}
